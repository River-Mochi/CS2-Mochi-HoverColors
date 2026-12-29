// <copyright file="LocaleIT.cs" company="River-Mochi">
// Copyright (C) 2026 River-Mochi.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// Copyright and license notices MUST be preserved.
// ================= </copyright> ======================

// File: Localization/LocaleIT.cs
// Purpose: Italian (it-IT) strings for the Options Menu.
// Strings for the in-city cohtml panel live separately in L10n/lang/it-IT.json.

namespace HoverColors
{
    using System.Collections.Generic;
    using Colossal;

    public class LocaleIT : IDictionarySource
    {
        private readonly HoverColorsSettings m_Settings;

        public LocaleIT(HoverColorsSettings settings)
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
                { m_Settings.GetOptionTabLocaleID(HoverColorsSettings.Actions), "Azioni" },
                { m_Settings.GetOptionTabLocaleID(HoverColorsSettings.KeyBindings), "Tasti rapidi" },
                { m_Settings.GetOptionTabLocaleID(HoverColorsSettings.About), "Info" },

                // Groups
                { m_Settings.GetOptionGroupLocaleID(HoverColorsSettings.kToolColors), "Colori strumenti" },
                { m_Settings.GetOptionGroupLocaleID(HoverColorsSettings.kPanel), "Pannello" },
                { m_Settings.GetOptionGroupLocaleID(HoverColorsSettings.kReset), "Ripristina" },
                { m_Settings.GetOptionGroupLocaleID(HoverColorsSettings.kKeyBindings), "Tasti rapidi" },
                // AboutInfo + AboutLinks intentionally have empty group headers.
                { m_Settings.GetOptionGroupLocaleID(HoverColorsSettings.kAboutInfo), string.Empty },
                { m_Settings.GetOptionGroupLocaleID(HoverColorsSettings.kAboutLinks), string.Empty },
                { m_Settings.GetOptionGroupLocaleID(HoverColorsSettings.kAboutDedication), "Dedica" },

