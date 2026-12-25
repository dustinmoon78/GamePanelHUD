using System;
using System.Collections.Generic;
using System.Linq;
using EFT;
using EFT.Interactive;
using EFT.Quests;
using GamePanelHUDCompass.Models;
using GamePanelHUDCompass.VisitApi;
using GamePanelHUDCore.Models;
using KmyTarkovUtils;
using SPTushonka.Reflection.Il2Cpp;
using UnityEngine;
using static KmyTarkovApi.EFTHelpers;
using SettingsModel = GamePanelHUDCompass.Models.SettingsModel;

namespace GamePanelHUDCompass.Controllers
{
    public class CompassStaticHUDController : MonoBehaviour, KmyTarkovUtils.IUpdate
    {
        public CompassStaticHUDController(IntPtr ptr) : base(ptr)
        {
        }

        private void Start()
        {
            HUDCoreModel.Instance.WorldStart += OnWorldStart;

            HUDCoreModel.Instance.UpdateManger.Register(this);
        }

        public void CustomUpdate()
        {
            var hudCoreModel = HUDCoreModel.Instance;
            var compassHUDModel = CompassHUDModel.Instance;
            var compassStaticHUDModel = CompassStaticHUDModel.Instance;
            var settingsModel = SettingsModel.Instance;

            compassStaticHUDModel.CompassStaticHUDSw =
                compassHUDModel.CompassHUDSw && settingsModel.KeyCompassStaticHUDSw.Value;

            if (hudCoreModel.HasPlayer)
            {
                compassStaticHUDModel.CompassStatic.TriggerZones = hudCoreModel.YourPlayer.TriggerZones;

                //Performance Optimization
                if (Time.frameCount % 20 == 0)
                {
                    var hashSet = _InventoryHelper.EquipmentItemHashSet;
                    var questRaidItemHashSet = _InventoryHelper.QuestRaidItemHashSet;

                    if (hashSet != null && questRaidItemHashSet != null)
                    {
                        hashSet.UnionWith(questRaidItemHashSet);
                    }

                    compassStaticHUDModel.CompassStatic.EquipmentAndQuestRaidItemHashSet = hashSet;
                }

                RefreshVisitZones(compassStaticHUDModel);
            }
            else
            {
                compassStaticHUDModel.CompassStatic.EquipmentAndQuestRaidItemHashSet = null;
                compassStaticHUDModel.AirdropCount = 0;
            }
        }

        /// <summary>区域表重建的最小间隔（秒）——任务状态变化不会有事件通知，只能低频轮询</summary>
        private const float VisitZoneRefreshInterval = 5f;

        /// <summary>诊断重复写盘的间隔（秒）——内容没变时不重复写，只留心跳</summary>
        private const float VisitZoneDiagHeartbeat = 60f;

        /// <summary>上一次写进诊断文件的诊断串，用来判断内容是否变化</summary>
        private static string _lastVisitZoneDiag = "";

        /// <summary>上一次写诊断的时刻</summary>
        private static float _lastVisitZoneDiagTime;

        /// <summary>
        /// VisitAPI 剧情区域的拉取与重建。
        ///
        /// 流程：进战局时发一次请求（幂等）→ 后台拉回来后接走 →
        /// 每 5 秒按「进行中任务的条件 zoneId」重建一次标记集合，多退少补。
        /// VisitAPI 未安装时客户端拿不到区域表，整段静默跳过，不影响原生标记。
        /// </summary>
        private static bool _visitZoneEnteredOnce;

