// <copyright file="LocaleES.cs" company="River-Mochi">
// Copyright (C) 2026 River-Mochi.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// Copyright and license notices MUST be preserved.
// ================= </copyright> ======================

// File: Localization/LocaleES.cs
// Purpose: Spanish (es-ES) strings for the Options Menu.
// Strings for the in-city cohtml panel live separately in L10n/lang/es-ES.json.

namespace HoverColors
{
    using System.Collections.Generic;
    using Colossal;

    public class LocaleES : IDictionarySource
    {
        private readonly HoverColorsSettings m_Settings;

        public LocaleES(HoverColorsSettings settings)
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
                { m_Settings.GetOptionTabLocaleID(HoverColorsSettings.Actions), "Acciones" },
                { m_Settings.GetOptionTabLocaleID(HoverColorsSettings.KeyBindings), "Atajos" },
                { m_Settings.GetOptionTabLocaleID(HoverColorsSettings.About), "Acerca de" },

                // Groups
                { m_Settings.GetOptionGroupLocaleID(HoverColorsSettings.kToolColors), "Color de herramientas" },
                { m_Settings.GetOptionGroupLocaleID(HoverColorsSettings.kPanel), "Panel" },
                { m_Settings.GetOptionGroupLocaleID(HoverColorsSettings.kReset), "Restablecer" },
                { m_Settings.GetOptionGroupLocaleID(HoverColorsSettings.kKeyBindings), "Atajos" },
                // AboutInfo + AboutLinks intentionally have empty group headers.
                { m_Settings.GetOptionGroupLocaleID(HoverColorsSettings.kAboutInfo), string.Empty },
                { m_Settings.GetOptionGroupLocaleID(HoverColorsSettings.kAboutLinks), string.Empty },
                { m_Settings.GetOptionGroupLocaleID(HoverColorsSettings.kAboutDedication), "Dedicatoria" },

