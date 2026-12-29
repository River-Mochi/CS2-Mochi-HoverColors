// <copyright file="LocaleEN.cs" company="River-Mochi">
// Copyright (C) 2026 River-Mochi.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// Copyright and license notices MUST be preserved.
// ================= </copyright> ======================

// File: Localization/LocaleEN.cs
// Purpose: English (en-US) strings for the Options Menu.
// Strings for the in-city cohtml panel live separately in L10n/lang/en-US.json.

namespace HoverColors
{
    using System.Collections.Generic;
    using Colossal;

    public class LocaleEN : IDictionarySource
    {
        private readonly HoverColorsSettings m_Settings;

        public LocaleEN(HoverColorsSettings settings)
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
                { m_Settings.GetOptionTabLocaleID(HoverColorsSettings.Actions), "Actions" },
                { m_Settings.GetOptionTabLocaleID(HoverColorsSettings.KeyBindings), "Key Bindings" },
                { m_Settings.GetOptionTabLocaleID(HoverColorsSettings.About), "About" },

                // Groups
                { m_Settings.GetOptionGroupLocaleID(HoverColorsSettings.kToolColors), "Tool Color Behavior" },
                { m_Settings.GetOptionGroupLocaleID(HoverColorsSettings.kPanel), "Panel" },
                { m_Settings.GetOptionGroupLocaleID(HoverColorsSettings.kReset), "Reset" },
                { m_Settings.GetOptionGroupLocaleID(HoverColorsSettings.kKeyBindings), "Key bindings" },
                // AboutInfo + AboutLinks intentionally have empty group headers.
                { m_Settings.GetOptionGroupLocaleID(HoverColorsSettings.kAboutInfo), string.Empty },
                { m_Settings.GetOptionGroupLocaleID(HoverColorsSettings.kAboutLinks), string.Empty },
                { m_Settings.GetOptionGroupLocaleID(HoverColorsSettings.kAboutDedication), "Dedication" },