        private static void RefreshVisitZones(CompassStaticHUDModel compassStaticHUDModel)
        {
            if (!_visitZoneEnteredOnce)
            {
                _visitZoneEnteredOnce = true;

                VisitDiag.Write("ENTER RefreshVisitZones 首次进入（证明本方法确实被调用）");
            }

            if (!SettingsModel.Instance.KeyVisitZone.Value)
                return;

            // 只在真正的对局里跑。藏身处（LocationId == "hideout"）同样有 GameWorld，
            // 在那儿 quests 为 null，会走「空输入早退」分支，被误判成「这张图没有剧情点」
            // 而弹出一条提示——玩家在藏身处根本看不到罗盘，这条提示纯属噪音。
            if (!CompassRaidDetector.IsInRaid)
                return;

            // 首次进战局才发请求；失败也算请求过，不再重发
            VisitZoneClient.Request();

            if (VisitZoneClient.TryTake(out var zones))
            {
                compassStaticHUDModel.VisitZonesDirty = true;
            }

            // 区域表还没到手（首次拉取中或未装 VisitAPI）时不要清 dirty，等表到了再建。
            // 但必须留痕——否则整条链静默，用户只会看到「什么都没发生」。
            if (VisitZoneClient.Zones == null)
            {
                // 拉失败（未装 VisitAPI / 服务端没这个路由）：VisitAPI 是可选依赖，
                // 屏幕上不提示（玩家会当成报错），只写诊断。
                if (VisitZoneClient.Failed)
                {
                    WriteVisitZoneDiag("AREA-FAIL 区域表拉取失败 reason=" + VisitZoneClient.FailureReason);

                    return;
                }

                if (Time.time - compassStaticHUDModel.VisitZonesLastRefresh >= VisitZoneRefreshInterval)
                {
                    compassStaticHUDModel.VisitZonesLastRefresh = Time.time;

                    WriteVisitZoneDiag("AREA-NULL 区域表尚未到手 Attempted=" + VisitZoneClient.Attempted +
                                       " Loading=" + VisitZoneClient.Loading);
                }

                return;
            }

            if (!compassStaticHUDModel.VisitZonesDirty)
                return;

            if (Time.time - compassStaticHUDModel.VisitZonesLastRefresh < VisitZoneRefreshInterval)
                return;

            compassStaticHUDModel.VisitZonesLastRefresh = Time.time;
            compassStaticHUDModel.VisitZonesDirty = false;

            var hudCoreModel = HUDCoreModel.Instance;

            if (hudCoreModel.YourPlayer == null || hudCoreModel.TheWorld == null)
                return;

            // 区域表本身是空的：VisitAPI 通了但服务端没内容包。
            // 这和「这张图没有剧情点」是两回事，玩家要做的动作不一样，提示必须分开。
            if (VisitZoneClient.Zones.Count == 0)
            {
                VisitZoneHint.ShowEmptyAreaTable();

                WriteVisitZoneDiag("AREA-EMPTY 区域表为空（VisitAPI 通了但服务端没有内容包）");

                return;
            }

            var models = VisitZoneStaticBuilder.Build(
                VisitZoneClient.Zones,
                hudCoreModel.TheWorld.LocationId,
                hudCoreModel.TheWorld.GameDateTime?.Calculate().ToManaged(),
                _AbstractQuestControllerClassHelper.Quests,
                QuestConditionsOf);

            WriteVisitZoneDiag(VisitZoneStaticBuilder.LastDiag);

            // 本图有剧情地点却一个都没标出来——玩家看到的现象和「功能没做」完全一样，
            // 必须把原因说出来：区域表里没有这张图，还是有但没和当前任务对上。
            if (VisitZoneStaticBuilder.LastProducedCount == 0)
            {
                var locationId = hudCoreModel.TheWorld.LocationId;

                if (VisitZoneStaticBuilder.LastMapAreaCount == 0)
                {
                    VisitZoneHint.ShowNoAreasOnMap(locationId);
                }
                else
                {
                    VisitZoneHint.ShowNoMatchingQuest(locationId, VisitZoneStaticBuilder.LastMapAreaCount);
                }
            }

            var wanted = new HashSet<string>();

            foreach (var model in models)
            {
                wanted.Add(model.Id);

                if (compassStaticHUDModel.VisitZoneShownIds.Contains(model.Id))
                    continue;

                compassStaticHUDModel.VisitZoneShownIds.Add(model.Id);
                compassStaticHUDModel.ShowStatic?.Invoke(model);
            }

            // 任务完成 / 离开区域的标记要撤掉，否则会一直挂在罗盘上
            if (compassStaticHUDModel.VisitZoneShownIds.Count == 0)
                return;

            var stale = new List<string>();

            foreach (var id in compassStaticHUDModel.VisitZoneShownIds)
            {
                if (!wanted.Contains(id))
                    stale.Add(id);
            }

            foreach (var id in stale)
            {
                compassStaticHUDModel.VisitZoneShownIds.Remove(id);
                compassStaticHUDModel.DestroyStatic?.Invoke(id);
            }
        }

