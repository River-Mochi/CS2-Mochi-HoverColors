// <copyright file="LocaleFR.cs" company="River-Mochi">
// Copyright (C) 2026 River-Mochi.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// Copyright and license notices MUST be preserved.
// ================= </copyright> ======================

// File: Localization/LocaleFR.cs
// Purpose: French (fr-FR) strings for the Options Menu.
// Strings for the in-city cohtml panel live separately in L10n/lang/fr-FR.json.

namespace HoverColors
{
    using System.Collections.Generic;
    using Colossal;

    public class LocaleFR : IDictionarySource
    {
        private readonly HoverColorsSettings m_Settings;

        public LocaleFR(HoverColorsSettings settings)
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
                { m_Settings.GetOptionTabLocaleID(HoverColorsSettings.KeyBindings), "Raccourcis" },
                { m_Settings.GetOptionTabLocaleID(HoverColorsSettings.About), "À propos" },

                // Groups
                { m_Settings.GetOptionGroupLocaleID(HoverColorsSettings.kToolColors), "Couleurs d'outil" },
                { m_Settings.GetOptionGroupLocaleID(HoverColorsSettings.kPanel), "Panneau" },
                { m_Settings.GetOptionGroupLocaleID(HoverColorsSettings.kReset), "Réinitialiser" },
                { m_Settings.GetOptionGroupLocaleID(HoverColorsSettings.kKeyBindings), "Raccourcis" },
                // AboutInfo + AboutLinks intentionally have empty group headers.
                { m_Settings.GetOptionGroupLocaleID(HoverColorsSettings.kAboutInfo), string.Empty },
                { m_Settings.GetOptionGroupLocaleID(HoverColorsSettings.kAboutLinks), string.Empty },
                { m_Settings.GetOptionGroupLocaleID(HoverColorsSettings.kAboutDedication), "Dédicace" },

