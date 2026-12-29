// <copyright file="LocaleZH_HANS.cs" company="River-Mochi">
// Copyright (C) 2026 River-Mochi.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// Copyright and license notices MUST be preserved.
// ================= </copyright> ======================

// File: Localization/LocaleZH_HANS.cs
// Purpose: Simplified Chinese (zh-HANS) strings for the Options Menu.
// Strings for the in-city cohtml panel live separately in L10n/lang/zh-HANS.json.

namespace HoverColors
{
    using System.Collections.Generic;
    using Colossal;

    public class LocaleZH_HANS : IDictionarySource
    {
        private readonly HoverColorsSettings m_Settings;

        public LocaleZH_HANS(HoverColorsSettings settings)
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
                { m_Settings.GetOptionTabLocaleID(HoverColorsSettings.KeyBindings), "快捷键" },
                { m_Settings.GetOptionTabLocaleID(HoverColorsSettings.About), "关于" },

                // Groups
                { m_Settings.GetOptionGroupLocaleID(HoverColorsSettings.kToolColors), "工具颜色行为" },
                { m_Settings.GetOptionGroupLocaleID(HoverColorsSettings.kPanel), "面板" },
                { m_Settings.GetOptionGroupLocaleID(HoverColorsSettings.kReset), "重置" },
                { m_Settings.GetOptionGroupLocaleID(HoverColorsSettings.kKeyBindings), "快捷键" },
                // AboutInfo + AboutLinks intentionally have empty group headers.
                { m_Settings.GetOptionGroupLocaleID(HoverColorsSettings.kAboutInfo), string.Empty },
                { m_Settings.GetOptionGroupLocaleID(HoverColorsSettings.kAboutLinks), string.Empty },
                { m_Settings.GetOptionGroupLocaleID(HoverColorsSettings.kAboutDedication), "纪念" },

