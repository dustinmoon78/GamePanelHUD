using System;

namespace GamePanelHUDCompass.Models
{
    /// <summary>
    /// 罗盘可见提示的语言选择。
    ///
    /// **不能靠游戏 locale 判定**：EFT 4.1 只有 ru/en/fr/ge 四种 locale，没有中文；
    /// 中文玩家靠汉化 mod 覆盖 en 的文本，游戏内 locale 仍然是 en。
    /// 按 locale 判会让中文玩家永远拿到英文提示，等于没有中文。
    ///
    /// 所以改为 F12 显式配置三选一，默认 Both（中英并排）——
    /// 与 Transmog 的「Menu language」同一套做法。
    /// </summary>
    internal static class CompassLang
    {
        public const string ModeBoth = "Both";
        public const string ModeChinese = "中文";
        public const string ModeEnglish = "English";

        /// <summary>
        /// 按配置取文案。未知取值一律回退 Both（中英并排），不静默变成单语。
        /// </summary>
        public static string T(string chinese, string english)
        {
            var mode = SettingsModel.Instance?.KeyNoticeLanguage?.Value;

            if (mode == ModeChinese)
                return chinese;

            if (mode == ModeEnglish)
                return english;

            return chinese + " / " + english;
        }
    }
}
