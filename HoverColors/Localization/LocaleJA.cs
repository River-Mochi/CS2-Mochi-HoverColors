// <copyright file="LocaleJA.cs" company="River-Mochi">
// Copyright (C) 2026 River-Mochi.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// Copyright and license notices MUST be preserved.
// ================= </copyright> ======================

// File: Localization/LocaleJA.cs
// Purpose: Japanese (ja-JP) strings for the Options Menu.
// Strings for the in-city cohtml panel live separately in L10n/lang/ja-JP.json.

namespace HoverColors
{
    using System.Collections.Generic;
    using Colossal;

    public class LocaleJA : IDictionarySource
    {
        private readonly HoverColorsSettings m_Settings;

        public LocaleJA(HoverColorsSettings settings)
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
                { m_Settings.GetOptionTabLocaleID(HoverColorsSettings.KeyBindings), "キー設定" },
                { m_Settings.GetOptionTabLocaleID(HoverColorsSettings.About), "情報" },

                // Groups
                { m_Settings.GetOptionGroupLocaleID(HoverColorsSettings.kToolColors), "ツール色の動作" },
                { m_Settings.GetOptionGroupLocaleID(HoverColorsSettings.kPanel), "パネル" },
                { m_Settings.GetOptionGroupLocaleID(HoverColorsSettings.kReset), "リセット" },
                { m_Settings.GetOptionGroupLocaleID(HoverColorsSettings.kKeyBindings), "キー設定" },
                // AboutInfo + AboutLinks intentionally have empty group headers.
                { m_Settings.GetOptionGroupLocaleID(HoverColorsSettings.kAboutInfo), string.Empty },
                { m_Settings.GetOptionGroupLocaleID(HoverColorsSettings.kAboutLinks), string.Empty },
                { m_Settings.GetOptionGroupLocaleID(HoverColorsSettings.kAboutDedication), "献辞" },