                // Tool color behavior
                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.ToolColorMode)), "▪ Bulldozer + strade" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.ToolColorMode)),
                    "Colori del contorno durante demolizione o costruzione di strade e sentieri.\n" +
                    "\n" +
                    "**1. Consigliato**\n" +
                    "Giallo per demolire; blu più tenue per costruire strade e sentieri. Il normale passaggio del mouse sulle strade mantiene il tuo colore del contorno.\n" +
                    "\n" +
                    "**2. Colori vanilla**\n" +
                    "Usa il blu normale del gioco.\n" +
                    "\n" +
                    "**3. Tieni il mio colore**\n" +
                    "Usa ovunque il tuo colore del contorno.\n" +
                    "\n" +
                    "Il riempimento dell’anteprima stradale segue il colore anteprima delle Guide.\n" +
                    "\n" +
                    "Il colore salvato viene conservato."
                },
                { m_Settings.GetToolColorModeLocaleID("Recommended"), "1. Consigliato" },
                { m_Settings.GetToolColorModeLocaleID("Vanilla"), "2. Colori vanilla" },
                { m_Settings.GetToolColorModeLocaleID("Custom"), "3. Tieni il mio colore" },

                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.UseOverlapWarningColor)), "▪ Colore avviso sovrapposizione" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.UseOverlapWarningColor)),
                    "<Si consiglia di attivare>\n" +
                    "Mantiene il contorno vanilla rosso salmone quando un oggetto o rete non può essere piazzato per sovrapposizione.\n" +
                    "I limiti area, come i raggi delle fattorie specializzate, restano invariati.\n" +
                    "\n" +
                    "Funziona con tutti i modi Bulldozer + strade senza sovrascrivere il colore salvato."
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.UseCustomColorsForNetLanes)), "▪ Colori propri per recinzioni/segnaletica (NetLanes)" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.UseCustomColorsForNetLanes)),
                    "<Si consiglia di attivare>\n" +
                    "\n" +
                    "Usa il tuo colore del contorno e l’opacità per posare recinzioni, siepi, segnaletica e simili.\n" +
                    "\n" +
                    "- Le strade normali seguono Bulldozer + strade.\n" +
                    "- Disattiva per usare il blu vanilla.\n" +
                    "- Il colore di avviso sovrapposizione ha priorità se attivo."
                },

                // Panel style
                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.PanelStyle)), "▪ Stile pannello" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.PanelStyle)),
                    "**Scuro (Vanilla)**\n" +
                    "- Si adatta a Legacy UI o Modern UI.\n" +
                    "- Segue l’opacità interfaccia del gioco.\n" +
                    "\n" +
                    "**Vetro (Personalizzato)**\n" +
                    "- Sfondo più chiaro e leggermente trasparente.\n" +
                    "- Opacità regolabile con lo slider qui sotto.\n" +
                    "\n" +
                    "Vale solo per il pannello Hover Colors."
                },
                { m_Settings.GetPanelStyleLocaleID("Dark"), "Scuro (Vanilla)" },
                { m_Settings.GetPanelStyleLocaleID("Glass"), "Vetro (Personalizzato)" },

                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.LauncherLocation)), "▪ Posizione del pulsante del pannello" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.LauncherLocation)),
                    "Scegli l’angolo in alto a sinistra o destra (anche nel menu universale), oppure solo il menu.\n\n**Universal Mod Menu** = icona Paradox in basso a destra. Il cambio è immediato."
                },
                { m_Settings.GetLauncherLocationLocaleID("TopLeft"), "In alto a sinistra + Universal" },
                { m_Settings.GetLauncherLocationLocaleID("TopRight"), "In alto a destra + Universal (predefinito)" },
                { m_Settings.GetLauncherLocationLocaleID("UniversalMenu"), "Solo Universal Mod Menu" },

                // Panel opacity
                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.PanelOpacityPercent)), "▪ Opacità pannello" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.PanelOpacityPercent)),
                    "Opacità dello sfondo del pannello **Vetro (Personalizzato)**.\n" +
                    "\n" +
                    "**30%** = più trasparente.\n" +
                    "**100%** = quasi opaco, ma lascia intravedere la città.\n" +
                    "\n" +
                    "Cambia solo lo sfondo; testo, icone e colori restano leggibili.\n" +
                    "\n" +
                    "**Scuro (Vanilla)** segue l’Opacità interfaccia del gioco, quindi questo slider viene nascosto."
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.PanelTooltipsEnabled)), "▪ Mostra tooltip (consigliato)" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.PanelTooltipsEnabled)),
                    "<Lascialo attivo>\n" +
                    "\n" +
                    "Mostra aiuto passando sui pulsanti.\n" +
                    "\n" +
                    "Per riattivare i tooltip, clicca (i) nella barra del titolo.\n" +
                    "\n" +
                    "Si possono disattivare solo qui, in Opzioni."
                },

                // Reset buttons
                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.ResetModDefaults)), "Ripristina valori del mod" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.ResetModDefaults)),
                    "Ripristina le impostazioni predefinite di Hover Colors, inclusi i colori comuni dei distretti. Ridimensionamento con lo zoom attivo per superfici ed estrattori, disattivo per distretti e distretti parco.\n" +
                    "Ripristina anche la visibilità dei distretti e dei distretti parco in HC.\n" +
                    "\n" +
                    "**I preset salvati (gruppi A e B) vengono cancellati.**\n" +
                    "I colori individuali, i nomi dei distretti e le scorciatoie restano invariati."
                },
                { m_Settings.GetOptionWarningLocaleID(nameof(HoverColorsSettings.ResetModDefaults)),
                    "Ripristinare tutte le impostazioni Hover Colors?\n" +
                    "\n" +
                    "I preset salvati (Set A e Set B) verranno cancellati."
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.ResetColorsToVanilla)), "Ripristina colori vanilla" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.ResetColorsToVanilla)),
                    "Ripristina evidenziazioni, guide, colori comuni dei distretti, spessori e confini della mappa del gioco.\n" +
                    "Bordi e punti di superfici ed estrazione: 100%; ridimensionamento con lo zoom disattivato.\n" +
                    "\n" +
                    "Colori individuali, nomi, comportamento degli strumenti, preset, opzioni del pannello e scorciatoie restano invariati.\n" +
                    "La visibilità di nomi e aree resta invariata.\n" +
                    "Usa Ripristina tutto nel pannello distretti per ripristinare i colori individuali."
                },
                { m_Settings.GetOptionWarningLocaleID(nameof(HoverColorsSettings.ResetColorsToVanilla)),
                    "Ripristinare i colori controllati dal mod all’aspetto del gioco?\n" +
                    "\n" +
                    "Preset, strumenti e opzioni pannello restano invariati."
                },

                // Keybinds
                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.TogglePanelBinding)), "Apri/chiudi pannello principale" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.TogglePanelBinding)),
                    "Scorciatoia per <aprire / chiudere> il pannello Colori in città."
                },
                { m_Settings.GetBindingKeyLocaleID(Mod.kTogglePanelActionName), "Attiva/disattiva pannello Hover Colors" },

                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.ToggleHoverHighlightsBinding)), "Mostra/nascondi evidenziazione al passaggio" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.ToggleHoverHighlightsBinding)),
                    "Tasto opzionale del pulsante Occhio nella barra del titolo: attiva/disattiva subito evidenziazione e riempimento.\n" +
                    "Non assegnato di default; scegli il tuo tasto."
                },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleHighlightsActionName), "Occhio: mostra/nascondi evidenziazione" },



                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.ToggleInvisibleNetworksBinding)), "Mostra o nascondi le reti invisibili" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.ToggleInvisibleNetworksBinding)), "Facoltativo: mostra/nascondi i tratteggi delle reti invisibili. Non assegnato di default." },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleInvisibleNetworksActionName), "Mostra o nascondi le reti invisibili" },

                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.TogglePresetBinding)), "Alterna preset 1+2" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.TogglePresetBinding)),
                    "Tasto rapido per passare tra\n" +
                    "<slot preset 1 e slot 2>."
                },
                { m_Settings.GetBindingKeyLocaleID(Mod.kTogglePresetActionName), "Passa tra preset 1 e 2" },

                // About name + version
                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.NameText)), "Mod" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.NameText)), string.Empty },

                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.VersionText)), "Versione" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.VersionText)), string.Empty },

                // About Paradox Mods link button
                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.OpenParadox)), "Paradox Mods di Mochi" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.OpenParadox)), "**Apri la pagina Paradox Mods dell’autore.**" },

                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.MochiDedicationText)),
                    "In ricordo di Mochi, con amore."
                },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.MochiDedicationText)),
                    "Questo mod è dedicato a Mochi.\n" +
                    "Era una cagnolina amata, adottata a 7 anni,\n" +
                    "e ha regalato 13 anni di amore e gioia.\n" +
                    "Questo mod non sarebbe possibile senza Mochi."
                },
            };
        }

        public void Unload()
        {
        }
    }
}
