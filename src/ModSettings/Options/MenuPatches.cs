using HarmonyLib;
using MelonLoader;

using ModSettings.Ui;

namespace ModSettings.Options;

internal static class MenuPatches
{
    private const string ModsMenuItemId = "ModSettings_ModsRoot";
    private const int ModsMenuItemDataIndex = 0x4D53;

    private const string ModsMenuTitle = "ГРАФИКА";
    private const string ModsMenuDescription = "Settings for installed modifications.";

    private static readonly MelonLogger.Instance Logger = new(nameof(MenuPatches));

    internal static NavigationManager? Navigation { get; private set; }
    internal static Theme? CurrentTheme { get; private set; }

    private static void InitializeNavigation(Il2Cpp.Panel_OptionsMenu options)
    {
        Navigation?.Clear();
        CurrentTheme = ThemeReader.Read(options);
        Navigation = new NavigationManager(options, CurrentTheme);
        Logger.Msg("NavigationManager initialized.");
    }

    private static void EnsureModsMenuItem(Il2Cpp.Panel_OptionsMenu options)
    {
        if (Navigation == null || CurrentTheme == null)
        {
            return;
        }

        if (!MenuRegistry.HasEntries())
        {
            return;
        }

        Il2Cpp.BasicMenu? menu = options.m_BasicMenu;
        if (menu == null || menu.HasActiveItemByID(ModsMenuItemId))
        {
            return;
        }

        if (menu.GetItemCount() >= Il2Cpp.BasicMenu.m_MaxMenuItems)
        {
            menu.m_CanScroll = true;
        }

        menu.AddItem(
            ModsMenuItemId,
            ModsMenuItemDataIndex,
            menu.GetItemCount(),
            ModsMenuTitle,
            ModsMenuDescription,
            null,
            new Action(() =>
            {
                Il2Cpp.GameAudioManager.PlayGUIButtonClick();
                Navigation.OpenModsRoot();
            }),
            CurrentTheme.BasicMenu.Colors.Normal,
            CurrentTheme.BasicMenu.Colors.Selected
        );

        menu.Refresh();
        menu.RefreshScrollbarSettings();
    }

    [HarmonyPatch(typeof(Il2Cpp.Panel_OptionsMenu), nameof(Il2Cpp.Panel_OptionsMenu.Initialize))]
    private static class PatchInitialize
    {
        private static void Postfix(Il2Cpp.Panel_OptionsMenu __instance)
        {
            InitializeNavigation(__instance);
            EnsureModsMenuItem(__instance);
        }
    }

    [HarmonyPatch(typeof(Il2Cpp.Panel_OptionsMenu), nameof(Il2Cpp.Panel_OptionsMenu.ConfigureMenu))]
    private static class PatchConfigureMenu
    {
        private static void Postfix(Il2Cpp.Panel_OptionsMenu __instance)
        {
            EnsureModsMenuItem(__instance);
        }
    }

    [HarmonyPatch(typeof(Il2Cpp.Panel_OptionsMenu), nameof(Il2Cpp.Panel_OptionsMenu.Update))]
    private static class PatchUpdate
    {
        private static void Postfix()
        {
            var nav = Navigation;
            if (nav != null && nav.HasActivePage)
            {
                nav.OnUpdate();
            }
        }
    }

    [HarmonyPatch(typeof(Il2Cpp.Panel_OptionsMenu), nameof(Il2Cpp.Panel_OptionsMenu.OnCancel))]
    private static class PatchOnCancel
    {
        private static bool Prefix()
        {
            if (Navigation != null && Navigation.TryPop())
            {
                return false;
            }
            return true;
        }
    }

    [HarmonyPatch(typeof(Il2Cpp.Panel_OptionsMenu), nameof(Il2Cpp.Panel_OptionsMenu.OnConfirmSettings))]
    private static class PatchOnConfirmSettings
    {
        private static bool Prefix()
        {
            if (Navigation != null && Navigation.TryConfirm())
            {
                return false;
            }
            return true;
        }
    }

    [HarmonyPatch(typeof(Il2Cpp.Panel_OptionsMenu), nameof(Il2Cpp.Panel_OptionsMenu.MainMenuTabOnEnable))]
    private static class PatchMainMenuTabOnEnable
    {
        private static void Prefix()
        {
            Navigation?.Clear();
        }
    }

    [HarmonyPatch(typeof(Il2Cpp.Panel_OptionsMenu), nameof(Il2Cpp.Panel_OptionsMenu.Enable), new[] { typeof(bool) })]
    private static class PatchEnable
    {
        private static void Prefix(bool enable)
        {
            if (!enable)
            {
                Navigation?.Clear();
            }
        }
    }
}