                // Tool color behavior
                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.ToolColorMode)), "▪ 推土机 + 道路" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.ToolColorMode)),
                    "拆除或修建道路、步道时的轮廓色。\n" +
                    "\n" +
                    "**1. 推荐**\n" +
                    "拆除用黄色，修路和步道用柔和蓝色。普通悬停道路仍用自定义轮廓色。\n" +
                    "\n" +
                    "**2. 原版工具颜色**\n" +
                    "使用游戏原版蓝色。\n" +
                    "\n" +
                    "**3. 保留我的自定义色**\n" +
                    "始终使用自定义轮廓色。\n" +
                    "\n" +
                    "道路预览填充跟随辅助线的预览色。\n" +
                    "\n" +
                    "保留已保存的自定义色。"
                },
                { m_Settings.GetToolColorModeLocaleID("Recommended"), "1. 推荐" },
                { m_Settings.GetToolColorModeLocaleID("Vanilla"), "2. 原版工具颜色" },
                { m_Settings.GetToolColorModeLocaleID("Custom"), "3. 保留我的自定义色" },

                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.UseOverlapWarningColor)), "▪ 重叠警告色" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.UseOverlapWarningColor)),
                    "<建议启用>\n" +
                    "物体或网络因重叠无法放置时，保留原版鲑红色错误轮廓。\n" +
                    "专业工业农场半径等区域限制不会改变。\n" +
                    "\n" +
                    "适用于所有推土机 + 道路模式，不会覆盖已保存的颜色。"
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.UseCustomColorsForNetLanes)), "▪ 围栏/标线自定义色 (NetLanes)" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.UseCustomColorsForNetLanes)),
                    "<建议启用>\n" +
                    "\n" +
                    "放置围栏、树篱、标线等时使用自定义轮廓色和不透明度。\n" +
                    "\n" +
                    "- 普通道路跟随“推土机 + 道路”设置。\n" +
                    "- 关闭后使用原版蓝色。\n" +
                    "- 启用重叠警告色时优先使用警告色。"
                },

                // Panel style
                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.PanelStyle)), "▪ 面板样式" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.PanelStyle)),
                    "**暗色（原版）**\n" +
                    "- 适配经典或现代 UI。\n" +
                    "- 跟随游戏界面不透明度设置。\n" +
                    "\n" +
                    "**玻璃（自定义）**\n" +
                    "- 较亮的半透明背景。\n" +
                    "- 用下方滑块调整不透明度。\n" +
                    "\n" +
                    "仅影响 Hover Colors 面板。"
                },
                { m_Settings.GetPanelStyleLocaleID("Dark"), "暗色（原版）" },
                { m_Settings.GetPanelStyleLocaleID("Glass"), "玻璃（自定义）" },

                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.LauncherLocation)), "▪ 面板按钮位置" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.LauncherLocation)),
                    "选择左上角或右上角（同时显示在通用模组菜单），也可仅在菜单中显示。\n\n**通用模组菜单** = 右下角 Paradox 图标。更改立即生效。"
                },
                { m_Settings.GetLauncherLocationLocaleID("TopLeft"), "左上角 + 通用菜单" },
                { m_Settings.GetLauncherLocationLocaleID("TopRight"), "右上角 + 通用菜单（默认）" },
                { m_Settings.GetLauncherLocationLocaleID("UniversalMenu"), "仅通用模组菜单" },

                // Panel opacity
                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.PanelOpacityPercent)), "▪ 面板不透明度" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.PanelOpacityPercent)),
                    "**玻璃（自定义）**面板的背景不透明度。\n" +
                    "\n" +
                    "**30%** = 最透明。\n" +
                    "**100%** = 接近完全不透明，但仍能看到一点城市。\n" +
                    "\n" +
                    "只改变背景；文字、图标和色块一直清晰。\n" +
                    "\n" +
                    "**暗色（原版）**跟随游戏的界面不透明度，所以会隐藏此滑块。"
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.PanelTooltipsEnabled)), "▪ 显示提示（推荐）" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.PanelTooltipsEnabled)),
                    "<保持开启>\n" +
                    "\n" +
                    "鼠标悬停按钮时显示帮助。\n" +
                    "\n" +
                    "关闭后可点标题栏 (i) 重新开启。\n" +
                    "\n" +
                    "只能在此选项菜单关闭提示。"
                },

                // Reset buttons
                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.ResetModDefaults)), "重置为 Mod 默认值" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.ResetModDefaults)),
                    "恢复 Hover Colors 默认设置，包括区域共用颜色。地表和采掘区随缩放调整大小开启，地区和公园地区关闭。\n" +
                    "同时重置 HC 地区及公园地区的显示设置。\n" +
                    "\n" +
                    "**已保存的预设（A、B 组）将被清除。**\n" +
                    "保留各区域自定义颜色、名称和快捷键。"
                },
                { m_Settings.GetOptionWarningLocaleID(nameof(HoverColorsSettings.ResetModDefaults)),
                    "重置所有 Hover Colors 设置？\n" +
                    "\n" +
                    "保存的预设（Set A 和 Set B）将被删除。"
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.ResetColorsToVanilla)), "重置为原版颜色" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.ResetColorsToVanilla)),
                    "恢复游戏默认高亮、辅助线、区域共用颜色、线宽和地图边界。\n" +
                    "地表及采掘区边线、控制点：100%；关闭随缩放调整大小。\n" +
                    "\n" +
                    "保留各区域自定义颜色、名称、工具行为、预设、面板设置和快捷键。\n" +
                    "保留地区名称和范围的显示设置。\n" +
                    "单独设置的颜色可在区域面板中全部重置。"
                },
                { m_Settings.GetOptionWarningLocaleID(nameof(HoverColorsSettings.ResetColorsToVanilla)),
                    "将本 mod 控制的颜色恢复为游戏原版外观？\n" +
                    "\n" +
                    "预设、工具行为和面板选项会保留。"
                },

                // Keybinds
                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.TogglePanelBinding)), "打开/关闭主面板" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.TogglePanelBinding)),
                    "用于<打开 / 关闭>城市内颜色面板的快捷键。"
                },
                { m_Settings.GetBindingKeyLocaleID(Mod.kTogglePanelActionName), "切换 Hover Colors 面板" },

                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.ToggleHoverHighlightsBinding)), "显示/隐藏悬停高亮" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.ToggleHoverHighlightsBinding)),
                    "标题栏眼睛按钮的可选快捷键：一键开关高亮和填充。\n" +
                    "默认未绑定，可自选按键。"
                },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleHighlightsActionName), "眼睛按钮：切换悬停高亮" },



                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.ToggleInvisibleNetworksBinding)), "显示或隐藏隐形网络" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.ToggleInvisibleNetworksBinding)), "可选：显示/隐藏隐形网络虚线。默认未绑定快捷键。" },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleInvisibleNetworksActionName), "显示或隐藏隐形网络" },

                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.TogglePresetBinding)), "切换预设 1+2" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.TogglePresetBinding)),
                    "快捷键用于切换\n" +
                    "<预设 1 和预设 2>。"
                },
                { m_Settings.GetBindingKeyLocaleID(Mod.kTogglePresetActionName), "在预设 1 和 2 间切换" },

                // About name + version
                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.NameText)), "Mod" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.NameText)), string.Empty },

                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.VersionText)), "版本" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.VersionText)), string.Empty },

                // About Paradox Mods link button
                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.OpenParadox)), "Mochi 的 Paradox Mods" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.OpenParadox)), "**打开作者的 Paradox Mods 页面。**" },

                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.MochiDedicationText)),
                    "深情怀念 Mochi。"
                },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.MochiDedicationText)),
                    "此 mod 献给 Mochi。\n" +
                    "她是一只深爱的小狗，7 岁时被收养，\n" +
                    "带来了 13 年的爱与快乐。\n" +
                    "没有 Mochi，就不会有这个 mod。"
                },
            };
        }

        public void Unload()
        {
        }
    }
}
