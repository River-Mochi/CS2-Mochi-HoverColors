// <copyright file="LocalePT_PT.cs" company="River-Mochi">
// Copyright (C) 2026 River-Mochi.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// Copyright and license notices MUST be preserved.
// ================= </copyright> ======================

// File: Localization/LocalePT_PT.cs
// Purpose: European Portuguese (pt-PT) strings for the Options Menu.
// Strings for the in-city cohtml panel live separately in L10n/lang/pt-PT.json.

namespace HoverColors
{
    using System.Collections.Generic;
    using Colossal;

    public class LocalePT_PT : IDictionarySource
    {
        private readonly HoverColorsSettings m_Settings;

        public LocalePT_PT(HoverColorsSettings settings)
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
                { m_Settings.GetOptionTabLocaleID(HoverColorsSettings.Actions), "Ações" },
                { m_Settings.GetOptionTabLocaleID(HoverColorsSettings.KeyBindings), "Atalhos" },
                { m_Settings.GetOptionTabLocaleID(HoverColorsSettings.About), "Sobre" },

                // Groups
                { m_Settings.GetOptionGroupLocaleID(HoverColorsSettings.kToolColors), "Comportamento das cores" },
                { m_Settings.GetOptionGroupLocaleID(HoverColorsSettings.kPanel), "Painel" },
                { m_Settings.GetOptionGroupLocaleID(HoverColorsSettings.kReset), "Repor" },
                { m_Settings.GetOptionGroupLocaleID(HoverColorsSettings.kKeyBindings), "Atalhos" },
                // AboutInfo + AboutLinks intentionally have empty group headers.
                { m_Settings.GetOptionGroupLocaleID(HoverColorsSettings.kAboutInfo), string.Empty },
                { m_Settings.GetOptionGroupLocaleID(HoverColorsSettings.kAboutLinks), string.Empty },
                { m_Settings.GetOptionGroupLocaleID(HoverColorsSettings.kAboutDedication), "Dedicação" },

