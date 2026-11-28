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
        var networkPage = new Specs.SettingsPageSpec(
            Id: "signalfire_network",
            Title: "СЕТЬ",
            Description: "Настройки IP, порта и UPnP для SignalFire."
        );
        var audioPage = new Specs.SettingsPageSpec(
            Id: "signalfire_audio",
            Title: "ГОЛОСОВОЙ ЧАТ",
            Description: "Микрофон и дистанция слышимости."
        );

        var signalFireRoot = new Specs.MenuPageSpec(
            Id: "signalfire",
            Title: "SIGNALFIRE",
            Description: "Мультиплеерный мод. Содержит подстраницы настроек.",
            Items: new[]
            {
                    new Specs.MenuItemSpec(
                        "sf_net",
                        "СЕТЬ",
                        "Настройки подключения и сервера.",
                        null,
                        TargetPage: networkPage
                    ),
                    new Specs.MenuItemSpec(
                        "sf_audio",
                        "ГОЛОСОВОЙ ЧАТ",
                        "Настройки микрофона и звука.",
                        null,
                        TargetPage: audioPage
                    )
            }
        );
        Options.MenuRegistry.Register(signalFireRoot, version: "v0.1.0");

        for (int i = 1; i <= 8; i++)
        {
            Options.MenuRegistry.Register(
                new Specs.SettingsPageSpec(
                    $"demo_mod_{i}",
                    $"ТЕСТОВЫЙ МОД #{i}",
                    $"Описание для тестового мода #{i}."
                ),
                version: $"v1.{i}"
            );
        }
    }
#endif
}
