// <copyright file="LocaleKO.cs" company="River-Mochi">
// Copyright (C) 2026 River-Mochi.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// Copyright and license notices MUST be preserved.
// ================= </copyright> ======================

// File: Localization/LocaleKO.cs
// Purpose: Korean (ko-KR) strings for the Options Menu.
// Strings for the in-city cohtml panel live separately in L10n/lang/ko-KR.json.

namespace HoverColors
{
    using System.Collections.Generic;
    using Colossal;

    public class LocaleKO : IDictionarySource
    {
        private readonly HoverColorsSettings m_Settings;

        public LocaleKO(HoverColorsSettings settings)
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
                { m_Settings.GetOptionTabLocaleID(HoverColorsSettings.Actions), "동작" },
                { m_Settings.GetOptionTabLocaleID(HoverColorsSettings.KeyBindings), "키 설정" },
                { m_Settings.GetOptionTabLocaleID(HoverColorsSettings.About), "정보" },

                // Groups
                { m_Settings.GetOptionGroupLocaleID(HoverColorsSettings.kToolColors), "도구 색상 동작" },
                { m_Settings.GetOptionGroupLocaleID(HoverColorsSettings.kPanel), "패널" },
                { m_Settings.GetOptionGroupLocaleID(HoverColorsSettings.kReset), "초기화" },
                { m_Settings.GetOptionGroupLocaleID(HoverColorsSettings.kKeyBindings), "키 설정" },
                // AboutInfo + AboutLinks intentionally have empty group headers.
                { m_Settings.GetOptionGroupLocaleID(HoverColorsSettings.kAboutInfo), string.Empty },
                { m_Settings.GetOptionGroupLocaleID(HoverColorsSettings.kAboutLinks), string.Empty },
                { m_Settings.GetOptionGroupLocaleID(HoverColorsSettings.kAboutDedication), "헌정" },