                // Tool color behavior
                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.ToolColorMode)), "▪ Bulldozer + estradas" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.ToolColorMode)),
                    "Cores do contorno ao demolir ou construir estradas e caminhos.\n" +
                    "\n" +
                    "**1. Recomendado**\n" +
                    "Amarelo na demolição; azul mais suave na construção de estradas e caminhos. Ao passar normalmente o rato sobre uma estrada, mantém a tua cor de contorno.\n" +
                    "\n" +
                    "**2. Cores vanilla**\n" +
                    "Usa o azul normal do jogo.\n" +
                    "\n" +
                    "**3. Manter a minha cor**\n" +
                    "Usa a tua cor de contorno em tudo.\n" +
                    "\n" +
                    "O preenchimento da pré-visualização da estrada segue a cor de pré-visualização das Guias.\n" +
                    "\n" +
                    "A tua cor guardada é mantida."
                },
                { m_Settings.GetToolColorModeLocaleID("Recommended"), "1. Recomendado" },
                { m_Settings.GetToolColorModeLocaleID("Vanilla"), "2. Cores vanilla" },
                { m_Settings.GetToolColorModeLocaleID("Custom"), "3. Manter a minha cor" },

                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.UseOverlapWarningColor)), "▪ Cor de aviso de sobreposição" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.UseOverlapWarningColor)),
                    "<Recomenda-se ativar>\n" +
                    "Mantém o contorno vermelho salmão vanilla quando um objeto ou rede não pode ser colocado por sobreposição.\n" +
                    "Limites de área, como raios de quinta da Indústria Especializada, não mudam.\n" +
                    "\n" +
                    "Funciona com todos os modos Bulldozer + estradas sem substituir a cor guardada."
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.UseCustomColorsForNetLanes)), "▪ Cores próprias para vedações/marcações (NetLanes)" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.UseCustomColorsForNetLanes)),
                    "<Recomenda-se ativar>\n" +
                    "\n" +
                    "Usa a tua cor e opacidade do contorno ao colocar vedações, sebes, marcações e semelhantes.\n" +
                    "\n" +
                    "- Estradas normais seguem Bulldozer + estradas.\n" +
                    "- Desativa para utilizar o azul vanilla.\n" +
                    "- A cor de aviso de sobreposição tem prioridade se ativa."
                },

                // Panel style
                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.PanelStyle)), "▪ Estilo do painel" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.PanelStyle)),
                    "**Escuro (Vanilla)**\n" +
                    "- Adapta-se a Legacy UI ou Modern UI.\n" +
                    "- Segue a opacidade da interface do jogo.\n" +
                    "\n" +
                    "**Vidro (Personalizado)**\n" +
                    "- Fundo mais claro, ligeiramente transparente.\n" +
                    "- Opacidade ajustável no deslizador abaixo.\n" +
                    "\n" +
                    "Afeta apenas o painel Hover Colors."
                },
                { m_Settings.GetPanelStyleLocaleID("Dark"), "Escuro (Vanilla)" },
                { m_Settings.GetPanelStyleLocaleID("Glass"), "Vidro (Personalizado)" },

                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.LauncherLocation)), "▪ Localização do botão do painel" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.LauncherLocation)),
                    "Escolhe o canto superior esquerdo ou direito (também no menu universal), ou apenas esse menu.\n\n**Universal Mod Menu** = ícone da Paradox no canto inferior direito. A alteração é imediata."
                },
                { m_Settings.GetLauncherLocationLocaleID("TopLeft"), "Superior esquerdo + Universal" },
                { m_Settings.GetLauncherLocationLocaleID("TopRight"), "Superior direito + Universal (predefinido)" },
                { m_Settings.GetLauncherLocationLocaleID("UniversalMenu"), "Apenas Universal Mod Menu" },

                // Panel opacity
                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.PanelOpacityPercent)), "▪ Opacidade do painel" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.PanelOpacityPercent)),
                    "Opacidade do fundo do painel **Vidro (Personalizado)**.\n" +
                    "\n" +
                    "**30%** = mais transparente.\n" +
                    "**100%** = quase sólido, ainda deixando ver um pouco da cidade.\n" +
                    "\n" +
                    "Só o fundo muda; texto, ícones e amostras continuam legíveis.\n" +
                    "\n" +
                    "**Escuro (Vanilla)** segue a Opacidade da Interface do jogo, por isso este cursor fica oculto."
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.PanelTooltipsEnabled)), "▪ Mostrar dicas (recomendado)" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.PanelTooltipsEnabled)),
                    "<Mantém ativado>\n" +
                    "\n" +
                    "Mostra ajuda ao passar o rato sobre os botões.\n" +
                    "\n" +
                    "Se desativado, clica no (i) da barra de título para reativar.\n" +
                    "\n" +
                    "Só pode ser desativado aqui, em Opções."
                },

                // Reset buttons
                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.ResetModDefaults)), "Repor padrões do mod" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.ResetModDefaults)),
                    "Repõe as definições predefinidas do Hover Colors, incluindo cores comuns dos distritos. Ajuste com zoom ativado para superfícies e áreas de extração, desativado para distritos e distritos-parque.\n" +
                    "Repõe também a visibilidade de distritos e distritos-parque do HC.\n" +
                    "\n" +
                    "**As predefinições guardadas (grupos A e B) são apagadas.**\n" +
                    "As cores individuais, nomes dos distritos e atalhos são mantidos."
                },
                { m_Settings.GetOptionWarningLocaleID(nameof(HoverColorsSettings.ResetModDefaults)),
                    "Repor todas as definições do Hover Colors?\n" +
                    "\n" +
                    "Os presets guardados (Set A e Set B) serão apagados."
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.ResetColorsToVanilla)), "Repor cores vanilla" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.ResetColorsToVanilla)),
                    "Repõe os realces, guias, cores comuns dos distritos, espessuras e limites do mapa do jogo.\n" +
                    "Contornos e pontos de superfícies e extração: 100%; ajuste com zoom desativado.\n" +
                    "\n" +
                    "As cores individuais, nomes, comportamento das ferramentas, predefinições, opções do painel e atalhos são mantidos.\n" +
                    "A visibilidade dos nomes e áreas é mantida.\n" +
                    "Use a reposição geral no painel de distritos para restaurar as cores individuais."
                },
                { m_Settings.GetOptionWarningLocaleID(nameof(HoverColorsSettings.ResetColorsToVanilla)),
                    "Repor as cores controladas pelo mod para o aspeto do jogo?\n" +
                    "\n" +
                    "Presets, ferramentas e opções do painel são mantidos."
                },

                // Keybinds
                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.TogglePanelBinding)), "Abrir/fechar painel principal" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.TogglePanelBinding)),
                    "Atalho para <abrir / fechar> o painel de cores na cidade."
                },
                { m_Settings.GetBindingKeyLocaleID(Mod.kTogglePanelActionName), "Alternar painel Hover Colors" },

                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.ToggleHoverHighlightsBinding)), "Mostrar/ocultar destaque do rato" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.ToggleHoverHighlightsBinding)),
                    "Atalho opcional do botão Olho na barra de título: liga/desliga destaque e preenchimento de imediato.\n" +
                    "Sem tecla atribuída por defeito; escolhe a tua."
                },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleHighlightsActionName), "Olho: alternar destaque" },



                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.ToggleInvisibleNetworksBinding)), "Mostrar ou ocultar redes invisíveis" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.ToggleInvisibleNetworksBinding)), "Opcional: mostrar/ocultar os traços das redes invisíveis. Sem tecla atribuída por predefinição." },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleInvisibleNetworksActionName), "Mostrar ou ocultar redes invisíveis" },

                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.TogglePresetBinding)), "Alternar presets 1+2" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.TogglePresetBinding)),
                    "Atalho para alternar entre\n" +
                    "<preset 1 e preset 2>."
                },
                { m_Settings.GetBindingKeyLocaleID(Mod.kTogglePresetActionName), "Alternar entre presets 1 e 2" },

                // About name + version
                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.NameText)), "Mod" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.NameText)), string.Empty },

                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.VersionText)), "Versão" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.VersionText)), string.Empty },

                // About Paradox Mods link button
                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.OpenParadox)), "Paradox Mods da Mochi" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.OpenParadox)), "**Abrir a página do autor no Paradox Mods.**" },

                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.MochiDedicationText)),
                    "Em memória de Mochi, com amor."
                },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.MochiDedicationText)),
                    "Este mod é dedicado à Mochi.\n" +
                    "Ela foi uma cadelinha adorada, adotada aos 7 anos,\n" +
                    "e deu 13 anos de amor e alegria.\n" +
                    "Este mod não seria possível sem Mochi."
                },
            };
        }

        public void Unload()
        {
        }
    }
}
