using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.Json;
using UnityEngine;

namespace GamePanelHUDCompass.VisitApi
{
    /// <summary>
    /// VisitAPI 剧情区域（服务端 /visitapi/zones 的 data 数组元素）。
    /// 字段名与 VisitAPI.Native.QuestZones.Zone 的 JSON 键一一对应（小写），
    /// 解析口径照抄 VisitAPI 自己的 TryParse，避免两边理解不一致。
    /// </summary>
    internal class VisitZone
    {
        public string Id;

        public string Type;

        public List<string> Locations = new List<string>();

        public Vector3 Position;

        public Vector3 Size = Vector3.one;

        public Quaternion Rotation = Quaternion.identity;

        /// <summary>null 表示不限时段；否则 [from, to]，跨零点时 from &gt; to。</summary>
        public float[] Hours;

        /// <summary>交互提示（有则表示该区域需要「使用」按键触发，例如对讲机）。</summary>
        public string InteractPrompt;

        /// <summary>交互点的世界坐标；null 表示用区域中心。</summary>
        public Vector3? InteractAt;

        /// <summary>解析口径沿用 4.1 时的 Newtonsoft：容忍注释与尾随逗号。</summary>
        private static readonly JsonDocumentOptions DocumentOptions = new JsonDocumentOptions
        {
            AllowTrailingCommas = true,
            CommentHandling = JsonCommentHandling.Skip
        };

        /// <summary>是否属于放置类区域（VisitAPI 用它决定生成 PlaceItemTrigger 还是 ExperienceTrigger）。</summary>
        public bool IsPlaceItem => string.Equals(Type, "placeitem", StringComparison.OrdinalIgnoreCase);

        /// <summary>
        /// 解析服务端返回体。VisitAPI 返回 { data: [ ... ] }，格式不符时返回 null。
        /// 单个区域解析失败只跳过该条，不影响其余。
        ///
        /// 只能在主线程调用：Vector3 / Quaternion 的构造会进入 IL2CPP。
        /// </summary>
        public static List<VisitZone> ParseAll(string body)
        {
            if (string.IsNullOrEmpty(body))
                return null;

            JsonDocument document;
            try
            {
                document = JsonDocument.Parse(body, DocumentOptions);
            }
            catch (Exception)
            {
                return null;
            }

            using (document)
            {
                var data = Get(document.RootElement, "data");

                if (data.ValueKind != JsonValueKind.Array)
                    return null;

                var result = new List<VisitZone>(data.GetArrayLength());

                foreach (var item in data.EnumerateArray())
                {
                    if (item.ValueKind != JsonValueKind.Object)
                        continue;

                    try
                    {
                        result.Add(ParseOne(item));
                    }
                    catch (Exception)
                    {
                        // 单条坏数据不拖垮整批
                    }
                }

                return result;
            }
        }

        private static VisitZone ParseOne(JsonElement item)
        {
            var zone = new VisitZone
            {
                Id = Str(Get(item, "id")),
                Type = Str(Get(item, "type")) ?? "visit",
                Position = Vec(Get(item, "position"), Vector3.zero),
                Size = Vec(Get(item, "size"), Vector3.one)
            };

            zone.Type = zone.Type.ToLowerInvariant();

            var locations = Get(item, "locations");

            if (locations.ValueKind == JsonValueKind.Array)
            {
                foreach (var location in locations.EnumerateArray())
                {
                    var value = Str(location);

                    if (!string.IsNullOrEmpty(value))
                        zone.Locations.Add(value);
                }
            }

            var rotation = Get(item, "rotation");

            if (rotation.ValueKind == JsonValueKind.Object)
            {
                zone.Rotation = new Quaternion(
                    F(rotation, "x"), F(rotation, "y"), F(rotation, "z"),
                    rotation.TryGetProperty("w", out _) ? F(rotation, "w") : 1f);
            }

            var hours = Get(item, "hours");

            if (hours.ValueKind == JsonValueKind.Object)
            {
                zone.Hours = new[] { F(hours, "from"), F(hours, "to") };
            }

            var interact = Get(Get(item, "subtitles"), "interact");

            if (interact.ValueKind == JsonValueKind.Object)
            {
                zone.InteractPrompt = Str(Get(interact, "prompt"));

                var at = Get(interact, "at");

                if (at.ValueKind == JsonValueKind.Object)
                    zone.InteractAt = Vec(at, zone.Position);
            }

            return zone;
        }

