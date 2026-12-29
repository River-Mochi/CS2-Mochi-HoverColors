// <copyright file="LocaleVI.cs" company="River-Mochi">
// Copyright (C) 2026 River-Mochi.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// Copyright and license notices MUST be preserved.
// ================= </copyright> ======================

// File: Localization/LocaleVI.cs
// Purpose: Vietnamese (vi-VN) strings for the Options Menu.
// Strings for the in-city cohtml panel live separately in L10n/lang/vi-VN.json.

namespace HoverColors
{
    using System.Collections.Generic;
    using Colossal;

    public class LocaleVI : IDictionarySource
    {
        private readonly HoverColorsSettings m_Settings;

        public LocaleVI(HoverColorsSettings settings)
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
                { m_Settings.GetOptionTabLocaleID(HoverColorsSettings.Actions), "Thao tác" },
                { m_Settings.GetOptionTabLocaleID(HoverColorsSettings.KeyBindings), "Phím tắt" },
                { m_Settings.GetOptionTabLocaleID(HoverColorsSettings.About), "Giới thiệu" },

                // Groups
                { m_Settings.GetOptionGroupLocaleID(HoverColorsSettings.kToolColors), "Màu công cụ" },
                { m_Settings.GetOptionGroupLocaleID(HoverColorsSettings.kPanel), "Bảng" },
                { m_Settings.GetOptionGroupLocaleID(HoverColorsSettings.kReset), "Đặt lại" },
                { m_Settings.GetOptionGroupLocaleID(HoverColorsSettings.kKeyBindings), "Phím tắt" },
                // AboutInfo + AboutLinks intentionally have empty group headers.
                { m_Settings.GetOptionGroupLocaleID(HoverColorsSettings.kAboutInfo), string.Empty },
                { m_Settings.GetOptionGroupLocaleID(HoverColorsSettings.kAboutLinks), string.Empty },
                { m_Settings.GetOptionGroupLocaleID(HoverColorsSettings.kAboutDedication), "Tưởng nhớ" },

