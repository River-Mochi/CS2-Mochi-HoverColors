// <copyright file="LocaleTH.cs" company="River-Mochi">
// Copyright (C) 2026 River-Mochi.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// Copyright and license notices MUST be preserved.
// ================= </copyright> ======================

// File: Localization/LocaleTH.cs
// Purpose: Thai (th-TH) strings for the Options Menu.
// Strings for the in-city cohtml panel live separately in L10n/lang/th-TH.json.

namespace HoverColors
{
    using System.Collections.Generic;
    using Colossal;

    public class LocaleTH : IDictionarySource
    {
        private readonly HoverColorsSettings m_Settings;

        public LocaleTH(HoverColorsSettings settings)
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
                { m_Settings.GetOptionTabLocaleID(HoverColorsSettings.Actions), "การทำงาน" },
                { m_Settings.GetOptionTabLocaleID(HoverColorsSettings.KeyBindings), "ปุ่มลัด" },
                { m_Settings.GetOptionTabLocaleID(HoverColorsSettings.About), "เกี่ยวกับ" },

                // Groups
                { m_Settings.GetOptionGroupLocaleID(HoverColorsSettings.kToolColors), "สีของเครื่องมือ" },
                { m_Settings.GetOptionGroupLocaleID(HoverColorsSettings.kPanel), "แผง" },
                { m_Settings.GetOptionGroupLocaleID(HoverColorsSettings.kReset), "รีเซ็ต" },
                { m_Settings.GetOptionGroupLocaleID(HoverColorsSettings.kKeyBindings), "ปุ่มลัด" },
                // AboutInfo + AboutLinks intentionally have empty group headers.
                { m_Settings.GetOptionGroupLocaleID(HoverColorsSettings.kAboutInfo), string.Empty },
                { m_Settings.GetOptionGroupLocaleID(HoverColorsSettings.kAboutLinks), string.Empty },
                { m_Settings.GetOptionGroupLocaleID(HoverColorsSettings.kAboutDedication), "อุทิศให้" },