        /// <summary>
        /// 该区域是否覆盖当前地图。
        ///
        /// 内容包里同一张图会混着写 "Shoreline" / "shoreline"、"tarkovstreets" / "TarkovStreets"，
        /// 归零地更是分 "sandbox" 与 "sandbox_high" 两种（同一张图的不同层，区域坐标是同一套）。
        /// 只做 OrdinalIgnoreCase 会漏掉这些别名，所以额外做一层地图归一。
        /// </summary>
        public bool CoversLocation(string locationId)
        {
            if (string.IsNullOrEmpty(locationId))
                return false;

            var wanted = NormalizeLocation(locationId);

            for (var i = 0; i < Locations.Count; i++)
            {
                if (string.IsNullOrEmpty(Locations[i]))
                    continue;

                if (string.Equals(Locations[i], locationId, StringComparison.OrdinalIgnoreCase))
                    return true;

                if (string.Equals(NormalizeLocation(Locations[i]), wanted, StringComparison.Ordinal))
                    return true;
            }

            return false;
        }

        /// <summary>
        /// 地图 id 归一：把同一张图的别名收敛到同一个键。
        /// 归零地的 sandbox 与 sandbox_high 共用一套区域坐标，视为等价。
        /// </summary>
        internal static string NormalizeLocation(string location)
        {
            if (string.IsNullOrEmpty(location))
                return string.Empty;

            var value = location.Trim().ToLowerInvariant();

            switch (value)
            {
                case "sandbox_high":
                case "sandboxhigh":
                    return "sandbox";
                default:
                    return value;
            }
        }

        /// <summary>
        /// 时段判定，口径照抄 VisitAPI 的 QuestZones.HoursOk：
        /// 无时段 / 两个端点都为 0 / 两端相等 → 恒通过；from &lt; to 取区间内，否则取跨零点区间。
        /// </summary>
        public bool HoursOk(DateTime? gameTime)
        {
            if (Hours == null || Hours.Length != 2)
                return true;

            var from = Hours[0];
            var to = Hours[1];

            if ((from <= 0f && to <= 0f) || Mathf.Approximately(from, to))
                return true;

            if (!gameTime.HasValue)
                return true;

            var hourOfDay = gameTime.Value.Hour + gameTime.Value.Minute / 60f;

            return from < to
                ? hourOfDay >= from && hourOfDay <= to
                : hourOfDay >= from || hourOfDay <= to;
        }

        /// <summary>取子节点；父节点不是对象或键不存在时返回 Undefined。</summary>
        private static JsonElement Get(JsonElement parent, string key)
        {
            return parent.ValueKind == JsonValueKind.Object && parent.TryGetProperty(key, out var value)
                ? value
                : default;
        }

        private static string Str(JsonElement value)
        {
            switch (value.ValueKind)
            {
                case JsonValueKind.Undefined:
                case JsonValueKind.Null:
                    return null;
                case JsonValueKind.String:
                    return value.GetString();
                case JsonValueKind.Object:
                case JsonValueKind.Array:
                    throw new FormatException("应为单个值，实际是 " + value.ValueKind);
                default:
                    return value.GetRawText();
            }
        }

        private static float F(JsonElement obj, string key)
        {
            var value = Get(obj, key);

            if (value.ValueKind == JsonValueKind.Number)
                return value.GetSingle();

            return float.TryParse(Str(value), NumberStyles.Float, CultureInfo.InvariantCulture, out var parsed)
                ? parsed
                : 0f;
        }

        private static Vector3 Vec(JsonElement value, Vector3 fallback)
        {
            return value.ValueKind == JsonValueKind.Object
                ? new Vector3(F(value, "x"), F(value, "y"), F(value, "z"))
                : fallback;
        }
    }
}
