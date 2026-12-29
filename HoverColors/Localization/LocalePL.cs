// <copyright file="LocalePL.cs" company="River-Mochi">
// Copyright (C) 2026 River-Mochi.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// Copyright and license notices MUST be preserved.
// ================= </copyright> ======================

// File: Localization/LocalePL.cs
// Purpose: Polish (pl-PL) strings for the Options Menu.
// Strings for the in-city cohtml panel live separately in L10n/lang/pl-PL.json.

namespace HoverColors
{
    using System.Collections.Generic;
    using Colossal;

    public class LocalePL : IDictionarySource
    {
        private readonly HoverColorsSettings m_Settings;

        public LocalePL(HoverColorsSettings settings)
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
                { m_Settings.GetOptionTabLocaleID(HoverColorsSettings.Actions), "Akcje" },
                { m_Settings.GetOptionTabLocaleID(HoverColorsSettings.KeyBindings), "Skróty" },
                { m_Settings.GetOptionTabLocaleID(HoverColorsSettings.About), "O modzie" },

                // Groups
                { m_Settings.GetOptionGroupLocaleID(HoverColorsSettings.kToolColors), "Kolory narzędzi" },
                { m_Settings.GetOptionGroupLocaleID(HoverColorsSettings.kPanel), "Panel" },
                { m_Settings.GetOptionGroupLocaleID(HoverColorsSettings.kReset), "Resetowanie" },
                { m_Settings.GetOptionGroupLocaleID(HoverColorsSettings.kKeyBindings), "Skróty" },
                // AboutInfo + AboutLinks intentionally have empty group headers.
                { m_Settings.GetOptionGroupLocaleID(HoverColorsSettings.kAboutInfo), string.Empty },
                { m_Settings.GetOptionGroupLocaleID(HoverColorsSettings.kAboutLinks), string.Empty },
                { m_Settings.GetOptionGroupLocaleID(HoverColorsSettings.kAboutDedication), "Dedykacja" },

