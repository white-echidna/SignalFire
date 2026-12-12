#if DEBUG
using ModOptions.Specs;
#endif

namespace ModOptions;

internal sealed class ModOptions : MelonLoader.MelonMod
{
    public override void OnInitializeMelon()
    {
#if DEBUG
        RegisterDebugOptions();
#endif
    }

#if DEBUG
    static void RegisterDebugOptions()
    {
        OptionsPageSpec vanillaDisplayClone = VanillaDisplayPage.Spec();
        OptionsPageSpec vanillaQualityClone = VanillaQualityPage.Spec();
        OptionsPageSpec vanillaAdvancedVisualsClone = VanillaAdvancedVisualsPage.Spec();

        OptionsRegistry.Register(vanillaDisplayClone);
        OptionsRegistry.Register(vanillaQualityClone);
        OptionsRegistry.Register(vanillaAdvancedVisualsClone);
    }
#endif
}

#if DEBUG

file static class VanillaDisplayPage
{
    private static int _resolution;
    private static int _mode;
    private static bool _fpsLimitOn;
    private static int _fpsLimit = 60;
    private static int _hudSize;
    private static int _hudType;
    private static int _units;
    private static bool _wolfMorale;
    private static int _subtitles;
    private static int _language;
    private static int _fov = 70;
    private static int _filter;

    public static OptionsPageSpec Spec() => new()
    {
        Header = new()
        {
            Id = "vanilla_display_clone",
            Title = "ЭКРАН",
            Description = "Устанавливайте и меняйте основные настройки графики и разрешения экрана.",
        },
        Items = [
            new ComboBoxSpec
            {
                Header = new()
                {
                    Id = "display_resolution",
                    Title = "РАЗРЕШЕНИЕ",
                },
                Binding = new() {
                    Get = () => _resolution,
                    Set = v => _resolution = v,
                },
                Choices = [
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
            },
            new ComboBoxSpec
            {
                Header = new()
                {
                    Id = "display_mode",
                    Title = "РЕЖИМ ЭКРАНА",
                },
                Binding = new()
                {
                    Get= () => _mode,
                    Set= v => _mode = v,
                },
                Choices = [
                    "Окно без рамки",
                    "Полный экран",
                    "Окно",
                ],
            },
            new ToggleSpec
            {
                Header = new()
                {
                    Id = "display_fps_limit_on",
                    Title = "ЛИМИТ ЧАСТОТЫ КАДРОВ",
                    Description = "Включает или отключает лимит частоты кадров.",
                },
                Binding = new()
                {
                    Get = () => _fpsLimitOn,
                    Set = v => _fpsLimitOn = v,
                },
            },
            new IntSliderSpec()
            {
                Header = new()
                {
                    Id = "display_fps_limit",
                    Title = "НАСТРОЙКА ЧАСТОТЫ КАДРОВ",
                    Description = "Устанавливает максимальную частоту кадров.",
                },
                Binding = new()
                {
                    Get = () => _fpsLimit,
                    Set = v => _fpsLimit = v,
                },
                Range = new(min: 30, max: 60),
            },
            new ComboBoxSpec()
            {
                Header = new()
                {
                    Id = "display_hud_size",
                    Title = "РАЗМЕР ИНТЕРФЕЙСА",
                    Description = "Выберите размер индикаторов статуса на экране.",
                },
                Binding = new()
                {
                    Get = () => _hudSize,
                    Set = v => _hudSize = v,
                },
                Choices = [
                    "Мал.",
                    "Средн.",
                    "Больш.",
                ],
            },
            new ComboBoxSpec()
            {
                Header = new()
                {
                    Id = "display_hud_type",
                    Title = "ОТОБРАЖЕНИЕ ИНТЕРФЕЙСА",
                    Description = "Отвечает за появление индикаторов статуса на экране. «По ситуации» — отображает только важные индикаторы.",
                },
                Binding = new()
                {
                    Get = () => _hudType,
                    Set = v => _hudType = v,
                },
                Choices = [
                    "По ситуации",
                    "Всегда на экране",
                    "Выкл.",
                ],
            },
            new ComboBoxSpec()
            {
                Header = new()
                {
                    Id = "display_units",
                    Title = "СИСТЕМА ИЗМЕРЕНИЯ",
                },
                Binding = new()
                {
                    Get = () => _units,
                    Set = v => _units = v,
                },
                Choices = [
                    "Метрическая",
                    "Британская",
                ],
            },
            new ToggleSpec()
            {
                Header = new()
                {
                    Id = "display_wolf_morale",
                    Title = "ШКАЛА БОЕВОГО ДУХА ЛЕСНЫХ ВОЛКОВ",
                    Description = "Включает или отключает отображение шкалы боевого духа лесных волков. Не влияет на поведение лесных волков.",
                },
                Binding = new()
                {
                    Get = () => _wolfMorale,
                    Set = v => _wolfMorale = v,
                },
            },
            new ComboBoxSpec()
            {
                Header = new()
                {
                    Id = "display_subtitles",
                    Title = "СУБТИТРЫ",
                    Description = "Отвечает за появление субтитров. «Вкл.» — Показывает только субтитры диалогов. «Скрытые субтитры» — показывает субтитры диалогов и других звуков.",
                },
                Binding = new()
                {
                    Get = () => _subtitles,
                    Set = v => _subtitles = v,
                },
                Choices = [
                    "Вкл.",
                    "Скрытые субтитры",
                    "Выкл.",
                ],
            },
            new ComboBoxSpec()
            {
                Header = new()
                {
                    Id = "display_language",
                    Title = "ЯЗЫК",
                },
                Binding = new()
                {
                    Get = () => _language,
                    Set = v => _language = v,
                },
                Choices = [
                    "Русский",
                    "English",
                ],
            },
            new IntSliderSpec()
            {
                Header = new()
                {
                    Id = "display_fov",
                    Title = "ПОЛЕ ЗРЕНИЯ",
                    Description = "Настройка поля зрения игровой камеры. Чем шире поле зрения, тем больше видит игрок. Снижение этого параметра может помочь игрокам, страдающим от приступов тошноты.",
                },
                Binding = new()
                {
                    Get = () => _fov,
                    Set = v => _fov = v,
                },
                Range = new( min: 70, max: 100),
            },
            new ComboBoxSpec()
            {
                Header = new()
                {
                    Id = "display_filter",
                    Title = "ФИЛЬТР ИЗОБРАЖЕНИЯ",
                    Description = "Отвечает за активацию фильтров изображения. Доступны монохроматический «Нуар» и «Классика» в стиле ретро.",
                },
                Binding = new()
                {
                    Get = () => _filter,
                    Set = v => _filter = v,
                },
                Choices = [
                    "Ни одного",
                    "Классика",
                    "Нуар",
                ],
            },
        ],
    };
}

file static class VanillaQualityPage
{
    public static OptionsPageSpec Spec() => new()
    {
        Header = new()
        {
            Id = "vanilla_quality_clone",
            Title = "КАЧЕСТВО",
            Description = "Устанавливайте и меняйте настройки производительности и качества графики.",
        },
        Items = [],
    };
}

file static class VanillaAdvancedVisualsPage
{
    public static OptionsPageSpec Spec() => new()
    {
        Header = new()
        {
            Id = "vanilla_advanced_visuals_clone",
            Title = "ПРОДВИНУТЫЕ НАСТРОЙКИ",
            Description = "Устанавливайте и меняйте продвинутые настройки производительности и качества графики.",
        },
        Items = [],
    };
}

#endif
