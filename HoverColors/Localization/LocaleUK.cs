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
                    "Тимчасові кольори контуру при використанні бульдозера або дорожніх інструментів.\n" +
                    "\n" +
                    "**1. Рекомендовано:** жовтий колір попередження для бульдозера. Для доріг і стежок — менш яскраві сині контури нових ділянок і наявних сегментів під інструментом. Звичайне наведення на дорогу зберігає ваш колір контуру.\n" +
                    "**2. Кольори гри:** повертає типовий синій для бульдозера й дорожніх інструментів.\n" +
                    "**3. Мій колір:** використовує ваш колір усюди.\n" +
                    "\n" +
                    "Допомагає, якщо власний колір погано видно під час знесення.\n" +
                    "Заливка й окрема напрямна нової дороги залежать від кольору попереднього перегляду в розділі «Напрямні».\n" +
                    "Ваш збережений колір не змінюється."
                },
                { m_Settings.GetToolColorModeLocaleID("Recommended"), "1. Рекомендовано" },
                { m_Settings.GetToolColorModeLocaleID("Vanilla"), "2. Кольори гри" },
                { m_Settings.GetToolColorModeLocaleID("Custom"), "3. Мій колір" },

                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.UseOverlapWarningColor)), "▪ Контур об’єктів, що перекриваються" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.UseOverlapWarningColor)),
                    "<Рекомендовано увімкнути>\n" +
                    "Зберігає червоно-рожевий контур гри, коли розміщення об’єкта чи мережі заблоковано через перекриття.\n" +
                    "Межі зон, як-от радіус ферми спеціалізованої промисловості, не змінюються.\n" +
                    "\n" +
                    "Працює з усіма режимами «Бульдозер + дороги» і не змінює збережений колір."
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.UseCustomColorsForNetLanes)), "▪ Власні кольори для NetLane" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.UseCustomColorsForNetLanes)),
                    "<Рекомендовано увімкнути>\n" +
                    "Використовує колір і непрозорість HC для огорож, живоплотів, розмітки та інших деталей NetLane.\n" +
                    "\n" +
                    "- Звичайні дороги враховують режим «Бульдозер + дороги».\n" +
                    "- Вимкніть, щоб повернути синій контур гри для цих інструментів.\n" +
                    "- Колір помилки перекриття має пріоритет, якщо його увімкнено (червоно-рожевий)."
                },

                // Panel style

                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.PanelStyle)), "▪ Темна або скляна панель" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.PanelStyle)),
                    "**Темна (як у грі)** — стандартне тло панелі.\n" +
                    "- Відповідає класичному або сучасному стилю інтерфейсу.\n" +
                    "- Враховує непрозорість інтерфейсу гри.\n" +
                    "\n" +
                    "**Скляна (власна)** — світліше тло Hover Colors.\n" +
                    "- Місто трохи видно навіть при 100%.\n" +
                    "- Доступний повзунок непрозорості панелі.\n" +
                    "\n" +
                    "Змінюється лише тло панелі мода, а не інтерфейс гри.\n" +
                    "\n" +
                    "Порада: гра розмиває тло панелей для кращої читабельності. Прозорість інтерфейсу 0% вимикає це розмиття для всіх панелей; від 1% воно зберігається."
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
                    "<Рекомендовано увімкнути>\n" +
                    "Короткі підказки при наведенні на кнопки Hover Colors.\n" +
                    "Увімкнути знову можна кнопкою (i) у заголовку панелі або тут.\n" +
                    "Вимкнути підказки можна лише в цих налаштуваннях."
                },


                // Reset buttons
                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.ResetModDefaults)), "Скинути до налаштувань мода" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.ResetModDefaults)),
                    "Відновлює початкові налаштування Hover Colors, зокрема спільні кольори районів та ввімкнене масштабування із зумом.\n" +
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

                { m_Settings.GetOptionLabelLocaleID(nameof(HoverColorsSettings.ToggleHoverHighlightsBinding)), "Швидке перемикання підсвічування" },
                { m_Settings.GetOptionDescLocaleID(nameof(HoverColorsSettings.ToggleHoverHighlightsBinding)),
                    "Додаткова клавіша для кнопки з оком у заголовку: миттєво вмикає або вимикає підсвічування й заливку.\n" +
                    "Типово не призначена, щоб уникнути конфліктів." },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleHighlightsActionName), "Швидке перемикання підсвічування" },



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
