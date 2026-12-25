using System;
using GamePanelHUDCore.Models;

namespace GamePanelHUDCompass.Models
{
    /// <summary>
    /// 对局 vs 藏身处判定。
    ///
    /// 口径与工作区既有的 OperatorTraits.RaidDetector 一致：
    /// 藏身处的 GameWorld 也存在（LocationId == "hideout"），所以不能只看有没有 GameWorld；
    /// 仓库/主菜单则根本没有 GameWorld。
    ///
    /// 必须用游戏权威判据，不用代理条件
    /// （「MyPlayer == null」这类在藏身处会误判成不在藏身处）。
    /// </summary>
    internal static class CompassRaidDetector
    {
        /// <summary>当前是否在真正的对局里（藏身处/仓库/主菜单都返回 false）。</summary>
        public static bool IsInRaid
        {
            get
            {
                try
                {
                    var world = HUDCoreModel.Instance.TheWorld;

                    if (world == null)
                        return false;

                    var locationId = world.LocationId;

                    if (string.IsNullOrEmpty(locationId))
                        return false;

                    return !locationId.Equals("hideout", StringComparison.OrdinalIgnoreCase);
                }
                catch (Exception)
                {
                    return false;
                }
            }
        }
    }
}