                // Tool color behavior
                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.ToolColorMode)), "▪ เครื่องมือรื้อถอน + ถนน" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.ToolColorMode)),
                    "กำหนดสีเส้นขอบตอนรื้อถอนหรือสร้างถนนและทางเดิน\n" +
                    "\n" +
                    "**1. แนะนำ**\n" +
                    "รื้อถอนใช้สีเหลือง สร้างถนนและทางเดินใช้สีน้ำเงินอ่อนลง ชี้เมาส์บนถนนตามปกติยังใช้สีเส้นขอบที่ตั้งไว้\n" +
                    "\n" +
                    "**2. สีเครื่องมือ vanilla**\n" +
                    "ใช้สีน้ำเงินปกติของเกม\n" +
                    "\n" +
                    "**3. ใช้สีของฉัน**\n" +
                    "ใช้สีเส้นขอบที่เลือกไว้ทุกกรณี\n" +
                    "\n" +
                    "สีพื้นตัวอย่างถนนใช้สีตัวอย่างในเส้นช่วย\n" +
                    "\n" +
                    "สีที่บันทึกไว้จะไม่เปลี่ยน"
                },
                { m_Settings.GetToolColorModeLocaleID("Recommended"), "1. แนะนำ" },
                { m_Settings.GetToolColorModeLocaleID("Vanilla"), "2. สีเครื่องมือ vanilla" },
                { m_Settings.GetToolColorModeLocaleID("Custom"), "3. ใช้สีของฉัน" },

                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.UseOverlapWarningColor)), "▪ สีเตือนเมื่อวัตถุซ้อนทับ" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.UseOverlapWarningColor)),
                    "<แนะนำให้เปิด>\n" +
                    "แสดงเส้นขอบแดงแซลมอน vanilla เมื่อวางวัตถุหรือเน็ตเวิร์กไม่ได้เพราะซ้อนทับ\n" +
                    "ขอบเขตพื้นที่ เช่น รัศมีฟาร์ม Specialized Industry จะไม่เปลี่ยน\n" +
                    "\n" +
                    "ใช้ได้กับทุกโหมด เครื่องมือรื้อถอน + ถนน และไม่เขียนทับสีที่บันทึกไว้"
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.UseCustomColorsForNetLanes)), "▪ สีรั้ว/เครื่องหมายแบบกำหนดเอง (NetLanes)" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.UseCustomColorsForNetLanes)),
                    "<แนะนำให้เปิด>\n" +
                    "\n" +
                    "ใช้สีและความทึบของเส้นขอบที่ตั้งไว้เมื่อวางรั้ว แนวพุ่มไม้ เครื่องหมาย ฯลฯ\n" +
                    "\n" +
                    "- ถนนปกติใช้การตั้งค่าเครื่องมือรื้อถอน + ถนน\n" +
                    "- ปิดเพื่อใช้สีน้ำเงินเดิมของเกม\n" +
                    "- สีเตือนการซ้อนทับมีผลก่อนเมื่อเปิดไว้"
                },

                // Panel style
                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.PanelStyle)), "▪ รูปแบบแผง" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.PanelStyle)),
                    "**มืด (แบบเกม)**\n" +
                    "- เข้ากับ Legacy UI หรือ Modern UI\n" +
                    "- ใช้ค่าความทึบของ UI ในเกม\n" +
                    "\n" +
                    "**กระจก (กำหนดเอง)**\n" +
                    "- พื้นหลังสว่างและโปร่งใสเล็กน้อย\n" +
                    "- ปรับความทึบด้วยสไลเดอร์ด้านล่าง\n" +
                    "\n" +
                    "มีผลเฉพาะแผง Hover Colors"
                },
                { m_Settings.GetPanelStyleLocaleID("Dark"), "มืด (แบบเกม)" },
                { m_Settings.GetPanelStyleLocaleID("Glass"), "กระจก (กำหนดเอง)" },

                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.LauncherLocation)), "▪ ตำแหน่งปุ่มแผง" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.LauncherLocation)),
                    "เลือกมุมซ้ายบนหรือขวาบน (แสดงในเมนูม็อดด้วย) หรือเฉพาะเมนูม็อด\n\n**Universal Mod Menu** = ไอคอน Paradox มุมขวาล่าง เปลี่ยนทันที"
                },
                { m_Settings.GetLauncherLocationLocaleID("TopLeft"), "ซ้ายบน + Universal" },
                { m_Settings.GetLauncherLocationLocaleID("TopRight"), "ขวาบน + Universal (ค่าเริ่มต้น)" },
                { m_Settings.GetLauncherLocationLocaleID("UniversalMenu"), "เฉพาะ Universal Mod Menu" },

                // Panel opacity
                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.PanelOpacityPercent)), "▪ ความทึบของแผง" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.PanelOpacityPercent)),
                    "ความทึบพื้นหลังของแผง **กระจก (กำหนดเอง)**\n" +
                    "\n" +
                    "**30%** = โปร่งใสที่สุด\n" +
                    "**100%** = เกือบทึบ แต่ยังเห็นเมืองเล็กน้อย\n" +
                    "\n" +
                    "เปลี่ยนเฉพาะพื้นหลัง ข้อความ ไอคอน และสียังอ่านง่าย\n" +
                    "\n" +
                    "**มืด (แบบเกม)** ใช้ค่าความทึบ Interface ของเกม จึงซ่อนสไลเดอร์นี้"
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.PanelTooltipsEnabled)), "▪ แสดงทูลทิป (แนะนำ)" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.PanelTooltipsEnabled)),
                    "<ควรเปิดไว้>\n" +
                    "\n" +
                    "แสดงคำช่วยเหลือเมื่อชี้เมาส์ที่ปุ่ม\n" +
                    "\n" +
                    "หากปิด ให้คลิก (i) บนแถบชื่อเพื่อเปิดอีกครั้ง\n" +
                    "\n" +
                    "ปิดได้เฉพาะในเมนูตัวเลือกนี้"
                },

                // Reset buttons
                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.ResetModDefaults)), "รีเซ็ตเป็นค่าเริ่มต้นของม็อด" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.ResetModDefaults)),
                    "คืนค่าเริ่มต้นของ Hover Colors รวมถึงสีเขตร่วม เปิดการปรับขนาดตามซูมสำหรับพื้นผิวและพื้นที่สกัด แต่ปิดสำหรับเขตและเขตสวนสาธารณะ\n" +
                    "รีเซ็ตการตั้งค่าการแสดงเขตและเขตสวนสาธารณะของ HC ด้วย\n" +
                    "\n" +
                    "**ลบพรีเซ็ตที่บันทึกไว้ (ชุด A และ B)**\n" +
                    "เก็บสีรายเขต ชื่อเขต และปุ่มลัดไว้"
                },
                { m_Settings.GetOptionWarningLocaleID(nameof(HoverColorsSettings.ResetModDefaults)),
                    "รีเซ็ตค่า Hover Colors ทั้งหมดหรือไม่?\n" +
                    "\n" +
                    "พรีเซ็ตที่บันทึกไว้ (Set A และ Set B) จะถูกลบ"
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.ResetColorsToVanilla)), "รีเซ็ตสีเป็น vanilla" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.ResetColorsToVanilla)),
                    "คืนค่าไฮไลต์ เส้นช่วย สีเขตร่วม ความหนา และขอบแผนที่ตามค่าเกม\n" +
                    "ขอบและจุดพื้นผิว/พื้นที่สกัด: 100%; ปิดการปรับขนาดตามซูม\n" +
                    "\n" +
                    "เก็บสีรายเขต ชื่อ การทำงานของเครื่องมือ พรีเซ็ต ตัวเลือกแผงและปุ่มลัดไว้\n" +
                    "เก็บการตั้งค่าการแสดงชื่อและพื้นที่เขตไว้\n" +
                    "ใช้รีเซ็ตทั้งหมดในแผงเขตเพื่อคืนสีรายเขต"
                },
                { m_Settings.GetOptionWarningLocaleID(nameof(HoverColorsSettings.ResetColorsToVanilla)),
                    "คืนสีที่ม็อดควบคุมเป็นหน้าตาเดิมของเกมหรือไม่?\n" +
                    "\n" +
                    "พรีเซ็ต การทำงานของเครื่องมือ และตัวเลือกแผงจะยังอยู่"
                },

                // Keybinds
                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.TogglePanelBinding)), "เปิด/ปิดแผงหลัก" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.TogglePanelBinding)),
                    "ปุ่มลัดสำหรับ<เปิด / ปิด>แผงสีในเมือง"
                },
                { m_Settings.GetBindingKeyLocaleID(Mod.kTogglePanelActionName), "สลับแผง Hover Colors" },

                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.ToggleHoverHighlightsBinding)), "แสดง/ซ่อนไฮไลต์เมื่อชี้เมาส์" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.ToggleHoverHighlightsBinding)),
                    "ปุ่มลัดเสริมของไอคอนรูปตาบนแถบชื่อ: เปิด/ปิดไฮไลต์และสีพื้นทันที\n" +
                    "ค่าเริ่มต้นไม่กำหนดปุ่ม เลือกเองได้"
                },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleHighlightsActionName), "รูปตา: สลับไฮไลต์" },



                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.ToggleInvisibleNetworksBinding)), "แสดงหรือซ่อนเครือข่ายล่องหน" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.ToggleInvisibleNetworksBinding)), "ทางเลือก: แสดง/ซ่อนเส้นประของเครือข่ายล่องหน ค่าเริ่มต้นไม่กำหนดปุ่ม" },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleInvisibleNetworksActionName), "แสดงหรือซ่อนเครือข่ายล่องหน" },

                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.TogglePresetBinding)), "สลับพรีเซ็ต 1+2" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.TogglePresetBinding)),
                    "ปุ่มลัดเพื่อสลับระหว่าง\n" +
                    "<พรีเซ็ต 1 และพรีเซ็ต 2>"
                },
                { m_Settings.GetBindingKeyLocaleID(Mod.kTogglePresetActionName), "สลับระหว่างพรีเซ็ต 1 และ 2" },

                // About name + version
                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.NameText)), "ม็อด" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.NameText)), string.Empty },

                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.VersionText)), "เวอร์ชัน" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.VersionText)), string.Empty },

                // About Paradox Mods link button
                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.OpenParadox)), "Paradox Mods ของ Mochi" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.OpenParadox)), "**เปิดหน้า Paradox Mods ของผู้สร้าง**" },

                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.MochiDedicationText)),
                    "ด้วยรักและคิดถึง Mochi"
                },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.MochiDedicationText)),
                    "ม็อดนี้อุทิศให้ Mochi\n" +
                    "เธอเป็นน้องหมาที่รักมาก รับมาเลี้ยงตอนอายุ 7 ปี\n" +
                    "และมอบความรักกับความสุขให้ 13 ปี\n" +
                    "ถ้าไม่มี Mochi ม็อดนี้ก็คงไม่มีวันนี้"
                },
            };
        }

        public void Unload()
        {
        }
    }
}