                // Tool color behavior
                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.ToolColorMode)), "▪ 불도저 + 도로" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.ToolColorMode)),
                    "철거 또는 도로·보행로 건설 시 외곽선 색을 설정합니다.\n" +
                    "\n" +
                    "**1. 추천**\n" +
                    "철거는 노란색, 도로·보행로 건설은 부드러운 파란색. 일반 도로에 마우스를 올리면 사용자 지정 외곽선 색을 유지합니다.\n" +
                    "\n" +
                    "**2. 바닐라 도구 색**\n" +
                    "게임 기본 파란색을 사용합니다.\n" +
                    "\n" +
                    "**3. 내 색 유지**\n" +
                    "항상 사용자 지정 외곽선 색을 사용합니다.\n" +
                    "\n" +
                    "도로 미리보기 채움은 안내선의 미리보기 색을 따릅니다.\n" +
                    "\n" +
                    "저장한 색은 유지됩니다."
                },
                { m_Settings.GetToolColorModeLocaleID("Recommended"), "1. 추천" },
                { m_Settings.GetToolColorModeLocaleID("Vanilla"), "2. 바닐라 도구 색" },
                { m_Settings.GetToolColorModeLocaleID("Custom"), "3. 내 색 유지" },

                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.UseOverlapWarningColor)), "▪ 겹침 경고 색" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.UseOverlapWarningColor)),
                    "<켜기 추천>\n" +
                    "겹침 때문에 오브젝트/네트워크를 배치할 수 없을 때 게임 기본 연분홍빛 빨간색 외곽선을 표시합니다.\n" +
                    "특수 산업 농장 반경 같은 영역 제한은 그대로 둡니다.\n" +
                    "\n" +
                    "모든 불도저 + 도로 모드에서 작동하며 저장한 색을 덮어쓰지 않습니다."
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.UseCustomColorsForNetLanes)), "▪ 울타리·표시 사용자 지정 색 (NetLanes)" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.UseCustomColorsForNetLanes)),
                    "<켜기 권장>\n" +
                    "\n" +
                    "울타리, 생울타리, 노면 표시 등을 배치할 때 지정한 외곽선 색과 불투명도를 사용합니다.\n" +
                    "\n" +
                    "- 일반 도로는 불도저 + 도로 설정을 따릅니다.\n" +
                    "- 끄면 바닐라 파란색을 사용합니다.\n" +
                    "- 겹침 경고 색이 켜져 있으면 우선 적용됩니다."
                },

                // Panel style
                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.PanelStyle)), "▪ 패널 스타일" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.PanelStyle)),
                    "**어두움 (바닐라)**\n" +
                    "- Legacy UI 또는 Modern UI에 맞춥니다.\n" +
                    "- 게임 UI 불투명도 설정을 따릅니다.\n" +
                    "\n" +
                    "**유리 (사용자 지정)**\n" +
                    "- 밝고 약간 투명한 배경.\n" +
                    "- 아래 슬라이더로 불투명도 조절.\n" +
                    "\n" +
                    "Hover Colors 패널에만 적용됩니다."
                },
                { m_Settings.GetPanelStyleLocaleID("Dark"), "어두움 (바닐라)" },
                { m_Settings.GetPanelStyleLocaleID("Glass"), "유리 (사용자 지정)" },

                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.LauncherLocation)), "▪ 패널 버튼 위치" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.LauncherLocation)),
                    "왼쪽 위 또는 오른쪽 위(Universal Mod Menu에도 표시), 또는 메뉴에만 표시합니다.\n\n**Universal Mod Menu** = 오른쪽 아래 Paradox 아이콘. 즉시 적용됩니다."
                },
                { m_Settings.GetLauncherLocationLocaleID("TopLeft"), "왼쪽 위 + Universal" },
                { m_Settings.GetLauncherLocationLocaleID("TopRight"), "오른쪽 위 + Universal (기본값)" },
                { m_Settings.GetLauncherLocationLocaleID("UniversalMenu"), "Universal Mod Menu만" },

                // Panel opacity
                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.PanelOpacityPercent)), "▪ 패널 불투명도" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.PanelOpacityPercent)),
                    "**유리 (사용자 지정)** 패널의 배경 불투명도입니다.\n" +
                    "\n" +
                    "**30%** = 가장 투명.\n" +
                    "**100%** = 거의 불투명하지만 도시가 조금 비칩니다.\n" +
                    "\n" +
                    "배경만 바뀌며 텍스트, 아이콘, 색상은 항상 잘 보입니다.\n" +
                    "\n" +
                    "**어두움 (바닐라)** 은 게임의 인터페이스 불투명도를 따르므로 이 슬라이더가 숨겨집니다."
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.PanelTooltipsEnabled)), "▪ 툴팁 표시 (추천)" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.PanelTooltipsEnabled)),
                    "<켜 두세요>\n" +
                    "\n" +
                    "패널 버튼에 마우스를 올리면 도움말 표시.\n" +
                    "\n" +
                    "꺼졌다면 제목 표시줄의 (i)로 다시 켜기.\n" +
                    "\n" +
                    "끄기는 여기 옵션에서만 가능합니다."
                },

                // Reset buttons
                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.ResetModDefaults)), "모드 기본값으로 초기화" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.ResetModDefaults)),
                    "Hover Colors를 기본 설정으로 되돌리고 구역 공통 색상을 초기화합니다. 줌 연동은 표면 및 채취 구역에서 켜지고, 구역 및 공원 구역에서 꺼집니다.\n" +
                    "HC의 구역 및 공원 구역 표시 설정도 초기화합니다.\n" +
                    "\n" +
                    "**저장한 프리셋(세트 A/B)은 삭제됩니다.**\n" +
                    "구역별 색상, 이름, 단축키는 유지됩니다."
                },
                { m_Settings.GetOptionWarningLocaleID(nameof(HoverColorsSettings.ResetModDefaults)),
                    "모든 Hover Colors 설정을 초기화할까요?\n" +
                    "\n" +
                    "저장한 프리셋(Set A, Set B)이 삭제됩니다."
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.ResetColorsToVanilla)), "색상을 바닐라로 초기화" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.ResetColorsToVanilla)),
                    "강조, 안내선, 구역 공통 색상, 두께, 지도 경계를 게임 기본값으로 복원합니다.\n" +
                    "표면 및 채굴 구역의 경계와 점: 100%, 줌 연동 꺼짐.\n" +
                    "\n" +
                    "구역별 색상, 이름, 도구 동작, 프리셋, 패널 옵션, 단축키는 유지됩니다.\n" +
                    "구역 이름 및 영역 표시 설정은 유지됩니다.\n" +
                    "개별 색상은 구역 패널의 전체 초기화로 복원하세요."
                },
                { m_Settings.GetOptionWarningLocaleID(nameof(HoverColorsSettings.ResetColorsToVanilla)),
                    "이 모드가 바꾸는 색상을 게임 기본 모습으로 되돌릴까요?\n" +
                    "\n" +
                    "프리셋, 도구 동작, 패널 설정은 유지됩니다."
                },

                // Keybinds
                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.TogglePanelBinding)), "메인 패널 열기/닫기" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.TogglePanelBinding)),
                    "도시 내 색상 패널을 <열기 / 닫기> 단축키."
                },
                { m_Settings.GetBindingKeyLocaleID(Mod.kTogglePanelActionName), "Hover Colors 패널 전환" },

                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.ToggleHoverHighlightsBinding)), "마우스 오버 강조 표시/숨기기" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.ToggleHoverHighlightsBinding)),
                    "제목 표시줄 눈 아이콘의 선택 단축키: 강조와 채움을 즉시 켜기/끄기.\n" +
                    "기본 미지정, 원하는 키를 설정하세요."
                },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleHighlightsActionName), "눈 아이콘: 강조 표시 전환" },



                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.ToggleInvisibleNetworksBinding)), "보이지 않는 네트워크 표시 전환" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.ToggleInvisibleNetworksBinding)), "선택 사항: 보이지 않는 네트워크 점선 표시 전환. 기본적으로 단축키가 지정되지 않음." },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleInvisibleNetworksActionName), "보이지 않는 네트워크 표시 전환" },

                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.TogglePresetBinding)), "프리셋 1+2 전환" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.TogglePresetBinding)),
                    "단축키로\n" +
                    "<프리셋 1과 2>를 전환합니다."
                },
                { m_Settings.GetBindingKeyLocaleID(Mod.kTogglePresetActionName), "프리셋 1과 2 전환" },

                // About name + version
                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.NameText)), "모드" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.NameText)), string.Empty },

                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.VersionText)), "버전" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.VersionText)), string.Empty },

                // About Paradox Mods link button
                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.OpenParadox)), "Mochi의 Paradox Mods" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.OpenParadox)), "**제작자의 Paradox Mods 페이지를 엽니다.**" },

                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.MochiDedicationText)),
                    "사랑하는 Mochi를 기억하며."
                },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.MochiDedicationText)),
                    "이 모드는 Mochi에게 바칩니다.\n" +
                    "7살에 입양한 사랑스러운 강아지였고,\n" +
                    "13년 동안 사랑과 기쁨을 주었습니다.\n" +
                    "Mochi가 없었다면 이 모드도 없었을 것입니다."
                },
            };
        }

        public void Unload()
        {
        }
    }
}
