using MelonLoader;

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
    private static void RegisterDebugDemoMods()
    {
        var vanillaDisplayClone = MakeVanillaDisplayPage();
        var vanillaQualityClone = MakeVanillaQualityPage();
        var vanillaAdvancedVisualsClone = MakeVinillaAdvancedVisualsPage();

        Options.MenuRegistry.Register(vanillaDisplayClone);
        Options.MenuRegistry.Register(vanillaQualityClone);
        Options.MenuRegistry.Register(vanillaAdvancedVisualsClone);
    }

    private static int _displayResolution;
    private static int _displayMode;
    private static bool _displayFpsLimitOn;
    private static int _displayFpsLimit;
    private static int _displayHudSize;
    private static int _displayHudType;
    private static int _displayUnits;
    private static bool _displayWolfMorale;
    private static int _displaySubtitles;
    private static int _displayLanguage;
    private static int _displayFov;
    private static int _displayFilter;

    private static Specs.SettingsPageSpec MakeVanillaDisplayPage()
    {
        return new Specs.SettingsPageSpec(
            Id: "vanilla_display_clone",
            Title: "ЭКРАН",
            Description: "Устанавливайте и меняйте основные настройки графики и разрешения экрана.",
            Items:
            [
                new Specs.ChoiceSettingSpec(
                    Id: "display_resolution",
                    Title: "РАЗРЕШЕНИЕ",
                    Choices: [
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
                    Get: () => _displayResolution,
                    Set: v => _displayResolution = v,
                    Description: ""
                ),
                new Specs.ChoiceSettingSpec(
                    Id: "display_mode",
                    Title: "РЕЖИМ ЭКРАНА",
                    Choices: [
                        "Окно без рамки",
                        "Полный экран",
                        "Окно",
                    ],
                    Get: () => _displayMode,
                    Set: v => _displayMode = v,
                    Description: ""
                ),
                Specs.ChoiceSettingSpec.Toggle(
                    Id: "display_fps_limit_on",
                    Title: "ЛИМИТ ЧАСТОТЫ КАДРОВ",
                    Get: () => _displayFpsLimitOn,
                    Set: v => _displayFpsLimitOn = v,
                    Description: "Включает или отключает лимит частоты кадров."
                ),
                Specs.SliderSettingSpec.Int(
                    Id: "display_fps_limit",
                    Title: "НАСТРОЙКА ЧАСТОТЫ КАДРОВ",
                    Min: 30,
                    Max: 60,
                    Get: () => _displayFpsLimit,
                    Set: v => _displayFpsLimit = v,
                    Description: "Устанавливает максимальную частоту кадров."
                ),
                new Specs.ChoiceSettingSpec(
                    Id: "display_hud_size",
                    Title: "РАЗМЕР ИНТЕРФЕЙСА",
                    Choices: [
                        "Мал.",
                        "Средн.",
                        "Больш.",
                    ],
                    Get: () => _displayHudSize,
                    Set: v => _displayHudSize = v,
                    Description: "Выберите размер индикаторов статуса на экране."
                ),
                new Specs.ChoiceSettingSpec(
                    Id: "display_hud_type",
                    Title: "ОТОБРАЖЕНИЕ ИНТЕРФЕЙСА",
                    Choices: [
                        "По ситуации",
                        "Всегда на экране",
                        "Выкл.",
                    ],
                    Get: () => _displayHudType,
                    Set: v => _displayHudType = v,
                    Description: "Отвечает за появление индикаторов статуса на экране. «По ситуации» — отображает только важные индикаторы."
                ),
                new Specs.ChoiceSettingSpec(
                    Id: "display_units",
                    Title: "СИСТЕМА ИЗМЕРЕНИЯ",
                    Choices: [
                        "Метрическая",
                        "Британская",
                    ],
                    Get: () => _displayUnits,
                    Set: v => _displayUnits = v,
                    Description: ""
                ),
                Specs.ChoiceSettingSpec.Toggle(
                    Id: "display_wolf_morale",
                    Title: "ШКАЛА БОЕВОГО ДУХА ЛЕСНЫХ ВОЛКОВ",
                    Get: () => _displayWolfMorale,
                    Set: v => _displayWolfMorale = v,
                    Description: "Включает или отключает отображение шкалы боевого духа лесных волков. Не влияет на поведение лесных волков."
                ),
                new Specs.ChoiceSettingSpec(
                    Id: "display_subtitles",
                    Title: "СУБТИТРЫ",
                    Choices: [
                        "Вкл.",
                        "Скрытые субтитры",
                        "Выкл.",
                    ],
                    Get: () => _displaySubtitles,
                    Set: v => _displaySubtitles = v,
                    Description: "Отвечает за появление субтитров. «Вкл.» — Показывает только субтитры диалогов. «Скрытые субтитры» — показывает субтитры диалогов и других звуков."
                ),
                new Specs.ChoiceSettingSpec(
                    Id: "display_language",
                    Title: "ЯЗЫК",
                    Choices: [
                        "Русский",
                        "English",
                    ],
                    Get: () => _displayLanguage,
                    Set: v => _displayLanguage = v,
                    Description: ""
                ),
                Specs.SliderSettingSpec.Int(
                    Id: "display_fov",
                    Title: "ПОЛЕ ЗРЕНИЯ",
                    Min: 70,
                    Max: 100,
                    Get: () => _displayFov,
                    Set: v => _displayFov = v,
                    Description: "Настройка поля зрения игровой камеры. Чем шире поле зрения, тем больше видит игрок. Снижение этого параметра может помочь игрокам, страдающим от приступов тошноты."
                ),
                new Specs.ChoiceSettingSpec(
                    Id: "display_filter",
                    Title: "ФИЛЬТР ИЗОБРАЖЕНИЯ",
                    Choices: [
                        "Ни одного",
                        "Классика",
                        "Нуар",
                    ],
                    Get: () => _displayFilter,
                    Set: v => _displayFilter = v,
                    Description: "Отвечает за активацию фильтров изображения. Доступны монохроматический «Нуар» и «Классика» в стиле ретро."
                )
            ]
        );
    }

    private static Specs.SettingsPageSpec MakeVanillaQualityPage()
    {
        return new Specs.SettingsPageSpec(
            Id: "vanilla_quality_clone",
            Title: "КАЧЕСТВО",
            Description: "Устанавливайте и меняйте настройки производительности и качества графики.",
            Items: []
        );
    }

    private static Specs.SettingsPageSpec MakeVinillaAdvancedVisualsPage()
    {
        return new Specs.SettingsPageSpec(
            Id: "vanilla_advanced_visuals_clone",
            Title: "ПРОДВИНУТЫЕ НАСТРОЙКИ",
            Description: "Устанавливайте и меняйте продвинутые настройки производительности и качества графики.",
            Items: []
        );
    }
#endif
}