                // Tool color behavior
                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.ToolColorMode)), "▪ Bulldozer + carreteras" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.ToolColorMode)),
                    "Colores del contorno al demoler o construir carreteras y caminos.\n" +
                    "\n" +
                    "**1. Recomendado**\n" +
                    "Amarillo al demoler; azul más suave al construir carreteras y caminos. Al pasar el ratón por una carretera normalmente, se mantiene tu color de contorno.\n" +
                    "\n" +
                    "**2. Colores vanilla**\n" +
                    "Usa el azul normal del juego.\n" +
                    "\n" +
                    "**3. Mantener mi color**\n" +
                    "Usa tu color de contorno en todo.\n" +
                    "\n" +
                    "El relleno de la vista previa de carreteras sigue el color de vista previa de Guías.\n" +
                    "\n" +
                    "Tu color guardado se conserva."
                },
                { m_Settings.GetToolColorModeLocaleID("Recommended"), "1. Recomendado" },
                { m_Settings.GetToolColorModeLocaleID("Vanilla"), "2. Colores vanilla" },
                { m_Settings.GetToolColorModeLocaleID("Custom"), "3. Mantener mi color" },

                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.UseOverlapWarningColor)), "▪ Color de aviso por solapamiento" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.UseOverlapWarningColor)),
                    "<Se recomienda activar>\n" +
                    "Mantiene el contorno rojo salmón vanilla cuando no se puede colocar un objeto o red por solape.\n" +
                    "Los límites de área, como el radio de granjas de Industria especializada, no cambian.\n" +
                    "\n" +
                    "Funciona con todos los modos Bulldozer + carreteras y no sobrescribe tu color guardado."
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.UseCustomColorsForNetLanes)), "▪ Colores propios para vallas/marcas (NetLanes)" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.UseCustomColorsForNetLanes)),
                    "<Se recomienda activar>\n" +
                    "\n" +
                    "Usa tu color de contorno y opacidad al colocar vallas, setos, marcas y similares.\n" +
                    "\n" +
                    "- Las carreteras normales siguen Bulldozer + carreteras.\n" +
                    "- Desactívalo para usar el azul vanilla.\n" +
                    "- El color de aviso por solapamiento tiene prioridad si está activado."
                },

                // Panel style
                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.PanelStyle)), "▪ Estilo del panel" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.PanelStyle)),
                    "**Oscuro (Vanilla)**\n" +
                    "- Se adapta a Legacy UI o Modern UI.\n" +
                    "- Sigue la opacidad de interfaz del juego.\n" +
                    "\n" +
                    "**Cristal (Personalizado)**\n" +
                    "- Fondo más claro y algo transparente.\n" +
                    "- Ajusta la opacidad con el deslizador inferior.\n" +
                    "\n" +
                    "Solo afecta al panel de Hover Colors."
                },
                { m_Settings.GetPanelStyleLocaleID("Dark"), "Oscuro (Vanilla)" },
                { m_Settings.GetPanelStyleLocaleID("Glass"), "Cristal (Personalizado)" },

                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.LauncherLocation)), "▪ Ubicación del botón del panel" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.LauncherLocation)),
                    "Elige la esquina superior izquierda o derecha (también en Universal Mod Menu), o solo ese menú.\n\n**Universal Mod Menu** = icono de Paradox abajo a la derecha. El cambio es inmediato."
                },
                { m_Settings.GetLauncherLocationLocaleID("TopLeft"), "Arriba a la izquierda + Universal" },
                { m_Settings.GetLauncherLocationLocaleID("TopRight"), "Arriba a la derecha + Universal (predeterminado)" },
                { m_Settings.GetLauncherLocationLocaleID("UniversalMenu"), "Solo Universal Mod Menu" },

                // Panel opacity
                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.PanelOpacityPercent)), "▪ Opacidad del panel" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.PanelOpacityPercent)),
                    "Opacidad del fondo del panel **Cristal (Personalizado)**.\n" +
                    "\n" +
                    "**30 %** = lo más transparente.\n" +
                    "**100 %** = casi sólido, aún dejando ver un poco la ciudad.\n" +
                    "\n" +
                    "Solo cambia el fondo; texto, iconos y muestras siguen legibles.\n" +
                    "\n" +
                    "**Oscuro (Vanilla)** usa la Opacidad de interfaz del juego, así que este deslizador se oculta."
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.PanelTooltipsEnabled)), "▪ Mostrar ayudas (recomendado)" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.PanelTooltipsEnabled)),
                    "<Déjalo activado>\n" +
                    "\n" +
                    "Muestra ayuda al pasar el ratón por los botones.\n" +
                    "\n" +
                    "Si lo desactivas, pulsa (i) en la barra de título para reactivarlo.\n" +
                    "\n" +
                    "Solo se puede desactivar aquí, en Opciones."
                },

                // Reset buttons
                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.ResetModDefaults)), "Restablecer valores del mod" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.ResetModDefaults)),
                    "Restaura los ajustes predeterminados de Hover Colors, incluidos los colores comunes de distritos. Escalado con zoom activado para superficies y extractores, desactivado para distritos y distritos parque.\n" +
                    "También restablece la visibilidad de distritos y distritos parque de HC.\n" +
                    "\n" +
                    "**Se borran los ajustes guardados (grupos A y B).**\n" +
                    "Se conservan los colores individuales, nombres de distritos y atajos."
                },
                { m_Settings.GetOptionWarningLocaleID(nameof(HoverColorsSettings.ResetModDefaults)),
                    "¿Restablecer todos los ajustes de Hover Colors?\n" +
                    "\n" +
                    "Se borrarán tus presets guardados (Set A y Set B)."
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.ResetColorsToVanilla)), "Restablecer colores vanilla" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.ResetColorsToVanilla)),
                    "Restaura los resaltados, guías, colores comunes de distritos, grosores y límites del mapa del juego.\n" +
                    "Bordes y puntos de superficies y extracción: 100 %; escalado con zoom desactivado.\n" +
                    "\n" +
                    "Se conservan los colores individuales, nombres, comportamiento de herramientas, ajustes guardados, opciones del panel y atajos.\n" +
                    "Se conserva la visibilidad de nombres y áreas.\n" +
                    "Usa Restablecer todo en el panel de distritos para restaurar los colores individuales."
                },
                { m_Settings.GetOptionWarningLocaleID(nameof(HoverColorsSettings.ResetColorsToVanilla)),
                    "¿Restablecer los colores que controla el mod al aspecto del juego?\n" +
                    "\n" +
                    "Se conservan presets, herramientas y opciones del panel."
                },

                // Keybinds
                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.TogglePanelBinding)), "Abrir/cerrar panel principal" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.TogglePanelBinding)),
                    "Atajo para <abrir / cerrar> el panel de color en la ciudad."
                },
                { m_Settings.GetBindingKeyLocaleID(Mod.kTogglePanelActionName), "Alternar panel Hover Colors" },

                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.ToggleHoverHighlightsBinding)), "Mostrar/ocultar resaltado al pasar el ratón" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.ToggleHoverHighlightsBinding)),
                    "Atajo opcional del botón Ojo de la barra de título: activa/desactiva resaltado y relleno al instante.\n" +
                    "Sin asignar por defecto; elige tu tecla."
                },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleHighlightsActionName), "Ojo: mostrar/ocultar resaltado" },



                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.ToggleInvisibleNetworksBinding)), "Mostrar u ocultar redes invisibles" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.ToggleInvisibleNetworksBinding)), "Opcional: mostrar u ocultar las líneas discontinuas de las redes invisibles. Sin asignar por defecto." },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleInvisibleNetworksActionName), "Mostrar u ocultar redes invisibles" },

                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.TogglePresetBinding)), "Alternar presets 1+2" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.TogglePresetBinding)),
                    "Atajo para cambiar entre\n" +
                    "<preset 1 y preset 2>."
                },
                { m_Settings.GetBindingKeyLocaleID(Mod.kTogglePresetActionName), "Cambiar entre presets 1 y 2" },

                // About name + version
                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.NameText)), "Mod" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.NameText)), string.Empty },

                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.VersionText)), "Versión" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.VersionText)), string.Empty },

                // About Paradox Mods link button
                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.OpenParadox)), "Paradox Mods de Mochi" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.OpenParadox)), "**Abrir la página de Paradox Mods del autor.**" },

                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.MochiDedicationText)),
                    "Con cariño, en memoria de Mochi."
                },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.MochiDedicationText)),
                    "Este mod está dedicado a Mochi.\n" +
                    "Fue una perrita muy querida, adoptada con 7 años,\n" +
                    "y dio 13 años de amor y alegría.\n" +
                    "Este mod no existiría sin Mochi."
                },
            };
        }

        public void Unload()
        {
        }
    }
}