        /// <summary>
        /// 写诊断：内容变了才写盘并打日志，内容没变就只按心跳间隔留一条。
        /// 之前每 5 秒无条件写一次，一局下来能把诊断文件和日志刷满。
        /// </summary>
        private static void WriteVisitZoneDiag(string diag)
        {
            var changed = !string.Equals(_lastVisitZoneDiag, diag, StringComparison.Ordinal);

            _lastVisitZoneDiag = diag;

            // 文件：内容变了立刻写，没变也按心跳留一条（排查时能看到「还在跑」）。
            if (changed || Time.time - _lastVisitZoneDiagTime >= VisitZoneDiagHeartbeat)
            {
                _lastVisitZoneDiagTime = Time.time;

                VisitDiag.Write(diag);
            }

            // 日志：只在内容变化时写。之前每 5 秒一条，一局下来上百条，
            // 玩家在日志里看到的就是「一堆刷屏」，反而找不到真问题。
            if (changed)
            {
                GamePanelHUDCompassPlugin.LogSource?.LogInfo("[Compass] VisitZone 诊断: " + diag);
            }
        }

        /// <summary>
        /// 展开任务的全部条件。
        ///
        /// 用 Conditions[AvailableForFinish] 全量而不是 NecessaryConditions：
        /// 后者会过滤掉 IsNecessary == false 与 CheckVisibilityStatus 未通过的条件，
        /// 剧情任务的可选目标正是靠这一层被滤掉，导致 zoneId 一个都拿不到。
        /// counterCreator 内的 VisitPlace / InZone 也要解出来才能对上 VisitAPI 的 zoneId。
        /// </summary>
        private static IEnumerable<object> QuestConditionsOf(Quest quest)
        {
            var result = new List<object>();

            IEnumerable<Condition> conditions;

            try
            {
                conditions = quest.Conditions[EQuestStatus.AvailableForFinish];
            }
            catch (Exception)
            {
                conditions = quest.NecessaryConditions;
            }

            if (conditions == null)
                return result;

            foreach (var condition in conditions)
            {
                result.Add(condition);

                if (!(condition is ConditionCounterCreator counterCreator))
                    continue;

                try
                {
                    var templateConditions = _ConditionCounterCreatorHelper.RefTemplateConditions
                        .GetValue(counterCreator);

                    if (templateConditions == null)
                    {
                        VisitDiag.Write("COUNTER-NULL counterCreator 的 _templateConditions 取不到 id=" +
                                        condition.id);

                        continue;
                    }

                    var inner = _ConditionCounterTemplateHelper.RefConditions.GetValue(templateConditions);

                    if (inner == null)
                    {
                        VisitDiag.Write("COUNTER-CONDS-NULL templateConditions.Conditions 取不到 id=" +
                                        condition.id);

                        continue;
                    }

                    foreach (var item in inner)
                    {
                        result.Add(item);
                    }
                }
                catch (Exception ex)
                {
                    VisitDiag.Write("COUNTER-EX counterCreator 展开异常 id=" + condition.id +
                                    " : " + ex.GetBaseException().Message);
                }
            }

            return result;
        }

        private static void OnWorldStart(GameWorld __instance)
        {
            var hudCoreModel = HUDCoreModel.Instance;
            var compassStaticHUDModel = CompassStaticHUDModel.Instance;

            if (hudCoreModel.YourPlayer is HideoutPlayer)
                return;

            ShowQuest(hudCoreModel.YourPlayer.Profile, hudCoreModel.TheGame, compassStaticHUDModel.ShowStatic);
            ShowExfiltration(hudCoreModel.YourPlayer.Profile, hudCoreModel.YourPlayer.ProfileId,
                compassStaticHUDModel.ShowStatic);

            // VisitAPI 剧情区域：服务端聚合接口是异步的，这里只发请求，结果在 CustomUpdate 里收。
            // 标记 id 集合在这里清空——上一局的标记已随 WorldDispose 整批销毁，
            // 不清的话新一局会误判「已经创建过」而不再重建。
            compassStaticHUDModel.VisitZoneShownIds.Clear();
            compassStaticHUDModel.VisitZonesLastRefresh = 0f;
            compassStaticHUDModel.VisitZonesDirty = true;

            VisitZoneClient.Request();
        }

