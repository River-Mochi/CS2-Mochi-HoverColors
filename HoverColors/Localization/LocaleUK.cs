// <copyright file="LocaleUK.cs" company="River-Mochi">
// Copyright (C) 2026 River-Mochi.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// Copyright and license notices MUST be preserved.
// ================= </copyright> ======================

// File: Localization/LocaleUK.cs
// Purpose: Ukrainian (uk-UA) strings for the Options Menu.
// Strings for the in-city cohtml panel live separately in L10n/lang/uk-UA.json.

namespace HoverColors
{
    using System.Collections.Generic;
    using Colossal;

    public class LocaleUK : IDictionarySource
    {
        private readonly HoverColorsSettings m_Settings;

        public LocaleUK(HoverColorsSettings settings)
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
                { m_Settings.GetOptionTabLocaleID(HoverColorsSettings.Actions), "Дії" },
                { m_Settings.GetOptionTabLocaleID(HoverColorsSettings.KeyBindings), "Клавіші" },
                { m_Settings.GetOptionTabLocaleID(HoverColorsSettings.About), "Про мод" },

                // Groups
                { m_Settings.GetOptionGroupLocaleID(HoverColorsSettings.kToolColors), "Поведінка кольорів інструментів" },
                { m_Settings.GetOptionGroupLocaleID(HoverColorsSettings.kPanel), "Панель" },
                { m_Settings.GetOptionGroupLocaleID(HoverColorsSettings.kReset), "Скидання" },
                { m_Settings.GetOptionGroupLocaleID(HoverColorsSettings.kKeyBindings), "Клавіші" },
                // AboutInfo + AboutLinks intentionally have empty group headers.
                { m_Settings.GetOptionGroupLocaleID(HoverColorsSettings.kAboutInfo), string.Empty },
                { m_Settings.GetOptionGroupLocaleID(HoverColorsSettings.kAboutLinks), string.Empty },
                { m_Settings.GetOptionGroupLocaleID(HoverColorsSettings.kAboutDedication), "Присвята" },