                // Tool color behavior
                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.ToolColorMode)), "▪ Bulldozer + routes" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.ToolColorMode)),
                    "Couleurs du contour en démolition ou en construction de routes et chemins.\n" +
                    "\n" +
                    "**1. Recommandé**\n" +
                    "Jaune en démolition ; bleu plus doux en construction de routes et chemins. Le survol normal des routes garde votre couleur de contour.\n" +
                    "\n" +
                    "**2. Couleurs vanilla**\n" +
                    "Utilise le bleu normal du jeu.\n" +
                    "\n" +
                    "**3. Garder ma couleur**\n" +
                    "Utilise votre couleur de contour partout.\n" +
                    "\n" +
                    "Le remplissage de l’aperçu des routes suit la couleur d’aperçu des Repères.\n" +
                    "\n" +
                    "Votre couleur sauvegardée est conservée."
                },
                { m_Settings.GetToolColorModeLocaleID("Recommended"), "1. Recommandé" },
                { m_Settings.GetToolColorModeLocaleID("Vanilla"), "2. Couleurs vanilla" },
                { m_Settings.GetToolColorModeLocaleID("Custom"), "3. Garder ma couleur" },

                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.UseOverlapWarningColor)), "▪ Couleur d’alerte de chevauchement" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.UseOverlapWarningColor)),
                    "<Activation recommandée>\n" +
                    "Garde le contour rouge saumon vanilla quand un objet ou réseau ne peut pas être placé à cause d’un chevauchement.\n" +
                    "Les limites de zone, comme les rayons des fermes spécialisées, ne changent pas.\n" +
                    "\n" +
                    "Fonctionne avec tous les modes Bulldozer + routes sans écraser votre couleur sauvegardée."
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.UseCustomColorsForNetLanes)), "▪ Couleurs perso des clôtures/marquages (NetLanes)" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.UseCustomColorsForNetLanes)),
                    "<Activation recommandée>\n" +
                    "\n" +
                    "Utilise votre couleur de contour et son opacité pour poser clôtures, haies, marquages, etc.\n" +
                    "\n" +
                    "- Les routes normales suivent Bulldozer + routes.\n" +
                    "- Désactivez pour utiliser le bleu vanilla.\n" +
                    "- La couleur d’alerte de chevauchement est prioritaire si activée."
                },

                // Panel style
                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.PanelStyle)), "▪ Style du panneau" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.PanelStyle)),
                    "**Sombre (Vanilla)**\n" +
                    "- S’adapte à Legacy UI ou Modern UI.\n" +
                    "- Suit l’opacité de l’interface du jeu.\n" +
                    "\n" +
                    "**Verre (Personnalisé)**\n" +
                    "- Fond plus clair, légèrement transparent.\n" +
                    "- Opacité réglable avec le curseur ci-dessous.\n" +
                    "\n" +
                    "Affecte uniquement le panneau Hover Colors."
                },
                { m_Settings.GetPanelStyleLocaleID("Dark"), "Sombre (Vanilla)" },
                { m_Settings.GetPanelStyleLocaleID("Glass"), "Verre (Personnalisé)" },

                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.LauncherLocation)), "▪ Emplacement du bouton du panneau" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.LauncherLocation)),
                    "Choisissez le coin supérieur gauche ou droit (avec Universal Mod Menu), ou uniquement ce menu.\n\n**Universal Mod Menu** = icône Paradox en bas à droite. Le changement est immédiat."
                },
                { m_Settings.GetLauncherLocationLocaleID("TopLeft"), "En haut à gauche + Universal" },
                { m_Settings.GetLauncherLocationLocaleID("TopRight"), "En haut à droite + Universal (par défaut)" },
                { m_Settings.GetLauncherLocationLocaleID("UniversalMenu"), "Universal Mod Menu uniquement" },

                // Panel opacity
                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.PanelOpacityPercent)), "▪ Opacité du panneau" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.PanelOpacityPercent)),
                    "Opacité du fond du panneau **Verre (Personnalisé)**.\n" +
                    "\n" +
                    "**30 %** = le plus transparent.\n" +
                    "**100 %** = presque opaque, avec un peu de ville visible.\n" +
                    "\n" +
                    "Seul le fond change ; texte, icônes et couleurs restent lisibles.\n" +
                    "\n" +
                    "**Sombre (Vanilla)** suit l’opacité de l’interface du jeu, donc ce curseur est masqué."
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.PanelTooltipsEnabled)), "▪ Afficher les infobulles (recommandé)" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.PanelTooltipsEnabled)),
                    "<Laisser activé>\n" +
                    "\n" +
                    "Affiche une aide au survol des boutons.\n" +
                    "\n" +
                    "Pour les réactiver, cliquez sur (i) dans la barre de titre.\n" +
                    "\n" +
                    "Désactivation uniquement ici, dans Options."
                },

                // Reset buttons
                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.ResetModDefaults)), "Réinitialiser les valeurs du mod" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.ResetModDefaults)),
                    "Rétablit les réglages par défaut de Hover Colors, dont les couleurs communes des districts. Mise à l’échelle avec le zoom activée pour les surfaces et extracteurs, désactivée pour les districts et districts de parc.\n" +
                    "Réinitialise aussi les réglages de visibilité des districts et districts de parc de HC.\n" +
                    "\n" +
                    "**Les préréglages enregistrés (groupes A et B) sont effacés.**\n" +
                    "Les couleurs individuelles, noms de districts et raccourcis sont conservés."
                },
                { m_Settings.GetOptionWarningLocaleID(nameof(HoverColorsSettings.ResetModDefaults)),
                    "Réinitialiser tous les réglages Hover Colors ?\n" +
                    "\n" +
                    "Les presets sauvegardés (Set A et Set B) seront effacés."
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.ResetColorsToVanilla)), "Réinitialiser les couleurs vanilla" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.ResetColorsToVanilla)),
                    "Rétablit la surbrillance, les guides, les couleurs communes des districts, les épaisseurs et les limites de carte du jeu.\n" +
                    "Bords et points des surfaces et zones d’extraction : 100 % ; mise à l’échelle avec le zoom désactivée.\n" +
                    "\n" +
                    "Les couleurs individuelles, noms, comportements des outils, préréglages, options du panneau et raccourcis sont conservés.\n" +
                    "La visibilité des noms et zones est conservée.\n" +
                    "Utilisez la réinitialisation globale dans le panneau des districts pour restaurer les couleurs individuelles."
                },
                { m_Settings.GetOptionWarningLocaleID(nameof(HoverColorsSettings.ResetColorsToVanilla)),
                    "Remettre les couleurs contrôlées par le mod à l’apparence du jeu ?\n" +
                    "\n" +
                    "Presets, outils et options du panneau sont conservés."
                },

                // Keybinds
                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.TogglePanelBinding)), "Ouvrir/fermer le panneau principal" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.TogglePanelBinding)),
                    "Raccourci pour <ouvrir / fermer> le panneau Couleurs en ville."
                },
                { m_Settings.GetBindingKeyLocaleID(Mod.kTogglePanelActionName), "Afficher/masquer le panneau Hover Colors" },

                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.ToggleHoverHighlightsBinding)), "Afficher/masquer la surbrillance au survol" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.ToggleHoverHighlightsBinding)),
                    "Raccourci optionnel du bouton Œil dans la barre de titre : surbrillance et remplissage On/Off instantané.\n" +
                    "Non attribué par défaut ; choisissez votre touche."
                },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleHighlightsActionName), "Œil : afficher/masquer la surbrillance" },



                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.ToggleInvisibleNetworksBinding)), "Afficher ou masquer les réseaux invisibles" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.ToggleInvisibleNetworksBinding)), "Facultatif : afficher/masquer les pointillés des réseaux invisibles. Non attribué par défaut." },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleInvisibleNetworksActionName), "Afficher ou masquer les réseaux invisibles" },

                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.TogglePresetBinding)), "Basculer presets 1+2" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.TogglePresetBinding)),
                    "Raccourci pour passer entre\n" +
                    "<preset 1 et preset 2>."
                },
                { m_Settings.GetBindingKeyLocaleID(Mod.kTogglePresetActionName), "Passer entre presets 1 et 2" },

                // About name + version
                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.NameText)), "Mod" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.NameText)), string.Empty },

                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.VersionText)), "Version" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.VersionText)), string.Empty },

                // About Paradox Mods link button
                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.OpenParadox)), "Paradox Mods de Mochi" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.OpenParadox)), "**Ouvrir la page Paradox Mods de l’auteur.**" },

                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.MochiDedicationText)),
                    "En tendre mémoire de Mochi."
                },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.MochiDedicationText)),
                    "Ce mod est dédié à Mochi.\n" +
                    "Adoptée à 7 ans, cette petite chienne adorée\n" +
                    "a offert 13 ans d’amour et de joie.\n" +
                    "Ce mod n’existerait pas sans Mochi."
                },
            };
        }

        public void Unload()
        {
        }
    }
}
