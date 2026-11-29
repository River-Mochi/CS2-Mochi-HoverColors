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
                    "Controls temporary outline colors while bulldozer or road tools are active.\n" +
                    "\n" +
                    "**1. Recommended** uses the game's Warning color (yellow) for bulldoze. With a road or path tool active, it softens vanilla-blue highlight edges on new previews and existing segments under that tool. Ordinary existing-road hover still uses your Outline color. The broad new-road fill is controlled by the Guidelines preview swatch.\n" +
                    "**2. Vanilla tool colors** restores the game's normal vanilla blue while bulldoze or road tools are active.\n" +
                    "**3. Keep my custom color** uses your chosen color everywhere.\n" +
                    "\n" +
                    "Purpose: some users/testers find their custom color hard to see while bulldozing.\n" +
                    "This offers options for high visibility colors during tool usage.\n" +
                    "The separate road footprint guide follows the Guidelines preview swatch.\n" +
                    "This does not overwrite your automatically saved custom color in the color picker."
                },
                { m_Settings.GetToolColorModeLocaleID("Recommended"), "1. Recommended" },
                { m_Settings.GetToolColorModeLocaleID("Vanilla"), "2. Vanilla tool colors" },
                { m_Settings.GetToolColorModeLocaleID("Custom"), "3. Keep my custom color" },

                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.UseOverlapWarningColor)), "▪ Enable Overlapping items outline" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.UseOverlapWarningColor)),
                    "<Enabled is recommended>\n" +
                    "Keeps the game's vanilla salmon red outline visible when object or network placement is blocked by overlapping items.\n" +
                    "Area limits, like Specialized Industry farm radius guides, are left alone.\n" +
                    "\n" +
                    "Works with all Bulldozer + Roads modes and does not overwrite your saved custom color."
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.UseCustomColorsForNetLanes)), "▪ Allow custom colors for NetLanes" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.UseCustomColorsForNetLanes)),
                    "<Enabled is recommended>\n" +
                    "Use your saved HC color/transparency while placing NetLane detail items such as fences, hedges, markings, and similar lane-based tools.\n" +
                    "\n" +
                    "- Normal roads still follow the Bulldozer + Roads setting you picked from the drop-down list.\n" +
                    "- Disable this if you want those tools to use the game's vanilla blue outline color instead.\n" +
                    "- Overlapping error color still wins when enabled (vanilla error color = salmon red)."
                },

                // Panel style
                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.RoadEngineerMatchHC)), "Road Engineer panel - Vanilla-like style" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.RoadEngineerMatchHC)), "**Off (default):** Minimalist black panel.\n**On:** Vanilla-like blue-gray panel." },
                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.RoadEngineerPanelOpacity)), "Road Engineer panel opacity" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.RoadEngineerPanelOpacity)), "Adjust only the panel background; text and icons stay opaque." },
                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.DumpNetworkSlopeLimits)), "Log network slope limits" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.DumpNetworkSlopeLimits)), "Development report: scan loaded road, path and track prefabs once. Write their runtime and asset slope limits to HoverColors.log." },
                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.RoadEngineerEnabled)), "Auto show Road Engineer" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.RoadEngineerEnabled)), "Automatically open when drawing roads or paths. Off: open manually from the HC gear. Clutter Filter is independent." },
                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.PanelStyle)), "▪ Pick dark or glass panel" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.PanelStyle)),
                    "**Dark (Vanilla)** uses the game's own panel surface.\n" +
                    "- Matches your Legacy or Modern UI skin automatically.\n" +
                    "- Follows the game's own Interface Opacity setting.\n" +
                    "\n" +
                    "**Glass (Custom)** uses the lighter Hover Colors glass surface.\n" +
                    "- Keeps a trace of the city showing even at 100%.\n" +
                    "- Adds a Panel opacity slider below.\n" +
                    "\n" +
                    "Try both and see which you prefer! This only changes the background of this mod panel and not the game's UI.\n" +
                    "\n" +
                    "Tip: the game blurs what is behind every panel, which helps buttons and sliders stand out.\n" +
                    "Setting the game's own Interface Transparency to 0% turns that blur off for all panels, including this one. 1% or higher keeps it."
                },
                { m_Settings.GetPanelStyleLocaleID("Dark"), "Dark (Vanilla)" },
                { m_Settings.GetPanelStyleLocaleID("Glass"), "Glass (Custom)" },

                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.LauncherLocation)), "▪ Panel button location" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.LauncherLocation)),
                    "Choose a corner plus the Universal Mod Menu, or the Universal Mod Menu alone. The corner button moves immediately." },
                { m_Settings.GetLauncherLocationLocaleID("TopLeft"), "Top left + Universal" },
                { m_Settings.GetLauncherLocationLocaleID("TopRight"), "Top right + Universal" },
                { m_Settings.GetLauncherLocationLocaleID("UniversalMenu"), "Universal Mod Menu" },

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

                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.PanelTooltipsEnabled)), "▪ Show Tooltips (recommended)" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.PanelTooltipsEnabled)),
                    "<Keep this ON> is recommended for most players.\n" +
                    "Shows short help when hovering Hover Colors buttons.\n" +
                    "If disabled, click the title-bar Info (i) button to turn them back on. Or this checkbox at any time for tooltips on.\n" +
                    "To prevent mishaps: tooltips can only be disabled inside this Options menu."
                },


                // Reset buttons
                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.ResetModDefaults)), "Reset to Mod Defaults" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.ResetModDefaults)),
                    "Puts every Hover Colors setting back to a fresh install: colors, outline thickness, tool color behavior, guidelines, panel options and tooltips.\n" +
                    "\n" +
                    "**This also wipes your saved presets (Set A and Set B).**\n" +
                    "\n" +
                    "Keybindings are not affected.\n" +
                    "This is like installing Hover Colors for the first time."
                },
                { m_Settings.GetOptionWarningLocaleID(nameof(HoverColorsSettings.ResetModDefaults)),
                    "Reset every Hover Colors setting to a fresh install?\n\nYour saved presets (Set A and Set B) will be erased." },

                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.ResetColorsToVanilla)), "Reset Colors to Vanilla" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.ResetColorsToVanilla)),
                    "Hands the game its own look back: outline, owner highlight, fill, outline thickness, guidelines and districts.\n" +
                    "\n" +
                    "Everything else stays as you set it - Bulldozer/Roads behavior, tool preview areas, saved presets, panel options and keybindings.\n" +
                    "\n" +
                    "Note: this mod can be removed without any reset. Highlights go back to game defaults on their own.\n"+
                    "This is just a Quick Reset button to game color defaults."
                },
                { m_Settings.GetOptionWarningLocaleID(nameof(HoverColorsSettings.ResetColorsToVanilla)),
                    "Reset the colors this mod controls back to the game's own look?\n\nPresets, tool behavior and panel options are kept." },

                // Keybinds
                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.TogglePanelBinding)), "Main panel open/close" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.TogglePanelBinding)),
                    "Hotkey shortcut to <open / close> the in-city Color Panel." },
                { m_Settings.GetBindingKeyLocaleID(Mod.kTogglePanelActionName), "Toggle Hover Colors panel" },

                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.ToggleHoverHighlightsBinding)), "Quick Eyeball On/Off" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.ToggleHoverHighlightsBinding)),
                    "Optional hotkey for the title-bar Eyeball button: instant Highlight + Fill color Off/On.\n" +
                    "Ships unbound to avoid key conflicts." },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleHighlightsActionName), "Quick Eyeball On/Off" },

                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.ToggleRoadAngleTooltipsBinding)), "Road Clutter Filter" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.ToggleRoadAngleTooltipsBinding)),
                    "Hotkey to reduce clutter while drawing new roads or paths.\n" +
                    "Hides Cost, Place/Undo, and road mode hints.\n" +
                    "Angles and lengths stay visible. Slope is now beside the cursor so it's never hidden behind an angle tooltip."
                },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleRoadAngleTooltipsActionName), "Road Clutter Filter" },

                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.ToggleRoadLabelsBinding)), "Show/hide road labels" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.ToggleRoadLabelsBinding)), "Toggle construction measurements and hints while drawing roads or paths.\nWarnings and Anarchy status stay visible. Unbound by default." },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleRoadLabelsActionName), "Show/hide road labels" },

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
                    "and gave 13 years of love and joy.\n" +
                    "This mod would not be possible without Mochi."
                },
            };
        }

        public void Unload()
        {
        }
    }
}
