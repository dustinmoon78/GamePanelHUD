using System;
using System.Collections.Generic;
using EFT.Communications;
using GamePanelHUDCompass.Models;
using UnityEngine;

namespace GamePanelHUDCompass.VisitApi
{
    /// <summary>
    /// 剧情区域标记的可见提示。
    ///
    /// 之前这条链出问题时只有日志里的一行字，玩家在屏幕上什么也看不到，
    /// 罗盘安静地不显示本图的任务点，看起来就像功能坏了。
    /// 这里把状态直接摆到屏幕上：本图没有剧情点说没有、有剧情点但没和当前任务对上也说清楚。
    /// VisitAPI 是可选依赖，没装时不提示：玩家会把它当成报错。
    /// </summary>
    internal static class VisitZoneHint
    {
        /// <summary>区域表为空的提示：整个游戏进程只提示一次。</summary>
        private static bool _emptyTableShown;

        /// <summary>已经提示过的地图：同一张图本次启动只提示一次，避免每局重复刷屏。</summary>
        private static readonly HashSet<string> HintedMaps = new HashSet<string>();

        /// <summary>VisitAPI 装了，但服务端返回的区域表是空的（多半是没装内容包）。</summary>
        public static void ShowEmptyAreaTable()
        {
            if (_emptyTableShown)
                return;

            _emptyTableShown = true;

            Show(
                "VisitAPI 已连接，但区域表是空的：服务端多半没装剧情内容包（VisitAPI-Server 的 packs 目录）。",
                "VisitAPI is connected, but the area list is empty: the server is most likely missing the story content packs (the VisitAPI-Server packs folder).",
                ENotificationDurationType.Long, ENotificationIconType.Alert);

            Log("[Compass] 剧情区域提示 / Notice: 区域表为空 / area list is empty");
        }

        /// <summary>区域表里有这张图，但一个剧情点都没有。</summary>
        public static void ShowNoAreasOnMap(string locationId)
        {
            if (!HintedMaps.Add(locationId ?? string.Empty))
                return;

            Show(
                "本图没有剧情任务地点（VisitAPI 的区域表未覆盖这张地图）。",
                "No story quest locations on this map (the VisitAPI area list does not cover it).",
                ENotificationDurationType.Default, ENotificationIconType.Default);
        }

        /// <summary>本图有剧情点，但没有一个和玩家手上的任务对上。</summary>
        public static void ShowNoMatchingQuest(string locationId, int areaCount)
        {
            if (!HintedMaps.Add(locationId ?? string.Empty))
                return;

            Show(
                "本图有 " + areaCount + " 处剧情地点，但没有和你当前任务对应的目标，所以罗盘上不显示。",
                "This map has " + areaCount + " story location(s), but none match your active quests, so none are marked.",
                ENotificationDurationType.Default, ENotificationIconType.Default);
        }

        private static void Show(string chinese, string english, ENotificationDurationType duration,
            ENotificationIconType iconType)
        {
            var text = CompassLang.T(chinese, english);

            try
            {
                NotificationManager.DisplayMessageNotification(text, duration, iconType, null);
            }
            catch (Exception)
            {
                // 提示失败绝不能影响游戏
            }

            Log("[Compass] 剧情区域提示 / Notice: " + text);
        }

        private static void Log(string message)
        {
            GamePanelHUDCompassPlugin.LogSource?.LogInfo(message);
        }

    }
}