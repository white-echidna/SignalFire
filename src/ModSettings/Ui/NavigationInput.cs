using UnityEngine;

namespace ModSettings.Ui;

internal readonly record struct NavigationInput(
    int Vertical,
    int Horizontal,
    int ScrollDirection,
    float DeltaTime
);

internal static class NavigationInputReader
{
    public static NavigationInput Read(MonoBehaviour? inputContext, float deadzone)
    {
        if (inputContext == null)
        {
            return default;
        }

        Vector2 nav = Il2Cpp.InputManager.GetMenuNavigationPrimary(inputContext)
                    + Il2Cpp.InputManager.GetMenuNavigationSecondary(inputContext);

        float wheel = Il2Cpp.InputManager.GetAxisScrollWheel(inputContext);

        int vertical = -ReadAxis(nav.y, deadzone);
        int horizontal = ReadAxis(nav.x, deadzone);
        int scrollDirection = wheel < 0f ? 1 : (wheel > 0f ? -1 : 0);

        return new NavigationInput(
            vertical,
            horizontal,
            scrollDirection,
            Time.unscaledDeltaTime
        );
    }

    private static int ReadAxis(float axis, float deadzone) =>
        axis > deadzone ? 1 : (axis < -deadzone ? -1 : 0);
}