                // Tool color behavior
                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.ToolColorMode)), "▪ Buldożer + drogi" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.ToolColorMode)),
                    "Kolory obrysu podczas wyburzania i budowy dróg oraz ścieżek.\n" +
                    "\n" +
                    "**1. Zalecane**\n" +
                    "Żółty przy wyburzaniu, łagodniejszy niebieski przy budowie dróg i ścieżek. Zwykłe najechanie na drogę zachowuje własny kolor obrysu.\n" +
                    "\n" +
                    "**2. Kolory vanilla**\n" +
                    "Używa standardowego niebieskiego koloru gry.\n" +
                    "\n" +
                    "**3. Zachowaj mój kolor**\n" +
                    "Wszędzie używa wybranego koloru obrysu.\n" +
                    "\n" +
                    "Wypełnienie podglądu drogi korzysta z koloru podglądu w Prowadnicach.\n" +
                    "\n" +
                    "Zapisany kolor zostaje zachowany."
                },
                { m_Settings.GetToolColorModeLocaleID("Recommended"), "1. Zalecane" },
                { m_Settings.GetToolColorModeLocaleID("Vanilla"), "2. Kolory vanilla" },
                { m_Settings.GetToolColorModeLocaleID("Custom"), "3. Zachowaj mój kolor" },

                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.UseOverlapWarningColor)), "▪ Kolor ostrzeżenia o kolizji" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.UseOverlapWarningColor)),
                    "<Włączenie zalecane>\n" +
                    "Pokazuje łososiowy obrys vanilla, gdy obiektu lub sieci nie można postawić przez nakładanie.\n" +
                    "Limity obszaru, np. promienie farm przemysłu specjalnego, pozostają bez zmian.\n" +
                    "\n" +
                    "Działa ze wszystkimi trybami Buldożer + drogi i nie nadpisuje zapisanego koloru."
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.UseCustomColorsForNetLanes)), "▪ Własne kolory ogrodzeń/oznakowania (NetLanes)" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.UseCustomColorsForNetLanes)),
                    "<Zalecane włączenie>\n" +
                    "\n" +
                    "Używa twojego koloru i krycia obrysu przy stawianiu ogrodzeń, żywopłotów, oznakowania itp.\n" +
                    "\n" +
                    "- Zwykłe drogi korzystają z ustawienia Buldożer + drogi.\n" +
                    "- Wyłącz, aby używać niebieskiego koloru gry.\n" +
                    "- Kolor ostrzeżenia o kolizji ma pierwszeństwo, jeśli jest włączony."
                },

                // Panel style
                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.PanelStyle)), "▪ Styl panelu" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.PanelStyle)),
                    "**Ciemny (Vanilla)**\n" +
                    "- Pasuje do Legacy UI lub Modern UI.\n" +
                    "- Korzysta z ustawień krycia interfejsu gry.\n" +
                    "\n" +
                    "**Szkło (Własny)**\n" +
                    "- Jaśniejsze, lekko przezroczyste tło.\n" +
                    "- Krycie regulowane suwakiem poniżej.\n" +
                    "\n" +
                    "Dotyczy tylko panelu Hover Colors."
                },
                { m_Settings.GetPanelStyleLocaleID("Dark"), "Ciemny (Vanilla)" },
                { m_Settings.GetPanelStyleLocaleID("Glass"), "Szkło (Własny)" },

                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.LauncherLocation)), "▪ Położenie przycisku panelu" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.LauncherLocation)),
                    "Wybierz lewy lub prawy górny róg (również w Universal Mod Menu) albo tylko to menu.\n\n**Universal Mod Menu** = ikona Paradox w prawym dolnym rogu. Zmiana działa od razu."
                },
                { m_Settings.GetLauncherLocationLocaleID("TopLeft"), "Lewy górny róg + Universal" },
                { m_Settings.GetLauncherLocationLocaleID("TopRight"), "Prawy górny róg + Universal (domyślnie)" },
                { m_Settings.GetLauncherLocationLocaleID("UniversalMenu"), "Tylko Universal Mod Menu" },

                // Panel opacity
                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.PanelOpacityPercent)), "▪ Krycie panelu" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.PanelOpacityPercent)),
                    "Krycie tła panelu **Szkło (Własny)**.\n" +
                    "\n" +
                    "**30%** = najbardziej przezroczyste.\n" +
                    "**100%** = prawie pełne, ale trochę miasta nadal widać.\n" +
                    "\n" +
                    "Zmienia się tylko tło; tekst, ikony i próbki kolorów pozostają czytelne.\n" +
                    "\n" +
                    "**Ciemny (Vanilla)** korzysta z krycia interfejsu gry, więc ten suwak jest ukryty."
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.PanelTooltipsEnabled)), "▪ Pokaż dymki (zalecane)" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.PanelTooltipsEnabled)),
                    "<Zostaw włączone>\n" +
                    "\n" +
                    "Pokazuje pomoc po najechaniu na przyciski.\n" +
                    "\n" +
                    "Włącz ponownie przyciskiem (i) na pasku tytułu.\n" +
                    "\n" +
                    "Wyłączyć można tylko tutaj, w opcjach."
                },

                // Reset buttons
                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.ResetModDefaults)), "Przywróć domyślne moda" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.ResetModDefaults)),
                    "Przywraca ustawienia domyślne Hover Colors, w tym wspólne kolory dzielnic. Skalowanie z zoomem włączone dla powierzchni i obszarów wydobycia, wyłączone dla dzielnic i dzielnic parkowych.\n" +
                    "Resetuje też ustawienia widoczności dzielnic i dzielnic parkowych w HC.\n" +
                    "\n" +
                    "**Zapisane presety (zestawy A i B) zostaną usunięte.**\n" +
                    "Indywidualne kolory, nazwy dzielnic i skróty pozostają bez zmian."
                },
                { m_Settings.GetOptionWarningLocaleID(nameof(HoverColorsSettings.ResetModDefaults)),
                    "Przywrócić wszystkie ustawienia Hover Colors?\n" +
                    "\n" +
                    "Zapisane presety (Set A i Set B) zostaną usunięte."
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.ResetColorsToVanilla)), "Przywróć kolory vanilla" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.ResetColorsToVanilla)),
                    "Przywraca domyślne podświetlenia, prowadnice, wspólne kolory dzielnic, grubości i granice mapy.\n" +
                    "Obramowania i punkty powierzchni oraz obszarów wydobycia: 100%; skalowanie z zoomem wyłączone.\n" +
                    "\n" +
                    "Indywidualne kolory, nazwy, działanie narzędzi, presety, opcje panelu i skróty pozostają bez zmian.\n" +
                    "Widoczność nazw i obszarów pozostaje bez zmian.\n" +
                    "Aby przywrócić indywidualne kolory, użyj resetowania wszystkich w panelu dzielnic."
                },
                { m_Settings.GetOptionWarningLocaleID(nameof(HoverColorsSettings.ResetColorsToVanilla)),
                    "Przywrócić kolory sterowane przez mod do wyglądu gry?\n" +
                    "\n" +
                    "Presety, narzędzia i opcje panelu zostają."
                },

                // Keybinds
                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.TogglePanelBinding)), "Otwórz/zamknij panel główny" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.TogglePanelBinding)),
                    "Skrót do <otwarcia / zamknięcia> panelu kolorów w mieście."
                },
                { m_Settings.GetBindingKeyLocaleID(Mod.kTogglePanelActionName), "Przełącz panel Hover Colors" },

                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.ToggleHoverHighlightsBinding)), "Pokaż/ukryj podświetlenie kursora" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.ToggleHoverHighlightsBinding)),
                    "Opcjonalny skrót przycisku oka na pasku tytułu: natychmiast przełącza podświetlenie i wypełnienie.\n" +
                    "Domyślnie bez przypisania, wybierz klawisz."
                },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleHighlightsActionName), "Oko: przełącz podświetlenie" },



                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.ToggleInvisibleNetworksBinding)), "Pokaż lub ukryj niewidoczne sieci" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.ToggleInvisibleNetworksBinding)), "Opcjonalnie: pokaż/ukryj przerywane linie niewidocznych sieci. Domyślnie bez przypisania." },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleInvisibleNetworksActionName), "Pokaż lub ukryj niewidoczne sieci" },

                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.TogglePresetBinding)), "Przełącz presety 1+2" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.TogglePresetBinding)),
                    "Skrót do przełączania między\n" +
                    "<presetem 1 i presetem 2>."
                },
                { m_Settings.GetBindingKeyLocaleID(Mod.kTogglePresetActionName), "Przełącz między presetami 1 i 2" },

                // About name + version
                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.NameText)), "Mod" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.NameText)), string.Empty },

                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.VersionText)), "Wersja" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.VersionText)), string.Empty },

                // About Paradox Mods link button
                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.OpenParadox)), "Paradox Mods Mochi" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.OpenParadox)), "**Otwórz stronę autora w Paradox Mods.**" },

                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.MochiDedicationText)),
                    "Pamięci ukochanej Mochi."
                },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.MochiDedicationText)),
                    "Ten mod jest dedykowany Mochi.\n" +
                    "Była ukochaną suczką, adoptowaną w wieku 7 lat,\n" +
                    "i dała 13 lat miłości oraz radości.\n" +
                    "Ten mod nie powstałby bez Mochi."
                },
            };
        }

        public void Unload()
        {
        }
    }
}
