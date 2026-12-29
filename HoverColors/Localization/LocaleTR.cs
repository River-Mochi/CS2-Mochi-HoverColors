// <copyright file="LocaleTR.cs" company="River-Mochi">
// Copyright (C) 2026 River-Mochi.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// Copyright and license notices MUST be preserved.
// ================= </copyright> ======================

// File: Localization/LocaleTR.cs
// Purpose: Turkish (tr-TR) strings for the Options Menu.
// Strings for the in-city cohtml panel live separately in L10n/lang/tr-TR.json.

namespace HoverColors
{
    using System.Collections.Generic;
    using Colossal;

    public class LocaleTR : IDictionarySource
    {
        private readonly HoverColorsSettings m_Settings;

        public LocaleTR(HoverColorsSettings settings)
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
                { m_Settings.GetOptionTabLocaleID(HoverColorsSettings.Actions), "Eylemler" },
                { m_Settings.GetOptionTabLocaleID(HoverColorsSettings.KeyBindings), "Kısayollar" },
                { m_Settings.GetOptionTabLocaleID(HoverColorsSettings.About), "Hakkında" },

                // Groups
                { m_Settings.GetOptionGroupLocaleID(HoverColorsSettings.kToolColors), "Araç rengi davranışı" },
                { m_Settings.GetOptionGroupLocaleID(HoverColorsSettings.kPanel), "Panel" },
                { m_Settings.GetOptionGroupLocaleID(HoverColorsSettings.kReset), "Sıfırla" },
                { m_Settings.GetOptionGroupLocaleID(HoverColorsSettings.kKeyBindings), "Kısayollar" },
                // AboutInfo + AboutLinks intentionally have empty group headers.
                { m_Settings.GetOptionGroupLocaleID(HoverColorsSettings.kAboutInfo), string.Empty },
                { m_Settings.GetOptionGroupLocaleID(HoverColorsSettings.kAboutLinks), string.Empty },
                { m_Settings.GetOptionGroupLocaleID(HoverColorsSettings.kAboutDedication), "İthaf" },