                // Tool color behavior
                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.ToolColorMode)), "▪ Bulldozer + Roads" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.ToolColorMode)),
                    "Controls outline colors while bulldozing or using road and path tools.\n" +
                    "\n" +
                    "**1. Recommended**\n" +
                    "Yellow for bulldozing; softer blue edges when building roads and paths. Ordinary road hover keeps your custom Outline color.\n" +
                    "\n" +
                    "**2. Vanilla tool colors**\n" +
                    "Uses the game's normal blue.\n" +
                    "\n" +
                    "**3. Keep my custom color**\n" +
                    "Uses your chosen outline color everywhere.\n" +
                    "\n" +
                    "Road preview fill follows the Guidelines preview swatch.\n" +
                    "\n" +
                    "Your saved custom color is kept."
                },
                { m_Settings.GetToolColorModeLocaleID("Recommended"), "1. Recommended" },
                { m_Settings.GetToolColorModeLocaleID("Vanilla"), "2. Vanilla tool colors" },
                { m_Settings.GetToolColorModeLocaleID("Custom"), "3. Keep my custom color" },

                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.UseOverlapWarningColor)), "▪ Overlap warning color" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.UseOverlapWarningColor)),
                    "<Enabled is recommended>\n" +
                    "Keeps the game's vanilla salmon red outline visible when object or network placement is blocked by overlapping items.\n" +
                    "Area limits, like Specialized Industry farm radius guides, are left alone.\n" +
                    "\n" +
                    "Works with all Bulldozer + Roads modes and does not overwrite your saved custom color."
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.UseCustomColorsForNetLanes)), "▪ Custom colors for fences/markings (NetLanes)" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.UseCustomColorsForNetLanes)),
                    "<Enabled is recommended>\n" +
                    "\n" +
                    "Use your custom outline color and opacity when placing fences, hedges, markings and similar items.\n" +
                    "\n" +
                    "- Normal roads follow the Bulldozer + Roads setting.\n" +
                    "- Disable to use vanilla blue instead.\n" +
                    "- Overlap warning color takes priority when enabled."
                },

                // Panel style

                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.PanelStyle)), "▪ Panel style" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.PanelStyle)),
                    "**Dark (Vanilla)**\n" +
                    "- Matches your Legacy or Modern UI skin.\n" +
                    "- Follows the game's Interface Opacity setting.\n" +
                    "\n" +
                    "**Glass (Custom)**\n" +
                    "- Lighter, slightly transparent background.\n" +
                    "- Adjustable opacity using the slider below.\n" +
                    "\n" +
                    "Only affects the Hover Colors panel."
                },
                { m_Settings.GetPanelStyleLocaleID("Dark"), "Dark (Vanilla)" },
                { m_Settings.GetPanelStyleLocaleID("Glass"), "Glass (Custom)" },

                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.LauncherLocation)), "▪ Panel button location" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.LauncherLocation)),
                    "Choose top right or left (plus Universal Mod Menu), or the menu only.\n" +
                    "\n" +
                    "**Universal Mod Menu** = Paradox icon at the bottom right. The corner button moves immediately."
                },
                { m_Settings.GetLauncherLocationLocaleID("TopLeft"), "Top left + Universal" },
                { m_Settings.GetLauncherLocationLocaleID("TopRight"), "Top right + Universal (default)" },
                { m_Settings.GetLauncherLocationLocaleID("UniversalMenu"), "Universal Mod Menu only" },

                // Panel opacity
                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.PanelOpacityPercent)), "▪ Panel opacity" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.PanelOpacityPercent)),
                    "Background opacity for the **Glass (Custom)** panel.\n" +
                    "\n" +
                    "**30%** is the most see-through and clear look.\n" +
                    "**100%** is nearly solid, keeping a trace of the city showing.\n" +
                    "\n" +
                    "Only the background changes. Text, icons and swatches stay fully readable at every setting.\n" +
                    "\n" +
                    "**Dark (Vanilla)** follows the game's own Interface Opacity setting instead, so this slider is hidden when it is selected."
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.PanelTooltipsEnabled)), "▪ Show tooltips (recommended)" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.PanelTooltipsEnabled)),
                    "<Keep this ON>\n" +
                    "\n" +
                    "Shows help when hovering over panel buttons.\n" +
                    "\n" +
                    "If disabled, click the title-bar (i) button to turn tooltips back on.\n" +
                    "\n" +
                    "Tooltips can only be disabled here in Options."
                },


                // Reset buttons
                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.ResetModDefaults)), "Reset to Mod Defaults" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.ResetModDefaults)),
                    "Restore Hover Colors defaults, including shared district colors. Surface and Extractor zoom scaling ON; district and park district zoom scaling OFF.\n" +
                    "HC's district and park district visibility preferences are reset.\n" +
                    "\n" +
                    "**Saved presets (Set A and Set B) are erased.**\n" +
                    "Individual district colors, names and keybindings are kept."
                },
                { m_Settings.GetOptionWarningLocaleID(nameof(HoverColorsSettings.ResetModDefaults)),
                    "Reset every Hover Colors setting to a fresh install?\n\nYour saved presets (Set A and Set B) will be erased." },

                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.ResetColorsToVanilla)), "Reset Colors to Vanilla" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.ResetColorsToVanilla)),
                    "Restore game-default highlights, guidelines, shared district colors, widths and map borders.\n" +
                    "Surface and Extractor borders and points: 100%; Scale with zoom OFF.\n" +
                    "\n" +
                    "Individual district colors, names, tool behavior, saved presets, panel options and keybindings are kept.\n" +
                    "District name and area visibility is kept.\n" +
                    "Use Reset All in the District panel to restore individual colors."
                },
                { m_Settings.GetOptionWarningLocaleID(nameof(HoverColorsSettings.ResetColorsToVanilla)),
                    "Reset the colors this mod controls back to the game's own look?\n\nPresets, tool behavior and panel options are kept." },

                // Keybinds
                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.TogglePanelBinding)), "Main panel open/close" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.TogglePanelBinding)),
                    "Hotkey shortcut to <open / close> the in-city Color Panel." },
                { m_Settings.GetBindingKeyLocaleID(Mod.kTogglePanelActionName), "Toggle Hover Colors panel" },

                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.ToggleHoverHighlightsBinding)), "Show/hide hover highlights" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.ToggleHoverHighlightsBinding)),
                    "Optional hotkey for the title-bar Eyeball button: instant Highlight + Fill color Off/On.\n" +
                    "Unbound by default, pick what you like." },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleHighlightsActionName), "Eyeball, toggle all hover highlights" },



                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.ToggleInvisibleNetworksBinding)), "Show or hide invisible networks" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.ToggleInvisibleNetworksBinding)), "Optional: show/hide invisible network dashes. Unbound by default." },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleInvisibleNetworksActionName), "Show or hide invisible networks" },

                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.TogglePresetBinding)), "Toggle presets 1+2" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.TogglePresetBinding)),
                    "Hotkey shortcut to flip between\n" +
                    "<preset slot 1 and slot 2>." },
                { m_Settings.GetBindingKeyLocaleID(Mod.kTogglePresetActionName), "Toggle between presets 1 and 2" },

                // About name + version
                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.NameText)), "Mod" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.NameText)), string.Empty },

                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.VersionText)), "Version" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.VersionText)), string.Empty },

                // About Paradox Mods link button
                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.OpenParadox)), "Mochi's Paradox Mods" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.OpenParadox)), "**Open the author's Paradox Mods page.**" },

                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.MochiDedicationText)),
                    "In loving memory of Mochi."
                },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.MochiDedicationText)),
                    "This mod is dedicated to Mochi.\n" +
                    "She was a beloved doggie, adopted at age 7,\n" +
                    "and then gave 13 years of love and joy.\n" +
                    "This mod would not be possible without Mochi."
                },
            };
        }

        public void Unload()
        {
        }
    }
}