        // ReSharper disable once SuggestBaseTypeForParameter
        private static void ShowQuest(Profile profile, AbstractGame game, Action<StaticModel> showStatic)
        {
            var hudCoreModel = HUDCoreModel.Instance;

            var questItemDictionary = new Dictionary<string, List<LootItem>>();
            foreach (var lootItem in hudCoreModel.TheWorld.LootList.OfType<LootItem>())
            {
                if (!lootItem.Item.QuestItem)
                    continue;

                if (questItemDictionary.TryGetValue(lootItem.TemplateId, out var lootItemList))
                {
                    lootItemList.Add(lootItem);
                }
                else
                {
                    questItemDictionary.Add(lootItem.TemplateId, new List<LootItem> { lootItem });
                }
            }

            foreach (var quest in _AbstractQuestControllerClassHelper.Quests)
            {
                if (quest.QuestStatus != EQuestStatus.Started)
                    continue;

                var template = quest.Template;

                var locationId = template.LocationId;

                if (locationId != game.LocationObjectId && locationId != "any")
                    continue;

                if ((profile.Side == EPlayerSide.Savage ? EPlayerGroup.Scav : EPlayerGroup.Pmc) !=
                    template.PlayerGroup)
                    continue;

                var name = template.Name;

                var nameKey = string.IsNullOrEmpty(name) ? $"{template.Id} name" : name;

                var traderId = template.TraderId;

                foreach (var condition in quest.NecessaryConditions)
                {
                    var id = condition.id;

                    switch (condition)
                    {
                        case ConditionLeaveItemAtLocation location:
                        {
                            var zoneIds = location.zoneIds;

                            if (zoneIds == null)
                                break;

                            //The item can be placed in any of these zones
                            foreach (var zoneId in zoneIds)
                            {
                                if (!_ZoneHelper.TryGetValues(zoneId,
                                        out IEnumerable<PlaceItemTrigger> triggers))
                                    continue;

                                foreach (var trigger in triggers)
                                {
                                    var staticModel = new StaticModel
                                    {
                                        Id = id,
                                        Where = trigger.transform.position,
                                        ZoneId = zoneId,
                                        Target = location.target,
                                        NameKey = nameKey,
                                        DescriptionKey = id,
                                        TraderId = traderId,
                                        IsNotNecessary = !location.IsNecessary,
                                        InfoType = StaticModel.Type.ConditionLeaveItemAtLocation
                                    };

                                    showStatic(staticModel);
                                }
                            }

                            break;
                        }
                        case ConditionPlaceBeacon beacon:
                        {
                            var zoneIds = beacon.zoneIds;

                            if (zoneIds == null)
                                break;

                            //The item can be placed in any of these zones
                            foreach (var zoneId in zoneIds)
                            {
                                if (!_ZoneHelper.TryGetValues(zoneId,
                                        out IEnumerable<PlaceItemTrigger> triggers))
                                    continue;

                                foreach (var trigger in triggers)
                                {
                                    var staticModel = new StaticModel
                                    {
                                        Id = id,
                                        Where = trigger.transform.position,
                                        ZoneId = zoneId,
                                        Target = beacon.target,
                                        NameKey = nameKey,
                                        DescriptionKey = id,
                                        TraderId = traderId,
                                        IsNotNecessary = !beacon.IsNecessary,
                                        InfoType = StaticModel.Type.ConditionPlaceBeacon
                                    };

                                    showStatic(staticModel);
                                }
                            }

                            break;
                        }
                        case ConditionFindItem findItem:
                        {
                            var itemIds = findItem.target;

                            foreach (var itemId in itemIds)
                            {
                                if (!questItemDictionary.TryGetValue(itemId, out var questItemList))
                                    continue;

                                foreach (var questItem in questItemList)
                                {
                                    var staticModel = new StaticModel
                                    {
                                        Id = id,
                                        Where = questItem.transform.position,
                                        Target = new[] { itemId },
                                        NameKey = nameKey,
                                        DescriptionKey = id,
                                        TraderId = traderId,
                                        IsNotNecessary = !findItem.IsNecessary,
                                        InfoType = StaticModel.Type.ConditionFindItem
                                    };

                                    showStatic(staticModel);
                                }
                            }

                            break;
                        }
                        case ConditionCounterCreator counterCreator:
                        {
                            var templateConditions =
                                _ConditionCounterCreatorHelper.RefTemplateConditions.GetValue(counterCreator);

                            var conditions = _ConditionCounterTemplateHelper.RefConditions.GetValue(templateConditions);

                            foreach (var condition2 in conditions)
                            {
                                switch (condition2)
                                {
                                    case ConditionVisitPlace place:
                                    {
                                        var zoneId = place.target;

                                        if (_ZoneHelper.TryGetValues(zoneId,
                                                out IEnumerable<ExperienceTrigger> triggers))
                                        {
                                            foreach (var trigger in triggers)
                                            {
                                                var staticModel = new StaticModel
                                                {
                                                    Id = id,
                                                    Where = trigger.transform.position,
                                                    ZoneId = zoneId,
                                                    NameKey = nameKey,
                                                    DescriptionKey = id,
                                                    TraderId = traderId,
                                                    IsNotNecessary = !counterCreator.IsNecessary,
                                                    InfoType = StaticModel.Type.ConditionVisitPlace
                                                };

                                                showStatic(staticModel);
                                            }
                                        }

                                        break;
                                    }
                                    case ConditionInZone inZone:
                                    {
                                        var zoneIds = inZone.zoneIds;

                                        foreach (var zoneId in zoneIds)
                                        {
                                            if (!_ZoneHelper.TryGetValues(zoneId,
                                                    out IEnumerable<ExperienceTrigger> triggers))
                                                continue;

                                            foreach (var trigger in triggers)
                                            {
                                                var staticModel = new StaticModel
                                                {
                                                    Id = id,
                                                    Where = trigger.transform.position,
                                                    ZoneId = zoneId,
                                                    NameKey = nameKey,
                                                    DescriptionKey = id,
                                                    TraderId = traderId,
                                                    IsNotNecessary = !counterCreator.IsNecessary,
                                                    InfoType = StaticModel.Type.ConditionInZone
                                                };

                                                showStatic(staticModel);
                                            }
                                        }

                                        break;
                                    }
                                }
                            }

                            break;
                        }
                    }
                }
            }
        }

