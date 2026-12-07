using MelonLoader;

#if DEBUG
using ModSettings.Options;
using ModSettings.Specs;
#endif

namespace ModSettings;

public class ModSettings : MelonMod
{
    public override void OnInitializeMelon()
    {
#if DEBUG
        RegisterDebugDemoMods();
#endif
    }

#if DEBUG
    private static int _displayResolution;
    private static int _displayMode;
    private static bool _displayFpsLimitOn;
    private static int _displayFpsLimit = 60;
    private static int _displayHudSize;
    private static int _displayHudType;
    private static int _displayUnits;
    private static bool _displayWolfMorale;
    private static int _displaySubtitles;
    private static int _displayLanguage;
    private static int _displayFov = 70;
    private static int _displayFilter;

    private static void RegisterDebugDemoMods()
    {
        SettingsPageSpec vanillaDisplayClone = MakeVanillaDisplayPage();
        SettingsPageSpec vanillaQualityClone = MakeVanillaQualityPage();
        SettingsPageSpec vanillaAdvancedVisualsClone = MakeVanillaAdvancedVisualsPage();

        MenuRegistry.Register(vanillaDisplayClone);
        MenuRegistry.Register(vanillaQualityClone);
        MenuRegistry.Register(vanillaAdvancedVisualsClone);
    }

    private static SettingsPageSpec MakeVanillaDisplayPage()
    {
        return new SettingsPageSpec(
            id: "vanilla_display_clone",
            title: "ЭКРАН",
            items:
            [
                new ChoiceSettingSpec(
                    id: "display_resolution",
                    title: "РАЗРЕШЕНИЕ",
                    choices:
                    [
                        "1920 x 1200",
                        "1920 x 1080",
                        "1680 x 1050",
                        "1600 x 1200",
                        "1600 x 900",
                        "1440 x 900",
                        "1400 x 1050",
                        "1366 x 768",
                        "1360 x 768",
                        "1280 x 1024",
                        "1280 x 960",
                        "1280 x 800",
                        "1280 x 768",
                        "1280 x 720",
                        "1280 x 600",
                        "1152 x 864",
                        "1024 x 768",
                        "800 x 600",
                        "640 x 480",
                    ],
                    get: () => _displayResolution,
                    set: v => _displayResolution = v
                ),
                new ChoiceSettingSpec(
                    id: "display_mode",
                    title: "РЕЖИМ ЭКРАНА",
                    choices:
                    [
                        "Окно без рамки",
                        "Полный экран",
                        "Окно",
                    ],
                    get: () => _displayMode,
                    set: v => _displayMode = v
                ),
                ChoiceSettingSpec.Toggle(
                    id: "display_fps_limit_on",
                    title: "ЛИМИТ ЧАСТОТЫ КАДРОВ",
                    get: () => _displayFpsLimitOn,
                    set: v => _displayFpsLimitOn = v,
                    description: "Включает или отключает лимит частоты кадров."
                ),
                SliderSettingSpec.Int(
                    id: "display_fps_limit",
                    title: "НАСТРОЙКА ЧАСТОТЫ КАДРОВ",
                    min: 30,
                    max: 60,
                    get: () => _displayFpsLimit,
                    set: v => _displayFpsLimit = v,
                    description: "Устанавливает максимальную частоту кадров."
                ),
                new ChoiceSettingSpec(
                    id: "display_hud_size",
                    title: "РАЗМЕР ИНТЕРФЕЙСА",
                    choices:
                    [
                        "Мал.",
                        "Средн.",
                        "Больш.",
                    ],
                    get: () => _displayHudSize,
                    set: v => _displayHudSize = v,
                    description: "Выберите размер индикаторов статуса на экране."
                ),
                new ChoiceSettingSpec(
                    id: "display_hud_type",
                    title: "ОТОБРАЖЕНИЕ ИНТЕРФЕЙСА",
                    choices:
                    [
                        "По ситуации",
                        "Всегда на экране",
                        "Выкл.",
                    ],
                    get: () => _displayHudType,
                    set: v => _displayHudType = v,
                    description: "Отвечает за появление индикаторов статуса на экране. «По ситуации» — отображает только важные индикаторы."
                ),
                new ChoiceSettingSpec(
                    id: "display_units",
                    title: "СИСТЕМА ИЗМЕРЕНИЯ",
                    choices:
                    [
                        "Метрическая",
                        "Британская",
                    ],
                    get: () => _displayUnits,
                    set: v => _displayUnits = v
                ),
                ChoiceSettingSpec.Toggle(
                    id: "display_wolf_morale",
                    title: "ШКАЛА БОЕВОГО ДУХА ЛЕСНЫХ ВОЛКОВ",
                    get: () => _displayWolfMorale,
                    set: v => _displayWolfMorale = v,
                    description: "Включает или отключает отображение шкалы боевого духа лесных волков. Не влияет на поведение лесных волков."
                ),
                new ChoiceSettingSpec(
                    id: "display_subtitles",
                    title: "СУБТИТРЫ",
                    choices:
                    [
                        "Вкл.",
                        "Скрытые субтитры",
                        "Выкл.",
                    ],
                    get: () => _displaySubtitles,
                    set: v => _displaySubtitles = v,
                    description: "Отвечает за появление субтитров. «Вкл.» — Показывает только субтитры диалогов. «Скрытые субтитры» — показывает субтитры диалогов и других звуков."
                ),
                new ChoiceSettingSpec(
                    id: "display_language",
                    title: "ЯЗЫК",
                    choices:
                    [
                        "Русский",
                        "English",
                    ],
                    get: () => _displayLanguage,
                    set: v => _displayLanguage = v
                ),
                SliderSettingSpec.Int(
                    id: "display_fov",
                    title: "ПОЛЕ ЗРЕНИЯ",
                    min: 70,
                    max: 100,
                    get: () => _displayFov,
                    set: v => _displayFov = v,
                    description: "Настройка поля зрения игровой камеры. Чем шире поле зрения, тем больше видит игрок. Снижение этого параметра может помочь игрокам, страдающим от приступов тошноты."
                ),
                new ChoiceSettingSpec(
                    id: "display_filter",
                    title: "ФИЛЬТР ИЗОБРАЖЕНИЯ",
                    choices:
                    [
                        "Ни одного",
                        "Классика",
                        "Нуар",
                    ],
                    get: () => _displayFilter,
                    set: v => _displayFilter = v,
                    description: "Отвечает за активацию фильтров изображения. Доступны монохроматический «Нуар» и «Классика» в стиле ретро."
                )
            ],
            description: "Устанавливайте и меняйте основные настройки графики и разрешения экрана."
        );
    }

    private static SettingsPageSpec MakeVanillaQualityPage()
    {
        return new SettingsPageSpec(
            id: "vanilla_quality_clone",
            title: "КАЧЕСТВО",
            items: [],
            description: "Устанавливайте и меняйте настройки производительности и качества графики."
        );
    }

    private static SettingsPageSpec MakeVanillaAdvancedVisualsPage()
    {
        return new SettingsPageSpec(
            id: "vanilla_advanced_visuals_clone",
            title: "ПРОДВИНУТЫЕ НАСТРОЙКИ",
            items: [],
            description: "Устанавливайте и меняйте продвинутые настройки производительности и качества графики."
        );
    }
#endif
}