                // Tool color behavior
                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.ToolColorMode)), "▪ Bulldozer + yollar" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.ToolColorMode)),
                    "Yıkım veya yol ve patika yapımında dış çizgi renkleri.\n" +
                    "\n" +
                    "**1. Önerilen**\n" +
                    "Yıkımda sarı, yol ve patika yapımında daha yumuşak mavi. Yolların üzerine normal şekilde geldiğinde özel dış çizgi rengin korunur.\n" +
                    "\n" +
                    "**2. Vanilla araç renkleri**\n" +
                    "Oyunun normal mavisini kullanır.\n" +
                    "\n" +
                    "**3. Özel rengimi koru**\n" +
                    "Her yerde seçtiğin dış çizgi rengini kullanır.\n" +
                    "\n" +
                    "Yol önizleme dolgusu Kılavuzlar önizleme rengini izler.\n" +
                    "\n" +
                    "Kayıtlı rengin korunur."
                },
                { m_Settings.GetToolColorModeLocaleID("Recommended"), "1. Önerilen" },
                { m_Settings.GetToolColorModeLocaleID("Vanilla"), "2. Vanilla araç renkleri" },
                { m_Settings.GetToolColorModeLocaleID("Custom"), "3. Özel rengimi koru" },

                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.UseOverlapWarningColor)), "▪ Çakışma uyarı rengi" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.UseOverlapWarningColor)),
                    "<Etkinleştirilmesi önerilir>\n" +
                    "Nesne veya ağ yerleşimi çakışma yüzünden engellenince vanilla somon kırmızı dış çizgiyi gösterir.\n" +
                    "Özel Sanayi çiftlik yarıçapı gibi alan sınırlarına dokunmaz.\n" +
                    "\n" +
                    "Tüm Bulldozer + yollar modlarında çalışır ve kayıtlı rengini değiştirmez."
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.UseCustomColorsForNetLanes)), "▪ Çit/işaretleme için özel renkler (NetLanes)" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.UseCustomColorsForNetLanes)),
                    "<Açılması önerilir>\n" +
                    "\n" +
                    "Çit, çalı çiti, işaretleme vb. yerleştirirken özel dış çizgi rengini ve opaklığını kullanır.\n" +
                    "\n" +
                    "- Normal yollar Bulldozer + yollar ayarını izler.\n" +
                    "- Vanilla mavi için kapat.\n" +
                    "- Çakışma uyarı rengi açıksa önceliklidir."
                },

                // Panel style
                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.PanelStyle)), "▪ Panel stili" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.PanelStyle)),
                    "**Koyu (Vanilla)**\n" +
                    "- Legacy UI veya Modern UI ile uyumludur.\n" +
                    "- Oyunun arayüz opaklığı ayarını izler.\n" +
                    "\n" +
                    "**Cam (Özel)**\n" +
                    "- Daha açık, hafif şeffaf arka plan.\n" +
                    "- Aşağıdaki kaydırıcıyla opaklığı ayarla.\n" +
                    "\n" +
                    "Yalnızca Hover Colors panelini etkiler."
                },
                { m_Settings.GetPanelStyleLocaleID("Dark"), "Koyu (Vanilla)" },
                { m_Settings.GetPanelStyleLocaleID("Glass"), "Cam (Özel)" },

                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.LauncherLocation)), "▪ Panel düğmesinin konumu" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.LauncherLocation)),
                    "Sol üst veya sağ üst köşeyi (Universal Mod Menu ile birlikte) ya da yalnızca menüyü seç.\n\n**Universal Mod Menu** = sağ alttaki Paradox simgesi. Değişiklik hemen uygulanır."
                },
                { m_Settings.GetLauncherLocationLocaleID("TopLeft"), "Sol üst + Universal" },
                { m_Settings.GetLauncherLocationLocaleID("TopRight"), "Sağ üst + Universal (varsayılan)" },
                { m_Settings.GetLauncherLocationLocaleID("UniversalMenu"), "Yalnızca Universal Mod Menu" },

                // Panel opacity
                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.PanelOpacityPercent)), "▪ Panel opaklığı" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.PanelOpacityPercent)),
                    "**Cam (Özel)** panelinin arka plan opaklığı.\n" +
                    "\n" +
                    "**%30** = en şeffaf.\n" +
                    "**%100** = neredeyse opak, şehir biraz görünür.\n" +
                    "\n" +
                    "Yalnızca arka plan değişir; metin, simgeler ve renk örnekleri okunaklı kalır.\n" +
                    "\n" +
                    "**Koyu (Vanilla)** oyunun Arayüz Opaklığını izler, bu yüzden bu kaydırıcı gizlenir."
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.PanelTooltipsEnabled)), "▪ İpuçlarını göster (önerilen)" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.PanelTooltipsEnabled)),
                    "<Açık bırak>\n" +
                    "\n" +
                    "Düğmelerin üstüne gelince yardım gösterir.\n" +
                    "\n" +
                    "Kapalıysa başlık çubuğundaki (i) ile tekrar aç.\n" +
                    "\n" +
                    "Yalnızca burada, Seçenekler menüsünde kapatılabilir."
                },

                // Reset buttons
                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.ResetModDefaults)), "Mod varsayılanlarına sıfırla" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.ResetModDefaults)),
                    "Hover Colors varsayılan ayarlarına döner; ortak bölge renkleri sıfırlanır. Yakınlaştırmaya göre ölçekleme yüzeyler ve çıkarım alanları için açık, bölgeler ve park bölgeleri için kapalı.\n" +
                    "HC bölge ve park bölgesi görünürlük ayarlarını da sıfırlar.\n" +
                    "\n" +
                    "**Kaydedilen ön ayarlar (A ve B setleri) silinir.**\n" +
                    "Bölgelere özel renkler, adlar ve kısayollar korunur."
                },
                { m_Settings.GetOptionWarningLocaleID(nameof(HoverColorsSettings.ResetModDefaults)),
                    "Tüm Hover Colors ayarları sıfırlansın mı?\n" +
                    "\n" +
                    "Kayıtlı presetler (Set A ve Set B) silinecek."
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.ResetColorsToVanilla)), "Renkleri vanilla olarak sıfırla" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.ResetColorsToVanilla)),
                    "Vurguları, kılavuzları, ortak bölge renklerini, kalınlıkları ve harita sınırlarını oyun varsayılanlarına döndürür.\n" +
                    "Yüzey ve çıkarım alanı kenarları ve noktaları: %100; yakınlaştırmaya göre ölçekleme kapalı.\n" +
                    "\n" +
                    "Özel bölge renkleri, adlar, araç davranışı, ön ayarlar, panel seçenekleri ve kısayollar korunur.\n" +
                    "Bölge adı ve alan görünürlüğü korunur.\n" +
                    "Özel renkleri sıfırlamak için bölge panelinde tümünü sıfırla seçeneğini kullanın."
                },
                { m_Settings.GetOptionWarningLocaleID(nameof(HoverColorsSettings.ResetColorsToVanilla)),
                    "Modun kontrol ettiği renkler oyun görünümüne dönsün mü?\n" +
                    "\n" +
                    "Presetler, araç davranışı ve panel seçenekleri korunur."
                },

                // Keybinds
                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.TogglePanelBinding)), "Ana paneli aç/kapat" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.TogglePanelBinding)),
                    "Şehir içi renk panelini <açmak / kapatmak> için kısayol."
                },
                { m_Settings.GetBindingKeyLocaleID(Mod.kTogglePanelActionName), "Hover Colors panelini aç/kapat" },

                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.ToggleHoverHighlightsBinding)), "Fareyle vurgulamayı göster/gizle" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.ToggleHoverHighlightsBinding)),
                    "Başlık çubuğundaki göz düğmesi için isteğe bağlı kısayol: vurgu ve dolguyu anında aç/kapat.\n" +
                    "Varsayılan olarak atanmamış; istediğin tuşu seç."
                },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleHighlightsActionName), "Göz: vurgulamayı aç/kapat" },



                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.ToggleInvisibleNetworksBinding)), "Görünmez ağları göster veya gizle" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.ToggleInvisibleNetworksBinding)), "İsteğe bağlı: görünmez ağların kesik çizgilerini göster/gizle. Varsayılan olarak atanmamış." },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleInvisibleNetworksActionName), "Görünmez ağları göster veya gizle" },

                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.TogglePresetBinding)), "Preset 1+2 değiştir" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.TogglePresetBinding)),
                    "Kısayol şunlar arasında geçer:\n" +
                    "<preset 1 ve preset 2>."
                },
                { m_Settings.GetBindingKeyLocaleID(Mod.kTogglePresetActionName), "Preset 1 ve 2 arasında geç" },

                // About name + version
                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.NameText)), "Mod" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.NameText)), string.Empty },

                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.VersionText)), "Sürüm" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.VersionText)), string.Empty },

                // About Paradox Mods link button
                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.OpenParadox)), "Mochi'nin Paradox Mods'u" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.OpenParadox)), "**Yazarın Paradox Mods sayfasını aç.**" },

                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.MochiDedicationText)),
                    "Mochi'nin sevgi dolu anısına."
                },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.MochiDedicationText)),
                    "Bu mod Mochi’ye adanmıştır.\n" +
                    "7 yaşında sahiplenilen, çok sevilen bir köpekti\n" +
                    "ve 13 yıl sevgiyle mutluluk verdi.\n" +
                    "Mochi olmasaydı bu mod da olmazdı."
                },
            };
        }

        public void Unload()
        {
        }
    }
}