        // ReSharper disable once SuggestBaseTypeForParameter
        private static void ShowExfiltration(Profile profile, string profileId, Action<StaticModel> showStatic)
        {
            var hudCoreModel = HUDCoreModel.Instance;

            var exfiltrationPoints = profile.Side != EPlayerSide.Savage
                ? hudCoreModel.TheWorld.ExfiltrationController.EligiblePoints(profile).ToArray()
                : hudCoreModel.TheWorld.ExfiltrationController.ScavExfiltrationPoints
                    .Where(x => x.EligibleIds.Contains(profileId)).ToArray<ExfiltrationPoint>();

            for (var i = 0; i < exfiltrationPoints.Length; i++)
            {
                var point = exfiltrationPoints[i];

                var exfiltrationRequirements = new Func<bool>[]
                {
                    () => point.Status == EExfiltrationStatus.NotPresent,
                    () => point.Status == EExfiltrationStatus.UncompleteRequirements
                };

                var staticModel = new StaticModel
                {
                    Id = $"EXFIL{i}",
                    Where = point.transform.position,
                    NameKey = point.Settings.Name,
                    DescriptionKey = "EXFIL",
                    InfoType = StaticModel.Type.Exfiltration,
                    Requirements = exfiltrationRequirements
                };

                showStatic(staticModel);

                if (point.Status != EExfiltrationStatus.UncompleteRequirements)
                    continue;

                foreach (var @switch in _ExfiltrationPointHelper.RefSwitchs.GetValue(point))
                {
                    var switchStaticModel = new StaticModel
                    {
                        Id = @switch.Id,
                        Where = @switch.transform.position,
                        NameKey = point.Settings.Name,
                        DescriptionKey = @switch.ExtractionZoneTip,
                        InfoType = StaticModel.Type.Switch,
                        Requirements = exfiltrationRequirements.Concat(new Func<bool>[]
                        {
                            () => @switch.DoorState == EDoorState.Open
                        }).ToArray()
                    };

                    showStatic(switchStaticModel);
                }
            }
        }
    }
}