                // Tool color behavior
                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.ToolColorMode)), "▪ Bulldozer + đường" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.ToolColorMode)),
                    "Màu viền khi phá dỡ hoặc xây đường và lối đi.\n" +
                    "\n" +
                    "**1. Khuyên dùng**\n" +
                    "Vàng khi phá dỡ, xanh dương dịu hơn khi xây đường và lối đi. Rê chuột trên đường bình thường vẫn giữ màu viền riêng.\n" +
                    "\n" +
                    "**2. Màu công cụ vanilla**\n" +
                    "Dùng màu xanh dương mặc định của game.\n" +
                    "\n" +
                    "**3. Giữ màu của tôi**\n" +
                    "Luôn dùng màu viền bạn chọn.\n" +
                    "\n" +
                    "Màu tô xem trước của đường theo ô màu xem trước trong Đường hướng dẫn.\n" +
                    "\n" +
                    "Màu đã lưu được giữ nguyên."
                },
                { m_Settings.GetToolColorModeLocaleID("Recommended"), "1. Khuyên dùng" },
                { m_Settings.GetToolColorModeLocaleID("Vanilla"), "2. Màu công cụ vanilla" },
                { m_Settings.GetToolColorModeLocaleID("Custom"), "3. Giữ màu của tôi" },

                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.UseOverlapWarningColor)), "▪ Màu cảnh báo chồng lấn" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.UseOverlapWarningColor)),
                    "<Nên bật>\n" +
                    "Giữ viền đỏ cá hồi vanilla khi không thể đặt vật thể hoặc mạng vì chồng lấn.\n" +
                    "Giới hạn vùng, như bán kính trang trại Công nghiệp chuyên biệt, không bị đổi.\n" +
                    "\n" +
                    "Hoạt động với mọi chế độ Bulldozer + đường và không ghi đè màu đã lưu."
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.UseCustomColorsForNetLanes)), "▪ Màu riêng cho hàng rào/vạch kẻ (NetLanes)" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.UseCustomColorsForNetLanes)),
                    "<Nên bật>\n" +
                    "\n" +
                    "Dùng màu viền và độ đục đã chọn khi đặt hàng rào, hàng rào cây, vạch kẻ và tương tự.\n" +
                    "\n" +
                    "- Đường thường theo cài đặt Bulldozer + đường.\n" +
                    "- Tắt để dùng màu xanh dương mặc định của game.\n" +
                    "- Màu cảnh báo chồng lấn được ưu tiên nếu bật."
                },

                // Panel style
                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.PanelStyle)), "▪ Kiểu bảng" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.PanelStyle)),
                    "**Tối (Vanilla)**\n" +
                    "- Khớp với Legacy UI hoặc Modern UI.\n" +
                    "- Theo độ đục giao diện của game.\n" +
                    "\n" +
                    "**Kính (Tùy chỉnh)**\n" +
                    "- Nền sáng hơn, hơi trong suốt.\n" +
                    "- Chỉnh độ đục bằng thanh trượt bên dưới.\n" +
                    "\n" +
                    "Chỉ ảnh hưởng bảng Hover Colors."
                },
                { m_Settings.GetPanelStyleLocaleID("Dark"), "Tối (Vanilla)" },
                { m_Settings.GetPanelStyleLocaleID("Glass"), "Kính (Tùy chỉnh)" },

                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.LauncherLocation)), "▪ Vị trí nút bảng" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.LauncherLocation)),
                    "Chọn góc trên trái hoặc phải (đồng thời có trong menu mod), hoặc chỉ menu mod.\n\n**Universal Mod Menu** = biểu tượng Paradox ở góc dưới phải. Thay đổi có hiệu lực ngay."
                },
                { m_Settings.GetLauncherLocationLocaleID("TopLeft"), "Trên trái + Universal" },
                { m_Settings.GetLauncherLocationLocaleID("TopRight"), "Trên phải + Universal (mặc định)" },
                { m_Settings.GetLauncherLocationLocaleID("UniversalMenu"), "Chỉ Universal Mod Menu" },

                // Panel opacity
                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.PanelOpacityPercent)), "▪ Độ đục bảng" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.PanelOpacityPercent)),
                    "Độ đục nền của bảng **Kính (Tùy chỉnh)**.\n" +
                    "\n" +
                    "**30%** = trong suốt nhất.\n" +
                    "**100%** = gần như đặc, vẫn thấy chút thành phố.\n" +
                    "\n" +
                    "Chỉ nền thay đổi; chữ, biểu tượng và ô màu luôn dễ đọc.\n" +
                    "\n" +
                    "**Tối (Vanilla)** theo Độ đục Giao diện của game nên thanh này sẽ bị ẩn."
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.PanelTooltipsEnabled)), "▪ Hiện mẹo (khuyên dùng)" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.PanelTooltipsEnabled)),
                    "<Nên để bật>\n" +
                    "\n" +
                    "Hiện trợ giúp khi rê chuột lên nút.\n" +
                    "\n" +
                    "Nếu tắt, bấm (i) trên thanh tiêu đề để bật lại.\n" +
                    "\n" +
                    "Chỉ tắt được tại đây trong Tùy chọn."
                },

                // Reset buttons
                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.ResetModDefaults)), "Đặt lại mặc định mod" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.ResetModDefaults)),
                    "Khôi phục cài đặt mặc định của Hover Colors, gồm màu chung của quận. Bật thay đổi kích thước theo zoom cho bề mặt và khu khai thác, tắt cho quận và quận công viên.\n" +
                    "Đặt lại cả cài đặt hiển thị quận và quận công viên của HC.\n" +
                    "\n" +
                    "**Xóa các bộ màu đã lưu (nhóm A và B).**\n" +
                    "Giữ màu riêng, tên quận và phím tắt."
                },
                { m_Settings.GetOptionWarningLocaleID(nameof(HoverColorsSettings.ResetModDefaults)),
                    "Đặt lại mọi cài đặt Hover Colors?\n" +
                    "\n" +
                    "Preset đã lưu (Set A và Set B) sẽ bị xóa."
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.ResetColorsToVanilla)), "Đặt lại màu vanilla" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.ResetColorsToVanilla)),
                    "Khôi phục màu tô sáng, đường dẫn, màu chung của quận, độ dày và ranh giới bản đồ mặc định của game.\n" +
                    "Viền và điểm bề mặt/khu khai thác: 100%; tắt thay đổi kích thước theo zoom.\n" +
                    "\n" +
                    "Giữ màu riêng, tên, hành vi công cụ, bộ màu đã lưu, tùy chọn bảng và phím tắt.\n" +
                    "Giữ cài đặt hiển thị tên và vùng quận.\n" +
                    "Dùng đặt lại tất cả trong bảng quận để khôi phục màu riêng."
                },
                { m_Settings.GetOptionWarningLocaleID(nameof(HoverColorsSettings.ResetColorsToVanilla)),
                    "Đặt lại các màu do mod kiểm soát về giao diện gốc của game?\n" +
                    "\n" +
                    "Preset, hành vi công cụ và tùy chọn bảng vẫn được giữ."
                },

                // Keybinds
                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.TogglePanelBinding)), "Mở/đóng bảng chính" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.TogglePanelBinding)),
                    "Phím tắt để <mở / đóng> bảng màu trong thành phố."
                },
                { m_Settings.GetBindingKeyLocaleID(Mod.kTogglePanelActionName), "Bật/tắt bảng Hover Colors" },

                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.ToggleHoverHighlightsBinding)), "Hiện/ẩn tô sáng khi rê chuột" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.ToggleHoverHighlightsBinding)),
                    "Phím tắt tùy chọn cho nút mắt trên thanh tiêu đề: bật/tắt tô sáng và màu tô ngay lập tức.\n" +
                    "Mặc định chưa gán phím; tùy chọn phím bạn thích."
                },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleHighlightsActionName), "Nút mắt: bật/tắt tô sáng" },



                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.ToggleInvisibleNetworksBinding)), "Hiện hoặc ẩn mạng lưới vô hình" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.ToggleInvisibleNetworksBinding)), "Tùy chọn: hiện/ẩn nét đứt của mạng lưới vô hình. Mặc định chưa gán phím." },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleInvisibleNetworksActionName), "Hiện hoặc ẩn mạng lưới vô hình" },

                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.TogglePresetBinding)), "Đổi preset 1+2" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.TogglePresetBinding)),
                    "Phím tắt để đổi giữa\n" +
                    "<preset 1 và preset 2>."
                },
                { m_Settings.GetBindingKeyLocaleID(Mod.kTogglePresetActionName), "Đổi giữa preset 1 và 2" },

                // About name + version
                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.NameText)), "Mod" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.NameText)), string.Empty },

                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.VersionText)), "Phiên bản" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.VersionText)), string.Empty },

                // About Paradox Mods link button
                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.OpenParadox)), "Paradox Mods của Mochi" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.OpenParadox)), "**Mở trang Paradox Mods của tác giả.**" },

                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.MochiDedicationText)),
                    "Thương nhớ Mochi."
                },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.MochiDedicationText)),
                    "Mod này dành tặng Mochi.\n" +
                    "Cô bé là một chú chó được yêu thương, được nhận nuôi lúc 7 tuổi,\n" +
                    "và mang đến 13 năm yêu thương, niềm vui.\n" +
                    "Không có Mochi thì mod này cũng không thể có."
                },
            };
        }

        public void Unload()
        {
        }
    }
}
