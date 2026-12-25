using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using BepInEx.Unity.IL2CPP;
using SPTushonka.Common.Http;

namespace GamePanelHUDCompass.VisitApi
{
    /// <summary>
    /// VisitAPI 区域表的拉取与缓存。
    ///
    /// 走服务端聚合接口而不是读内容包里的 JSON：VisitAPI-Server 的 ZoneSpawnRouter
    /// 会把 EFT11 / Sora_Chapter / TarkovaCola 等多个内容包里的 zones 合并且按 id 去重
    /// （dedupeById: true），本地读包会漏掉合并与去重逻辑。
    ///
    /// 请求在后台线程发起，结果经 <see cref="TryTake"/> 在主线程取走——
    /// RequestHandler.PostJson 是同步阻塞的，不能在 Unity 主线程调用。
    /// 后台线程只取响应文本，解析留给主线程：Vector3 / Quaternion 的构造会进入 IL2CPP，
    /// 而后台线程没有附加到 IL2CPP。
    /// </summary>
    internal static class VisitZoneClient
    {
        private const string Route = "/visitapi/zones";

        private const string PluginGuid = "com.sora.visitapi";

        private static volatile bool _requested;
        private static volatile bool _running;
        private static volatile bool _reportedFailure;

        /// <summary>已取回、尚未解析的响应文本。</summary>
        private static volatile string _pending;

        /// <summary>服务端聚合结果；null 表示还没拉到（或拉取失败）。</summary>
        public static List<VisitZone> Zones { get; private set; }

        /// <summary>是否已经尝试过拉取（失败也算，避免每帧重试）。</summary>
        public static bool Attempted => _requested;

        /// <summary>
        /// 拉取是否失败（未装 VisitAPI 或接口未就绪）。
        ///
        /// 由后台线程写、主线程读，必须用 volatile：否则主线程可能一直看不到失败状态，
        /// 诊断就永远不出现。FailureReason 先写、_failed 后写（volatile 写带内存屏障），
        /// 保证主线程看到 failed=true 时一定也能看到原因。
        /// </summary>
        private static volatile bool _failed;

        private static string _failureReason;

        public static bool Failed => _failed;

        /// <summary>失败原因，供诊断使用。</summary>
        public static string FailureReason => _failureReason;

        /// <summary>
        /// 发起拉取（幂等，重复调用不会再发请求）。
        /// 客户端没装 VisitAPI 时不发请求：服务端会返回 404，而 SPT 的 HTTP 客户端会重试三次，
        /// 每次都往日志里写一条错误。
        /// </summary>
        public static void Request()
        {
            if (_requested)
                return;

            _requested = true;

            if (!IL2CPPChainloader.Instance.Plugins.ContainsKey(PluginGuid))
            {
                _failureReason = PluginGuid + " is not installed";
                _failed = true;

                return;
            }

            _running = true;

            Task.Run(() =>
            {
                try
                {
                    _pending = RequestHandler.PostJson(Route, "{}") ?? string.Empty;
                }
                catch (Exception ex)
                {
                    ReportFailure(ex.GetBaseException().Message);
                }
                finally
                {
                    _running = false;
                }
            });
        }

        /// <summary>主线程调用：后台拉取完成则解析、接走结果并返回 true。</summary>
        public static bool TryTake(out List<VisitZone> zones)
        {
            zones = null;

            var body = _pending;

            if (body == null)
                return false;

            _pending = null;

            zones = VisitZone.ParseAll(body);

            if (zones == null)
            {
                ReportFailure("响应格式不符（缺少 data 数组）");

                return false;
            }

            Zones = zones;

            return true;
        }

        /// <summary>是否仍在拉取中。</summary>
        public static bool Loading => _running;

        /// <summary>战局切换时复用缓存，不重复请求。</summary>
        public static void Reset()
        {
            _pending = null;
        }

        private static void ReportFailure(string reason)
        {
            if (_reportedFailure)
                return;

            _reportedFailure = true;

            _failureReason = reason;
            _failed = true;

            Log?.LogWarning(
                "[Compass] VisitAPI 区域表拉取失败（未装 VisitAPI 或接口未就绪），剧情区域标记不启用: " + reason);
        }

        /// <summary>日志源由插件在 Load 时注入，避免依赖 BepInEx 的全局静态日志</summary>
        internal static BepInEx.Logging.ManualLogSource Log;
    }
}