                // Tool color behavior
                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.ToolColorMode)), "▪ Бульдозер + дороги" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.ToolColorMode)),
                    "Кольори контуру під час знесення або будівництва доріг і стежок.\n" +
                    "\n" +
                    "**1. Рекомендовано**\n" +
                    "Жовтий при знесенні, м’якший синій при будівництві доріг і стежок. Звичайне наведення на дорогу зберігає ваш колір контуру.\n" +
                    "\n" +
                    "**2. Кольори гри**\n" +
                    "Використовує звичайний синій колір гри.\n" +
                    "\n" +
                    "**3. Мій колір**\n" +
                    "Усюди використовує ваш колір контуру.\n" +
                    "\n" +
                    "Заливка попереднього перегляду дороги залежить від кольору передперегляду в розділі «Напрямні».\n" +
                    "\n" +
                    "Збережений колір не змінюється."
                },
                { m_Settings.GetToolColorModeLocaleID("Recommended"), "1. Рекомендовано" },
                { m_Settings.GetToolColorModeLocaleID("Vanilla"), "2. Кольори гри" },
                { m_Settings.GetToolColorModeLocaleID("Custom"), "3. Мій колір" },

                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.UseOverlapWarningColor)), "▪ Колір попередження про перекриття" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.UseOverlapWarningColor)),
                    "<Рекомендовано увімкнути>\n" +
                    "Зберігає червоно-рожевий контур гри, коли розміщення об’єкта чи мережі заблоковано через перекриття.\n" +
                    "Межі зон, як-от радіус ферми спеціалізованої промисловості, не змінюються.\n" +
                    "\n" +
                    "Працює з усіма режимами «Бульдозер + дороги» і не змінює збережений колір."
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.UseCustomColorsForNetLanes)), "▪ Власні кольори огорож/розмітки (NetLanes)" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.UseCustomColorsForNetLanes)),
                    "<Рекомендовано увімкнути>\n" +
                    "\n" +
                    "Використовує ваш колір і непрозорість контуру при розміщенні огорож, живоплотів, розмітки тощо.\n" +
                    "\n" +
                    "- Звичайні дороги враховують режим «Бульдозер + дороги».\n" +
                    "- Вимкніть, щоб використовувати синій колір гри.\n" +
                    "- Колір попередження про перекриття має пріоритет, якщо ввімкнений."
                },

                // Panel style

                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.PanelStyle)), "▪ Стиль панелі" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.PanelStyle)),
                    "**Темна (як у грі)**\n" +
                    "- Відповідає класичному або сучасному інтерфейсу.\n" +
                    "- Враховує непрозорість інтерфейсу гри.\n" +
                    "\n" +
                    "**Скляна (власна)**\n" +
                    "- Світліше, трохи прозоре тло.\n" +
                    "- Непрозорість регулюється повзунком нижче.\n" +
                    "\n" +
                    "Лише для панелі Hover Colors."
                },
                { m_Settings.GetPanelStyleLocaleID("Dark"), "Темна (як у грі)" },
                { m_Settings.GetPanelStyleLocaleID("Glass"), "Скляна (власна)" },

                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.LauncherLocation)), "▪ Розташування кнопки панелі" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.LauncherLocation)),
                    "Верхній правий або лівий кут (також в універсальному меню модів), або лише універсальне меню модів.\n" +
                    "\n" +
                    "**Універсальне меню модів** — значок Paradox внизу праворуч. Кнопка переміщується одразу."
                },
                { m_Settings.GetLauncherLocationLocaleID("TopLeft"), "Вгорі ліворуч + меню модів" },
                { m_Settings.GetLauncherLocationLocaleID("TopRight"), "Вгорі праворуч + меню модів (типово)" },
                { m_Settings.GetLauncherLocationLocaleID("UniversalMenu"), "Лише універсальне меню модів" },

                // Panel opacity
                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.PanelOpacityPercent)), "▪ Непрозорість панелі" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.PanelOpacityPercent)),
                    "Непрозорість тла панелі **Скляна (власна)**.\n" +
                    "\n" +
                    "**30%** — найпрозоріше тло.\n" +
                    "**100%** — майже непрозоре, місто трохи видно.\n" +
                    "\n" +
                    "Змінюється лише тло; текст, значки й зразки кольорів залишаються читабельними.\n" +
                    "\n" +
                    "Панель **Темна (як у грі)** враховує непрозорість інтерфейсу гри, тож цей повзунок приховано."
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.PanelTooltipsEnabled)), "▪ Показувати підказки (рекомендовано)" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.PanelTooltipsEnabled)),
                    "<Залиште увімкненим>\n" +
                    "\n" +
                    "Показує підказки при наведенні на кнопки.\n" +
                    "\n" +
                    "Увімкніть знову кнопкою (i) у заголовку.\n" +
                    "\n" +
                    "Вимкнути можна лише тут, у налаштуваннях."
                },


                // Reset buttons
                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.ResetModDefaults)), "Скинути до налаштувань мода" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.ResetModDefaults)),
                    "Відновлює стандартні налаштування Hover Colors, зокрема спільні кольори районів. Масштабування із зумом увімкнене для поверхонь і видобувних зон, вимкнене для районів і паркових районів.\n" +
                    "Також скидає налаштування видимості районів і паркових районів у HC.\n" +
                    "\n" +
                    "**Збережені пресети (набори A і B) буде видалено.**\n" +
                    "Індивідуальні кольори й назви районів та гарячі клавіші зберігаються."
                },
                { m_Settings.GetOptionWarningLocaleID(nameof(HoverColorsSettings.ResetModDefaults)),
                    "Скинути всі налаштування Hover Colors до початкових?\n" +
                    "\n" +
                    "Збережені пресети (набори A і B) буде видалено." },

                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.ResetColorsToVanilla)), "Повернути кольори гри" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.ResetColorsToVanilla)),
                    "Відновлює стандартні ігрові підсвічування, напрямні, спільні кольори районів, товщину та межі мапи.\n" +
                    "Межі й точки поверхонь і видобувних зон: 100%; масштабування із зумом вимкнено.\n" +
                    "\n" +
                    "Індивідуальні кольори, назви, поведінка інструментів, пресети, параметри панелі та гарячі клавіші зберігаються.\n" +
                    "Видимість назв і територій районів зберігається.\n" +
                    "Для відновлення індивідуальних кольорів скористайтеся загальним скиданням у панелі районів."
                },
                { m_Settings.GetOptionWarningLocaleID(nameof(HoverColorsSettings.ResetColorsToVanilla)),
                    "Повернути кольори, якими керує мод, до ігрових?\n" +
                    "\n" +
                    "Пресети, поведінка інструментів і налаштування панелі збережуться." },

                // Keybinds
                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.TogglePanelBinding)), "Відкрити або закрити головну панель" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.TogglePanelBinding)),
                    "Клавіша для <відкриття / закриття> панелі кольорів у місті." },
                { m_Settings.GetBindingKeyLocaleID(Mod.kTogglePanelActionName), "Відкрити або закрити панель Hover Colors" },

                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.ToggleHoverHighlightsBinding)), "Показати/приховати підсвічування при наведенні" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.ToggleHoverHighlightsBinding)),
                    "Додаткова клавіша кнопки з оком у заголовку: миттєво перемикає підсвічування й заливку.\n" +
                    "Типово не призначена; виберіть свою клавішу." },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleHighlightsActionName), "Око: перемикання підсвічування" },



                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.ToggleInvisibleNetworksBinding)), "Показати або приховати невидимі мережі" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.ToggleInvisibleNetworksBinding)), "Необов’язкова клавіша для показу або приховування штрихів невидимих мереж. За замовчуванням не призначена." },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleInvisibleNetworksActionName), "Показати або приховати невидимі мережі" },

                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.TogglePresetBinding)), "Перемикати пресети 1+2" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.TogglePresetBinding)),
                    "Клавіша для перемикання між\n" +
                    "<пресетами 1 і 2>."
                },
                { m_Settings.GetBindingKeyLocaleID(Mod.kTogglePresetActionName), "Перемикати пресети 1 і 2" },

                // About name + version
                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.NameText)), "Мод" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.NameText)), string.Empty },

                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.VersionText)), "Версія" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.VersionText)), string.Empty },

                // About Paradox Mods link button
                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.OpenParadox)), "Моди Мочі на Paradox Mods" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.OpenParadox)), "**Відкрити сторінку автора на Paradox Mods.**" },

                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.MochiDedicationText)),
                    "З любов’ю, на згадку про Мочі."
                },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.MochiDedicationText)),
                    "Цей мод присвячено Мочі.\n" +
                    "Цю улюблену собачку взяли в родину, коли їй було 7 років.\n" +
                    "Вона подарувала 13 років любові й радості.\n" +
                    "Без Мочі цього мода не було б."
                },
            };
        }

        public void Unload()
        {
        }
    }
}