                // Tool color behavior
                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.ToolColorMode)), "▪ ブルドーザー + 道路" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.ToolColorMode)),
                    "解体や道路・歩道の建設時のアウトライン色を設定します。\n" +
                    "\n" +
                    "**1. 推奨**\n" +
                    "解体は黄色、道路・歩道の建設は淡い青。通常の道路ホバーではカスタム色を維持します。\n" +
                    "\n" +
                    "**2. バニラのツール色**\n" +
                    "ゲーム標準の青を使います。\n" +
                    "\n" +
                    "**3. カスタム色を維持**\n" +
                    "常にカスタムのアウトライン色を使います。\n" +
                    "\n" +
                    "道路プレビューの塗りはガイド線のプレビュー色に従います。\n" +
                    "\n" +
                    "保存した色はそのままです。"
                },
                { m_Settings.GetToolColorModeLocaleID("Recommended"), "1. 推奨" },
                { m_Settings.GetToolColorModeLocaleID("Vanilla"), "2. バニラのツール色" },
                { m_Settings.GetToolColorModeLocaleID("Custom"), "3. カスタム色を維持" },

                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.UseOverlapWarningColor)), "▪ 重なり警告色" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.UseOverlapWarningColor)),
                    "<有効推奨>\n" +
                    "重なりで配置できない時、ゲーム標準のサーモンレッドアウトラインを表示します。\n" +
                    "特殊産業の農場半径など、エリア制限は変更しません。\n" +
                    "\n" +
                    "すべてのブルドーザー + 道路モードで動作し、保存色は上書きしません。"
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.UseCustomColorsForNetLanes)), "▪ フェンス・マーキングのカスタム色 (NetLanes)" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.UseCustomColorsForNetLanes)),
                    "<有効推奨>\n" +
                    "\n" +
                    "フェンス、生け垣、マーキングなどの配置時にカスタムのアウトライン色と不透明度を使います。\n" +
                    "\n" +
                    "- 通常の道路は「ブルドーザー + 道路」設定に従います。\n" +
                    "- 無効にするとバニラの青になります。\n" +
                    "- 重なり警告色が有効なら優先されます。"
                },

                // Panel style
                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.PanelStyle)), "▪ パネルスタイル" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.PanelStyle)),
                    "**ダーク (バニラ)**\n" +
                    "- Legacy UI / Modern UI に対応。\n" +
                    "- ゲームのUI不透明度に従います。\n" +
                    "\n" +
                    "**ガラス (カスタム)**\n" +
                    "- 明るめの半透明背景。\n" +
                    "- 下のスライダーで不透明度を調整。\n" +
                    "\n" +
                    "Hover Colorsのパネルのみに適用。"
                },
                { m_Settings.GetPanelStyleLocaleID("Dark"), "ダーク (バニラ)" },
                { m_Settings.GetPanelStyleLocaleID("Glass"), "ガラス (カスタム)" },

                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.LauncherLocation)), "▪ パネルボタンの位置" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.LauncherLocation)),
                    "左上または右上（Universal Mod Menu にも表示）、またはメニューのみに表示します。\n\n**Universal Mod Menu** = 右下の Paradox アイコン。変更はすぐに反映されます。"
                },
                { m_Settings.GetLauncherLocationLocaleID("TopLeft"), "左上 + Universal" },
                { m_Settings.GetLauncherLocationLocaleID("TopRight"), "右上 + Universal（既定）" },
                { m_Settings.GetLauncherLocationLocaleID("UniversalMenu"), "Universal Mod Menu のみ" },

                // Panel opacity
                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.PanelOpacityPercent)), "▪ パネル不透明度" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.PanelOpacityPercent)),
                    "**ガラス (カスタム)** パネルの背景不透明度です。\n" +
                    "\n" +
                    "**30%** = 最も透明。\n" +
                    "**100%** = ほぼ不透明ですが、街が少し透けます。\n" +
                    "\n" +
                    "変わるのは背景だけ。文字、アイコン、色は常に読みやすいままです。\n" +
                    "\n" +
                    "**ダーク (バニラ)** はゲームのUI不透明度に従うため、このスライダーは非表示になります。"
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.PanelTooltipsEnabled)), "▪ ツールチップ表示（推奨）" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.PanelTooltipsEnabled)),
                    "<オン推奨>\n" +
                    "\n" +
                    "ボタンにカーソルを合わせると説明を表示。\n" +
                    "\n" +
                    "オフにした場合はタイトルバーの (i) で再表示。\n" +
                    "\n" +
                    "オフにできるのはこのオプション画面のみ。"
                },

                // Reset buttons
                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.ResetModDefaults)), "MOD初期設定に戻す" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.ResetModDefaults)),
                    "Hover Colors を既定の設定に戻し、地区の共通色も初期化します。ズーム連動は地表・採取エリアでオン、地区・公園地区でオフになります。\n" +
                    "HCの地区・公園地区の表示設定も初期化します。\n" +
                    "\n" +
                    "**保存済みプリセット（セット A・B）は消去されます。**\n" +
                    "地区ごとの色、名前、キー設定は保持されます。"
                },
                { m_Settings.GetOptionWarningLocaleID(nameof(HoverColorsSettings.ResetModDefaults)),
                    "Hover Colorsの全設定を初回状態に戻しますか？\n" +
                    "\n" +
                    "保存したプリセット（Set A / Set B）は消去されます。"
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.ResetColorsToVanilla)), "色をバニラに戻す" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.ResetColorsToVanilla)),
                    "ハイライト、ガイド、地区の共通色、線幅、マップ境界をゲーム標準に戻します。\n" +
                    "サーフェス・採掘エリアの境界と制御点：100%、ズーム連動オフ。\n" +
                    "\n" +
                    "地区ごとの色、名前、ツール動作、プリセット、パネル設定、キー設定は保持されます。\n" +
                    "地区名とエリアの表示設定は保持されます。\n" +
                    "個別色を戻すには地区パネルの一括リセットを使用してください。"
                },
                { m_Settings.GetOptionWarningLocaleID(nameof(HoverColorsSettings.ResetColorsToVanilla)),
                    "このMODが変更する色をゲーム標準に戻しますか？\n" +
                    "\n" +
                    "プリセット、ツール動作、パネル設定は保持されます。"
                },

                // Keybinds
                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.TogglePanelBinding)), "メインパネルを開く/閉じる" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.TogglePanelBinding)),
                    "街中のカラーパネルを<開く / 閉じる>ショートカット。"
                },
                { m_Settings.GetBindingKeyLocaleID(Mod.kTogglePanelActionName), "Hover Colorsパネルを切替" },

                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.ToggleHoverHighlightsBinding)), "ホバーハイライトの表示切替" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.ToggleHoverHighlightsBinding)),
                    "タイトルバーの目アイコン用の任意ショートカット：ハイライトと塗りを即座に切替。\n" +
                    "初期設定なし。好きなキーを割り当ててください。"
                },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleHighlightsActionName), "目アイコン：ハイライト切替" },



                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.ToggleInvisibleNetworksBinding)), "不可視ネットワークの表示切替" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.ToggleInvisibleNetworksBinding)), "任意：不可視ネットワークの破線を表示切替。初期設定は未割り当て。" },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleInvisibleNetworksActionName), "不可視ネットワークの表示切替" },

                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.TogglePresetBinding)), "プリセット1+2を切替" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.TogglePresetBinding)),
                    "ショートカットで\n" +
                    "<プリセット1と2>を切り替えます。"
                },
                { m_Settings.GetBindingKeyLocaleID(Mod.kTogglePresetActionName), "プリセット1と2を切替" },

                // About name + version
                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.NameText)), "MOD" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.NameText)), string.Empty },

                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.VersionText)), "バージョン" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.VersionText)), string.Empty },

                // About Paradox Mods link button
                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.OpenParadox)), "Mochi の Paradox Mods" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.OpenParadox)), "**作者のParadox Modsページを開きます。**" },

                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.MochiDedicationText)),
                    "愛するMochiを偲んで。"
                },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.MochiDedicationText)),
                    "このModはMochiに捧げます。\n" +
                    "7歳で迎えた大切なわんこで、\n" +
                    "13年間たくさんの愛と喜びをくれました。\n" +
                    "Mochiがいなければ、このModもありませんでした。"
                },
            };
        }

        public void Unload()
        {
        }
    }
}
