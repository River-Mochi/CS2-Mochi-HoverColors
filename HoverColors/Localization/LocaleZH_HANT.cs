// <copyright file="LocaleZH_HANT.cs" company="River-Mochi">
// Copyright (C) 2026 River-Mochi.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// Copyright and license notices MUST be preserved.
// ================= </copyright> ======================

// File: Localization/LocaleZH_HANT.cs
// Purpose: Traditional Chinese (zh-HANT) strings for the Options Menu.
// Strings for the in-city cohtml panel live separately in L10n/lang/zh-HANT.json.

namespace HoverColors
{
    using System.Collections.Generic;
    using Colossal;

    public class LocaleZH_HANT : IDictionarySource
    {
        private readonly HoverColorsSettings m_Settings;

        public LocaleZH_HANT(HoverColorsSettings settings)
        {
            m_Settings = settings;
        }

        public IEnumerable<KeyValuePair<string, string>> ReadEntries(
            IList<IDictionaryEntryError> errors,
            Dictionary<string, int> indexCounts)
        {
            return new Dictionary<string, string>
            {
                // Mod title in the left rail of the Options menu.
                { m_Settings.GetSettingsLocaleID(), Mod.ModName },

                // Tabs
                { m_Settings.GetOptionTabLocaleID(HoverColorsSettings.Actions), "操作" },
                { m_Settings.GetOptionTabLocaleID(HoverColorsSettings.KeyBindings), "快捷鍵" },
                { m_Settings.GetOptionTabLocaleID(HoverColorsSettings.About), "關於" },

                // Groups
                { m_Settings.GetOptionGroupLocaleID(HoverColorsSettings.kToolColors), "工具顏色行為" },
                { m_Settings.GetOptionGroupLocaleID(HoverColorsSettings.kPanel), "面板" },
                { m_Settings.GetOptionGroupLocaleID(HoverColorsSettings.kReset), "重設" },
                { m_Settings.GetOptionGroupLocaleID(HoverColorsSettings.kKeyBindings), "快捷鍵" },
                // AboutInfo + AboutLinks intentionally have empty group headers.
                { m_Settings.GetOptionGroupLocaleID(HoverColorsSettings.kAboutInfo), string.Empty },
                { m_Settings.GetOptionGroupLocaleID(HoverColorsSettings.kAboutLinks), string.Empty },
                { m_Settings.GetOptionGroupLocaleID(HoverColorsSettings.kAboutDedication), "紀念" },

                // Tool color behavior
                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.ToolColorMode)), "▪ 推土機 + 道路" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.ToolColorMode)),
                    "拆除或修建道路、步道時的輪廓色。\n" +
                    "\n" +
                    "**1. 推薦**\n" +
                    "拆除用黃色，修建道路和步道用柔和藍色。一般滑過道路時仍用自訂輪廓色。\n" +
                    "\n" +
                    "**2. 原版工具顏色**\n" +
                    "使用遊戲原版藍色。\n" +
                    "\n" +
                    "**3. 保留我的自訂色**\n" +
                    "一律使用自訂輪廓色。\n" +
                    "\n" +
                    "道路預覽填色跟隨輔助線的預覽色。\n" +
                    "\n" +
                    "保留已儲存的自訂色。"
                },
                { m_Settings.GetToolColorModeLocaleID("Recommended"), "1. 推薦" },
                { m_Settings.GetToolColorModeLocaleID("Vanilla"), "2. 原版工具顏色" },
                { m_Settings.GetToolColorModeLocaleID("Custom"), "3. 保留我的自訂色" },

                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.UseOverlapWarningColor)), "▪ 重疊警告色" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.UseOverlapWarningColor)),
                    "<建議啟用>\n" +
                    "物件或網路因重疊無法放置時，保留原版鮭紅色錯誤輪廓。\n" +
                    "專業工業農場半徑等區域限制不會改變。\n" +
                    "\n" +
                    "適用於所有推土機 + 道路模式，不會覆蓋已儲存的顏色。"
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.UseCustomColorsForNetLanes)), "▪ 圍欄/標線自訂色 (NetLanes)" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.UseCustomColorsForNetLanes)),
                    "<建議啟用>\n" +
                    "\n" +
                    "放置圍欄、樹籬、標線等時使用自訂輪廓色和不透明度。\n" +
                    "\n" +
                    "- 一般道路跟隨「推土機 + 道路」設定。\n" +
                    "- 關閉後使用原版藍色。\n" +
                    "- 啟用重疊警告色時優先使用警告色。"
                },

                // Panel style
                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.PanelStyle)), "▪ 面板樣式" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.PanelStyle)),
                    "**暗色（原版）**\n" +
                    "- 配合經典或現代 UI。\n" +
                    "- 跟隨遊戲介面不透明度設定。\n" +
                    "\n" +
                    "**玻璃（自訂）**\n" +
                    "- 較亮的半透明背景。\n" +
                    "- 用下方滑桿調整不透明度。\n" +
                    "\n" +
                    "僅影響 Hover Colors 面板。"
                },
                { m_Settings.GetPanelStyleLocaleID("Dark"), "暗色（原版）" },
                { m_Settings.GetPanelStyleLocaleID("Glass"), "玻璃（自訂）" },

                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.LauncherLocation)), "▪ 面板按鈕位置" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.LauncherLocation)),
                    "選擇左上角或右上角（同時顯示在通用模組選單），也可僅在選單中顯示。\n\n**通用模組選單** = 右下角 Paradox 圖示。變更立即生效。"
                },
                { m_Settings.GetLauncherLocationLocaleID("TopLeft"), "左上角 + 通用選單" },
                { m_Settings.GetLauncherLocationLocaleID("TopRight"), "右上角 + 通用選單（預設）" },
                { m_Settings.GetLauncherLocationLocaleID("UniversalMenu"), "僅通用模組選單" },

                // Panel opacity
                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.PanelOpacityPercent)), "▪ 面板不透明度" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.PanelOpacityPercent)),
                    "**玻璃（自訂）**面板的背景不透明度。\n" +
                    "\n" +
                    "**30%** = 最透明。\n" +
                    "**100%** = 接近完全不透明，但仍能看到一點城市。\n" +
                    "\n" +
                    "只改變背景；文字、圖示和色塊一直清楚。\n" +
                    "\n" +
                    "**暗色（原版）**跟隨遊戲的介面不透明度，所以會隱藏此滑桿。"
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.PanelTooltipsEnabled)), "▪ 顯示提示（推薦）" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.PanelTooltipsEnabled)),
                    "<保持開啟>\n" +
                    "\n" +
                    "滑鼠停在按鈕上時顯示說明。\n" +
                    "\n" +
                    "關閉後可點標題列 (i) 重新開啟。\n" +
                    "\n" +
                    "只能在此選項選單關閉提示。"
                },

                // Reset buttons
                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.ResetModDefaults)), "重設為 Mod 預設值" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.ResetModDefaults)),
                    "恢復 Hover Colors 預設設定，包括區域共用顏色。地表和採掘區隨縮放調整大小開啟，地區和公園地區關閉。\n" +
                    "同時重設 HC 地區及公園地區的顯示設定。\n" +
                    "\n" +
                    "**已儲存的預設（A、B 組）將被清除。**\n" +
                    "保留各區域自訂顏色、名稱及快捷鍵。"
                },
                { m_Settings.GetOptionWarningLocaleID(nameof(HoverColorsSettings.ResetModDefaults)),
                    "重設所有 Hover Colors 設定？\n" +
                    "\n" +
                    "儲存的預設（Set A 和 Set B）將被刪除。"
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.ResetColorsToVanilla)), "重設為原版顏色" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.ResetColorsToVanilla)),
                    "恢復遊戲預設高亮、輔助線、區域共用顏色、線寬及地圖邊界。\n" +
                    "地表及採掘區邊線、控制點：100%；關閉隨縮放調整大小。\n" +
                    "\n" +
                    "保留各區域自訂顏色、名稱、工具行為、預設、面板設定及快捷鍵。\n" +
                    "保留地區名稱和範圍的顯示設定。\n" +
                    "個別設定的顏色可在區域面板中全部重設。"
                },
                { m_Settings.GetOptionWarningLocaleID(nameof(HoverColorsSettings.ResetColorsToVanilla)),
                    "將本 mod 控制的顏色恢復為遊戲原版外觀？\n" +
                    "\n" +
                    "預設、工具行為和面板選項會保留。"
                },

                // Keybinds
                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.TogglePanelBinding)), "開啟/關閉主面板" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.TogglePanelBinding)),
                    "用於<開啟 / 關閉>城市內顏色面板的快捷鍵。"
                },
                { m_Settings.GetBindingKeyLocaleID(Mod.kTogglePanelActionName), "切換 Hover Colors 面板" },

                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.ToggleHoverHighlightsBinding)), "顯示/隱藏懸停高亮" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.ToggleHoverHighlightsBinding)),
                    "標題列眼睛按鈕的選用快捷鍵：一鍵開關高亮和填色。\n" +
                    "預設未綁定，可自行選擇按鍵。"
                },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleHighlightsActionName), "眼睛按鈕：切換懸停高亮" },



                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.ToggleInvisibleNetworksBinding)), "顯示或隱藏隱形網路" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.ToggleInvisibleNetworksBinding)), "選用：顯示/隱藏隱形網路虛線。預設未綁定快捷鍵。" },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleInvisibleNetworksActionName), "顯示或隱藏隱形網路" },

                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.TogglePresetBinding)), "切換預設 1+2" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.TogglePresetBinding)),
                    "快捷鍵用於切換\n" +
                    "<預設 1 和預設 2>。"
                },
                { m_Settings.GetBindingKeyLocaleID(Mod.kTogglePresetActionName), "在預設 1 和 2 間切換" },

                // About name + version
                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.NameText)), "Mod" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.NameText)), string.Empty },

                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.VersionText)), "版本" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.VersionText)), string.Empty },

                // About Paradox Mods link button
                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.OpenParadox)), "Mochi 的 Paradox Mods" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.OpenParadox)), "**開啟作者的 Paradox Mods 頁面。**" },

                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.MochiDedicationText)),
                    "深情懷念 Mochi。"
                },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.MochiDedicationText)),
                    "此 mod 獻給 Mochi。\n" +
                    "她是一隻深受疼愛的小狗，7 歲時被收養，\n" +
                    "帶來了 13 年的愛與快樂。\n" +
                    "沒有 Mochi，就不會有這個 mod。"
                },
            };
        }

        public void Unload()
        {
        }
    }
}
