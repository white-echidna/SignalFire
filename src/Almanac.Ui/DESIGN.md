# ADR-0001: Mountable Retained Element Tree for Almanac.Ui

* **Status:** Accepted
* **Date:** 2026-12-09
* **Scope:** `Almanac.Ui`, `ModOptions`, `SignalFire.Client`

---

## 1. Context and Problem Statement

`Almanac.Ui` is a native UI framework for *The Long Dark* (Unity IL2CPP / `.NET 6.0` via MelonLoader). The game's interface is built on **NGUI** (`UIPanel`, `UIWidget`, `UILabel`, `UISprite`, `UIButton`, `UISlider`, `UIRect`), designed to be authored in the Unity Editor rather than programmatically from C#.

`Almanac.Ui` must support the following feature set across downstream mods (`ModOptions`, `SignalFire`, and third-party mods):

1. **Main Menu management** — adding custom pages and entries to `Panel_MainMenu`.
2. **Options Menu integration** — building option pages and settings controls inside `Panel_OptionsMenu`.
3. **Fine-grained dynamic updates** — adding/removing list items, toggling visibility/interactivity, and updating text/state at runtime with minimal UI reconstruction.
4. **Persistence across scene transitions** — preserving Main Menu UI structure and dynamic state across `InterfaceManager.UnloadMainMenuPanels()` (entering gameplay) and subsequent Main Menu reloads (returning from gameplay).
5. **Live localization** — updating all displayed strings and dependent layouts (e.g., `Breadcrumbs`) when the player switches the in-game language.
6. **Multi-monitor and resolution adaptation** — re-anchoring and resizing UI containers when display resolution or aspect ratio changes.
7. **Modal popups** — triggering native confirmation and rename/text-input dialogs (`Panel_Confirmation`).
8. **Inventory extensions** — adding and modifying sections inside `Panel_Inventory` *(detailed host design deferred to a dedicated follow-up ADR after dump analysis)*.
9. **In-game HUD extensions** — adding and controlling HUD widgets inside `Panel_HUD`, including high-frequency (up to 60 FPS) updates *(detailed host design deferred to a dedicated follow-up ADR)*.

### Core Technical Constraints

* **Startup timing gap:** Mods register UI during `OnInitializeMelon()`, before Unity instantiates game panels and before `ThemeReader` can extract fonts, atlases, and prefabs.
* **Engine-owned `GameObject` lifetimes & IL2CPP pitfalls:**
  * `InterfaceManager` dynamically loads and destroys panels (e.g., `UnloadMainMenuPanels()`), turning Unity references into destroyed native objects (*Fake Null* in IL2CPP) and altering `UnityEngine.Object.Equals` behavior (breaking default `Dictionary`/`HashSet` lookups if Unity objects are used as keys).
  * Unity `OnDestroy()` order across child hierarchies is non-deterministic; inactive `GameObject`s that were never activated **never invoke `Awake()`, `Start()`, or `OnDestroy()`**.
  * In IL2CPP, Harmony patching a virtual base method (`Panel_AutoReferenced.OnDestroy`) misses subclasses declaring `override void OnDestroy()`.
  * `Il2CppInterop` pins managed delegates passed to `EventDelegate` via native `GCHandle`s until explicitly cleared.
  * `InterfaceManager.LoadReplacementAtlases` swaps `.replacement` on Reference `UIAtlas` assets when Texture Quality changes, and Addressables/asset unloads can invalidate transient panel textures.
* **Virtualized native TLD systems:** Core TLD menus (`BasicMenu`, `ButtonLegendContainer`, `Panel_Inventory`'s `GridUI`) project logical models onto pooled views rather than owning a persistent `GameObject` per item.
* **Existing NGUI batching & frame execution order:** NGUI tracks visual dirty flags internally (`UILabel.mShouldBeProcessed`, `UIPanel.mRebuild`) and flushes geometry inside `UIPanel.LateUpdate()`. `MelonMod.OnLateUpdate()` executes **after** all `MonoBehaviour.LateUpdate()` methods. Modifying *any* widget inside a `UIPanel` (including its `localPosition` or `fillAmount`) rebuilds the vertex buffer of the entire `UIPanel`.
* **Optimization goal:** Minimize **total codebase size and maintenance overhead** across all 9 requirements while enforcing clean SRP along TLD's real axes of change and preserving smooth 60 FPS HUD performance.

---

## 2. Decision

Adopt a **Mountable Retained Element Tree** paired with **Pure C# Models & Layout Calculators**, **Host-Projected Virtualized Entries**, a **Central `UiRuntime` Coordinator**, and **Thin `PanelHost` Adapters**.

### 2.1. Pragmatic SRP Rationale

We separate the **real axes of change** in *The Long Dark* (Domain Logic, Layout Math, TLD Asset/Prefab Extraction, UI Projection, Global Runtime Coordination, Settings Transactions, and Panel Harmony Integration). We intentionally keep simple retained visual fields (`LocText`, `IsVisible`) alongside their NGUI projection inside `Element` subclasses rather than splitting every widget into parallel `*Node` + `*NguiView` trees, because **NGUI is the sole permanent rendering backend** of *The Long Dark*; abstracting away NGUI behind a dual-tree DOM would be Speculative Generality that doubles class count without real benefit.

### 2.2. Two Distinct UI Primitive Categories

To support both custom NGUI subtrees and TLD's native pooled systems without fake proxy `GameObject`s, `Almanac.Ui` defines two primitive categories:

1. **Subtree-Owning Elements (`Element` / `ContainerElement`):**
   * Directly own an NGUI `GameObject` subtree while `Mounted` (`Root != null`).
   * Used for custom panels, tabs, `OptionList`, `OptionRow`, `ComboBox`, `Slider`, `Toggle`, `ScrollView`, `Breadcrumbs`, `Label`, `Sprite`, `StatusBar`, and HUD containers.
2. **Host-Projected / Virtualized Entries (Pure C# Descriptors):**
   * Do **not** own a `GameObject`. Projected by a `PanelHost` or adapter into TLD's native pooled systems:
     * **`MenuEntry`** $\rightarrow$ projected into `BasicMenu`'s 8-slot pool (`m_MaxMenuItems = 8`):
       * Because `BasicMenu.BasicMenuItemModel` declares `m_LabelText`, `m_DescriptionText`, `m_SecondaryText`, and `m_Action` as **`readonly`** (while only boolean flags such as `m_Selectable` and `m_IsLocked` are mutable), text/structure updates require re-projection.
       * **Vanilla vs. Mod-Owned Projection Rule:** On **vanilla panels** (`Panel_MainMenu`, `Panel_OptionsMenu`), hosts MUST trigger re-projection through the panel's own `ConfigureMenu()` and inject mod entries via a `Postfix` (preserving vanilla items and compatibility with other mods' Harmony patches). Direct `basicMenu.Reset()` is permitted **only** on mod-owned `BasicMenu` instances.
       * **Scroll Activation (`m_CanScroll`):** Whenever projection brings `basicMenu.GetItemCount() > BasicMenu.m_MaxMenuItems` (8), the host MUST explicitly set `basicMenu.m_CanScroll = true` and verify `m_Scrollbar` availability before calling `RefreshScrollbarSettings()`, as vanilla menus with $\le 8$ items often disable scrolling by default.
       * **Identity, Safe `m_Value`, and `OnSelectionUpdate` Guard:** Framework items are identified primarily by namespaced `m_Id` (`"almanac:..."` / `"modoptions:..."`) and use a far-offset reserved `m_Value` range (e.g., `-100_000 - seq`, avoiding small values like `-1`, `0`, `1` that could collide with vanilla enums or other mods). On vanilla panels whose `OnSelectionUpdate` indexes into vanilla arrays by `value` or `itemIndex`, the host MUST intercept `OnSelectionUpdate` for framework-namespaced `id`s to prevent `ArgumentOutOfRangeException`.
       * **Selection & Scroll Restoration Sequence:** Re-projection MUST:
         1. Capture `selectedId = basicMenu.GetSelectedItemId()`, `previousIndex = basicMenu.GetSelectedItemIndex()`, and `previousScrollOffset = basicMenu.m_MenuScrollOffset`.
         2. Re-project items (`ConfigureMenu()` on vanilla panels, or `Reset()` + `AddItem()` on mod-owned menus).
         3. If `count > 0`: resolve `targetIndex = basicMenu.GetSelectedItemIndexFromId(selectedId)`; if `targetIndex < 0` (removed entry), find the nearest selectable valid index around `Math.Clamp(previousIndex, 0, count - 1)` skipping `m_Selectable == false` / `LineBreak` entries. Restore clamped `m_MenuScrollOffset = Math.Clamp(previousScrollOffset, 0, Math.Max(0, count - BasicMenu.m_MaxMenuItems))` and apply `basicMenu.SetItemSelected(targetIndex)` in the verified order (see Section 6 Verification Gates).
         4. Call `basicMenu.Refresh()` and `basicMenu.RefreshScrollbarSettings()` **after** restoring both offset and selection so the 8 pooled views and scrollbar reflect the restored state immediately.
       * Interactivity-only changes update in place via `basicMenu.SetItemSelectable(...)`.
     * **`FooterAction`** $\rightarrow$ projected to **mouse footer buttons** (controlling existing pre-awakened `GenericButtonMouseSpawner` instances for vanilla shared buttons like `Confirm`/`Back`, and instantiating raw `GenericButtonMouseSpawner.m_Prefab` via `NguiWidgetFactory` without a live spawner component for custom mod footer buttons) and simultaneously to **`ButtonLegendContainer`** (gamepad).
     * *Future host-projected descriptors (e.g., for `Panel_Inventory`) will be specified in dedicated follow-up ADRs after analyzing their class dumps.*

### 2.3. Lifecycle Model: `Unmounted` $\leftrightarrow$ `Mounted`

Every subtree-owning `Element` separates C# lifetime from Unity/NGUI lifetime:

```text
  new Element(...)
         │
         ▼
┌───────────────────────────────┐     Mount(parent, MountContext)     ┌─────────────────────────────────┐
│     UNMOUNTED (Root == null)  │ ──────────────────────────────────► │    MOUNTED (Root != null)       │
│                               │                                     │                                 │
│ • Pure C# object in RAM       │                                     │ • Live NGUI GameObjects exist   │
│ • Safe in OnInitializeMelon() │                                     │ • Caches MountContext           │
│ • Holds state, models, child  │                                     │ • Equality/epsilon-guarded      │
│   list, external callbacks    │ ◄────────────────────────────────── │   setters push directly to NGUI │
└───────────────────────────────┘   Unmount(bool parentDestroying)    └─────────────────────────────────┘
                                 (NGUI refs detached/cleared; C# state,
                                  children & mod callbacks survive)
```

### 2.4. Slim Base `Element`, `ContainerElement`, and Capability Interfaces

To keep `Element` lean and compliant with SRP and ISP:

* **`Element` (minimal base):** Owns only `Mount(GameObject parent, MountContext context)`, `Unmount(bool parentDestroying = false)`, `Dispose()`, `Root`, `Parent`, `IsMounted`, `IsDisposed`, `IsVisible`, and cached `MountContext` (valid only while mounted).
* **`ContainerElement : Element`:** Owns the child collection (`AddChild`, `InsertChild`, `RemoveChild`, `ClearChildren`), recursive mounting/unmounting, and **`protected virtual GameObject? ChildrenHost => Root;`**.
  * Separating `Root` from `ChildrenHost` supports composite tabs (where `Root` holds backgrounds/breadcrumbs and children mount into a content holder) and clipped `ScrollView`s (where `Root` is the clipping `UIPanel` and children mount into `ContentRoot`).
  * Calling `AddChild` while `IsMounted` immediately mounts the child into `ChildrenHost` using the cached `MountContext`.
* **Capability Interfaces (opt-in):**
  * `ILocalizable` — `void OnLocaleChanged()` (elements displaying `LocText`).
  * `IViewportAware` — `void OnViewportChanged()` (elements requiring responsive calculations beyond NGUI anchors).
  * `ILayoutContainer` — `void InvalidateLayout()` / `void FlushLayout()` (containers queued in `UiRuntime.DirtyLayoutQueue`).
  * `IFocusable` — focus acquisition, directional navigation, and `OnCancel()`.

### 2.5. Input, Focus, Navigation, and Footer Contract

* **Deterministic Panel-Driven Ticking & Single-Source Action Dispatch (No `Update()` Race / No Double `Esc`):**
  * For integrated vanilla panels (`OptionsMenuHost`, `MainMenuHost`), active-branch ticking and action interception MUST be driven deterministically by **Harmony patches on the host panel itself**, never by an independent `MonoBehaviour.Update()` racing against the panel's own input polling:
    * **`Prefix` on `Panel_OptionsMenu.Update()`** (guarded by `IsEnabled()`, blocking overlays, and input cooldown): drives **only** directional navigation (`Up`/`Down`/`Left`/`Right`), mouse hover, scrolling, and custom mod `FooterAction` bindings *before* vanilla `UpdateButtonLegend()` runs in that same frame (preventing 1-frame footer flicker).
    * **No Duplicate `Cancel`/`Confirm` Polling:** `Tick()` on vanilla-hosted pages MUST **not** poll `GetEscapePressed()` or `Confirm` directly; those actions arrive **exactly once** via the panel's own `OnCancel` and `OnConfirmSettings` `Prefix` hooks (also subject to the 1-frame overlay cooldown).
    * **`Prefix` on `OnCancel`, `OnConfirmSettings`, `OnOptionsClicked`, `MainMenuTabOnEnable`, `UpdateButtonLegend`:** handles mod page exit, confirmation, header clicks, and footer synchronization without triggering vanilla `ApplyAllOptions()` on mod pages.
    * **`Prefix` on `Panel_OptionsMenu.Enable(bool enable)`:** handles forced panel closes (`QuitCurrentScreens()`, `CloseOverlaysDueToSceneLoad()`, `CloseSelf()`) that bypass `OnCancel()`, unwinding the navigation stack, advancing the visibility/session epoch, and reverting uncommitted `SettingsSession` state on `Enable(false)`.
  * **`Panel_OptionsMenu.m_Tabs` Hygiene:** Whenever a mod tab registered in `panel.m_Tabs` is unmounted (`parentDestroying == false`) or disposed, `OptionsMenuHost` MUST remove its `Root` from `panel.m_Tabs` *before* destroying the `GameObject`, preventing Fake-Null `NullReferenceException`s inside vanilla `SetAllTabsActive()`.
  * **`m_SettingsNeedConfirmation` Ownership:** While a mod options page is active, `OptionsMenuHost` synchronizes `panel.m_SettingsNeedConfirmation = session.IsDirty`, intercepts `OnConfirmSettings()` via `Prefix` returning `false` (committing only the mod's `SettingsSession`, never invoking vanilla `ApplyAllOptions()`), and resets `m_SettingsNeedConfirmation = false` upon leaving mod pages.
* **1-Frame Input Cooldown (No Same-Frame Double-`Esc`):**
  * Mirroring vanilla `Panel_OptionsMenu`'s frame counters (`m_NumFramesInOptions`, `m_FrameLastPopupClick`), whenever a blocking overlay (`Panel_Confirmation`, `uConsole`) transitions from active $\rightarrow$ inactive, OR whenever the active page changes, the host sets `_suppressInputUntilFrame = Time.frameCount + 1` and suppresses `Cancel`/`Confirm`/navigation input until the following frame.
* **Hybrid Mouse + Gamepad Navigation:** Driven by `SelectionModel` + `InputRepeater` using TLD's `InputManager` / `Utils.GetMenuMovement*` and `UICamera.hoveredObject`.
* **Asynchronous Exit & `Cancel` Bubbling Chain:**
  * Covers **both** `Esc` / Gamepad `B` (`OnCancel()`) **and** clicking the breadcrumb root header (`m_MainMenuItem_OptionsHeader` $\rightarrow$ `Panel_OptionsMenu.OnOptionsClicked()`):
    1. Active modal popup (`Panel_Confirmation`).
    2. Active capturing control (e.g., key rebinding).
    3. Active page view: if `SettingsSession.IsDirty == true`, **synchronously consumes** the exit event, opens `Panel_Confirmation` via `Popups`, and supplies an **asynchronous continuation** (`onResolved`) that either commits/reverts and then executes step 4 (`TryPop()` or full unwind for `OnOptionsClicked()`).
    4. Navigation stack `TryPop()` (or full unwind on `OnOptionsClicked()`).
    5. Underlying TLD host (`Panel_OptionsMenu.OnCancel()` / `OnOptionsClicked()`).
* **Unified Footer Actions (`FooterAction`) & Vanilla Button Coordination:**
  * Active pages declare abstract footer actions (`Action`, `LocText`, `Priority`, `OnInvoke`). The host projects them to mouse buttons (`Utils.IsMouseActive()`) and `ButtonLegendContainer` (`Utils.IsGamepadActive()`).
  * On panels with shared vanilla footer buttons (`Panel_OptionsMenu.m_ConfirmButton` and `m_BackButton`, already awakened at boot), `OptionsMenuHost` coordinates ownership via their existing `GenericButtonMouseSpawner` (mapping standard `Confirm`/`Back` onto them or hiding them on mod pages) inside `UpdateButtonLegend`, while any extra mod-defined footer buttons are instantiated from raw `GenericButtonMouseSpawner.m_Prefab` via `NguiWidgetFactory` without live spawner components.

### 2.6. Two-Phase Layout, Invalidation Propagation, Activation Triggers, Geometry, and Depth

* **Pure Layout Math (`Almanac.Ui.Layout`):** Pure C# calculators (`VerticalStackLayout`, `HorizontalFlowLayout`, `ScrollWindowModel`) compute row offsets, visible windows, and normalized scrollbar positions with zero Unity dependencies (100% unit-testable via `dotnet test`).
* **Parent Layout Invalidation Propagation:**
  * Any mutation affecting a child's visibility, geometry, or membership (`Element.IsVisible`, multi-line `Label.Text` change, `ContainerElement.AddChild`/`RemoveChild`) MUST notify its parent: `if (Parent is ILayoutContainer container) container.InvalidateLayout();`, enqueueing the parent into `UiRuntime.DirtyLayoutQueue`.
* **Two-Phase Layout & Re-Entrancy-Safe `DirtyLayoutQueue`:**
  * **Two-Phase Pass for Responsive Changes:** On viewport/locale changes, constraints propagate **top-down first** (walking mounted `UIRect` anchors top-down via `ResetAndUpdateAnchors()`, then `OnViewportChanged()` / `OnLocaleChanged()`, updating parent widths and re-wrapping text via `ProcessText()`), followed by draining `DirtyLayoutQueue` **bottom-up by tree depth** (deepest children before parents, bounded to max 3 passes if a child dirties its parent).
  * **Re-Entrancy, Mount Guard, & Oscillation Diagnostics:** On each pass, `DirtyLayoutQueue` drains pending items into a scratch buffer before iterating (preventing `InvalidOperationException` on re-entrant enqueueing) and skips any item where `!element.IsMounted`. If the queue remains non-empty after the 3-pass bound, `UiRuntime` MUST log a diagnostic warning (`MelonLogger.Warning`, error in `#if DEBUG`) identifying the oscillating container(s) rather than silently swallowing layout cycles.
  * `DirtyLayoutQueue` flushes **synchronously** at the end of `Mount()`, `NotifyLocaleChanged()`, and `NotifyViewportChanged()`, and once per frame during host `Update()`.
* **Strict Event Timing, Activation Relays, & Draw-Call Flush Rules:**
  * **Locale Switching (#5):** `UiRuntime.NotifyLocaleChanged()` MUST run **strictly after** `UIRoot.Broadcast("OnLocalize")` finishes (e.g., Harmony Postfix on language change), guaranteeing vanilla labels (`m_MainMenuItem_OptionsHeader`) already reflect the new language width before `Breadcrumbs` re-measures.
  * **Asynchronous Resolution Switching (#6) & `MelonMod.OnLateUpdate()` Order:** Because `Screen.SetResolution()` applies asynchronously and `UIRoot`/`UIRect` update during Unity's `Update()`, `UiRuntime` detects stabilized `(Screen.width, Screen.height, UIRoot.activeHeight)` changes in `OnLateUpdate()`, performs top-down `UIRect.ResetAndUpdateAnchors()` across active subtrees, and runs the Top-Down `OnViewportChanged()` $\rightarrow$ Bottom-Up `DirtyLayoutQueue.Flush()` pass. Because `MelonMod.OnLateUpdate()` runs **after** `UIPanel.LateUpdate()`, `UiRuntime` MUST invoke **`NGUITools.ImmediatelyCreateDrawCalls(hostRoot)`** at the end of any `OnLateUpdate()` flush so updated meshes render in the same frame without 1-frame lag.
  * **Inactive Mounted Subtrees & Activation Triggers:** Locale and viewport invalidations targeting inactive mounted subtrees (`!Root.activeInHierarchy`) are deferred via pending flags (`_pendingLocaleRefresh` / `_pendingViewportRefresh`) and flushed via three ordered triggers:
    1. **Vanilla Panels (`Panel_MainMenu`, `Panel_OptionsMenu`, etc.):** Primary trigger is a **Harmony `Postfix` on `Panel_*.Enable(true)`**, which is guaranteed to execute *after* all child `UILocalize.OnEnable()` callbacks in the panel hierarchy (preventing `Breadcrumbs` from measuring stale vanilla header text).
    2. **Nested Mod Subtrees/Tabs Activated Independently:** A lightweight `ActivationRelay : MonoBehaviour` (implementing `OnEnable()`) attached to the subtree root. `ActivationRelay` MUST be registered via `ClassInjector.RegisterTypeInIl2Cpp<ActivationRelay>()` with an `(IntPtr)` constructor, and MUST clear its C# host/callback reference in `Unmount()` and `OnDestroy()` to prevent reference leaks.
    3. **Direct Visibility Toggle:** `Element.IsVisible` transitioning `false` $\rightarrow$ `true` while `IsMounted && Root.activeInHierarchy`.
    Whenever an explicit collider update must run on an inactive element, callers MUST use `NGUITools.UpdateWidgetCollider(go, considerInactive: true)`.
* **NGUI Geometry & Collider Rules:**
  * Before reading `UILabel.width` or `UILabel.height` during layout, elements MUST call `label.ProcessText()`.
  * After modifying interactive label text or widget bounds on active elements, elements MUST call `NGUITools.UpdateWidgetCollider(...)`.
* **Calibrated `UIWidget.depth` Strategy:**
  * `ThemeReader` / `OptionsMenuHost` calibrates reference depth bands directly from vanilla donor tabs (e.g., `DisplayTab`'s `bg`/`Vignette`/`mark` and controls), ensuring custom tab backgrounds remain strictly **below** shared panel elements (`m_MainMenuItem_OptionsHeader`, `m_OptionDescriptionLabel`, `m_ConfirmButton`, `m_BackButton`, `ButtonLegendContainer`) so neither rendering nor `NGUITools.CalculateRaycastDepth` hit-testing gets occluded.
  * Within a tab/container, `MountContext` assigns ordered relative depth bands (`Background < HitArea < Highlight < Labels/Controls < Overlays`). Nested `UIPanel`s (`ScrollView` `SoftClip`, isolated HUD panels) offset from `parentPanel.depth`, staying strictly below `Panel_Confirmation`.
* **Anchors vs. `OnViewportChanged()` Boundary:**
  * Standard edge/stretch positioning delegates to native NGUI `UIRect` Anchors. `IViewportAware.OnViewportChanged()` is strictly reserved for responsive logic anchors cannot express (aspect-ratio clamping between 4:3, 16:9, and 21:9 ultrawide, `ViewportHeight` adjustments).

### 2.7. `Theme` Provenance, `NguiWidgetFactory`, `UiRuntime`, and Safe Destruction Hooks

* **No Runtime `Generic*Spawner` / `ConsoleSlider` / `ConsoleComboBox` (Inactive `Awake`/`Start` Immunity):**
  * Unity skips `Awake()` and `Start()` on inactive `GameObject`s (e.g., tabs mounted during `Panel_OptionsMenu.Initialize()`). Retaining `GenericSliderSpawner`, `GenericScrollbarSpawner`, `ConsoleSlider`, or `ConsoleComboBox` on mod-mounted elements risks null `m_SpawnedObject`/`m_Slider` references or values being overwritten when the tab first activates.
  * **Rule:** `NguiWidgetFactory` (`Almanac.Ui.Theming`) MUST **never retain `Generic*Spawner`, `ConsoleSlider`, or `ConsoleComboBox` as live runtime components** on mod-created widgets. It either instantiates clean raw `m_Prefab` assets (`GenericSliderSpawner.m_Prefab`, `GenericScrollbarSpawner.m_Prefab`, `GenericButtonMouseSpawner.m_Prefab`) directly via `NGUITools.AddChild` (stripping `UILocalize` and clearing `onChange`/`onClick`) or constructs controls procedurally from raw NGUI primitives (`UILabel`, `UISprite`, `UIButton`, `BoxCollider`).
* **Three-Tier `Theme` Asset Provenance & Re-Entrant Cold Start:**
  1. **Persistent Reference Assets (SD/HD Safe):** Extract `UIAtlas` references from `InterfaceManager.m_ScalableAtlases`—always caching the **outer Reference `UIAtlas`, NEVER its `.replacement`**, so Texture Quality changes (`LoadReplacementAtlases`) swap textures seamlessly without turning mod UI into white squares. `InterfaceManager.s_BasicMenuPrefab` and `CommonGUI` fonts are likewise persistent.
  2. **Deterministic Tier-2 Donor Loading (`Panel_OptionsMenu`):** TLD normally loads `Panel_OptionsMenu` during boot (`InstantiateInterfaceObjects()`). If a non-Options host (e.g., `MainMenuHost`) requests Tier-2 donor master prefabs before `Panel_OptionsMenu` is cached in `m_PanelCache`, `ThemeReader` loads it on demand via **`InterfaceManager.LoadPanel<Panel_OptionsMenu>()`** *(subject to Section 6 boot-safety verification)*.
     * **Re-Entrancy Guarantee:** Because synchronous `LoadPanel<Panel_OptionsMenu>()` triggers `Panel_OptionsMenu.Initialize()` $\rightarrow$ `OptionsMenuHost.OnPanelInitialize()` inside the caller's stack, `UiRuntime` and `ThemeReader` MUST be **re-entrant-safe**.
     * `Theme.Default` serves strictly as a fallback for procedural values (colors, spacing, timings), never as a substitute for missing master prefabs—if a required master prefab is absent after a breaking game patch, the dependent widget fails explicitly inside its host `FaultBoundary`.
  3. **Addressables Safety:** Assets sourced from transient Addressable panels (e.g., `Panel_MainMenu`-specific backgrounds/sprites) MUST NOT be cached across `UnloadMainMenuPanels()`; they are scoped per-host and validated/re-read via Unity's `!= null` before each `Mount()`.
* **`UiRuntime` vs. Thin `PanelHost` Adapters:**
  * **`UiRuntime`:** Global coordinator managing the active host registry, locale/viewport observation, `DirtyLayoutQueue`, fault isolation boundaries, and `#if DEBUG` main-thread assertions.
  * **`PanelHost` (`OptionsMenuHost`, `MainMenuHost`, etc.):** Minimal Harmony adapters for a specific `Panel_*`.
* **Safe Panel Destruction Detection (No Zombie `GameObject`s):**
  * `UiRuntime` hooks **`InterfaceManager.TryDestroyPanel_Internal(Il2CppSystem.Type)`** (and `UnloadMainMenuPanels()` if disassembly shows it bypasses `TryDestroyPanel_Internal`; see Section 6 Verification Gates).
  * **Confirmed Destruction & `__state` Capture:**
    * If `TryDestroyPanel_Internal` uses deferred `UnityEngine.Object.Destroy`: a **Harmony Prefix** captures the live `Panel_Base` reference into `__state` (before removal from `m_PanelCache`), and the **Postfix** checks **`if (__result)`** before calling `Unmount(parentDestroying: true)`—guaranteeing zero zombie `GameObject`s when `CanBeDestroyed()` returns `false`.
    * If `DestroyImmediate`: verify `TryGetPanel_Internal` + `panel.CanBeDestroyed()` in the **Prefix** before calling `Unmount(parentDestroying: true)`.
  * **Pre-`Mount()` Fake-Null Self-Check:** Before every `Mount()` (covering hard scene loads or `InterfaceManager.OnDestroy()`), hosts reconcile any element whose `Root` has become Unity Fake-Null (`IsMounted && Root == null`) by executing `Unmount(parentDestroying: true)` prior to remounting.

### 2.8. High-Frequency HUD Performance Rules

* **Isolated `UIPanel` for Dynamic Content:** `HudHost` mounts frequently-updated HUD widgets under a dedicated child `UIPanel` separate from `Panel_HUD`'s root `UIPanel` so 60 FPS updates never trigger mesh rebuilds of the vanilla HUD.
* **Moving HUD Widgets (Draw Calls vs. Vertex Rebuild Trade-Off):**
  * For a **small count** (e.g., 1–6) of heavy composite moving markers **outside** a clipped parent panel (e.g., co-op teammate markers in `SignalFire`), give each marker its own `UIPanel` and move the `UIPanel`'s `Transform.localPosition` (GPU matrix transform, zero CPU mesh rebuild).
  * For **large batches** of lightweight moving icons (e.g., 20+ compass ticks inside a `SoftClip` strip), group them inside a **single isolated `UIPanel`** (1 Draw Call, clean `SoftClip`, negligible CPU cost) rather than multiplying Draw Calls.
* **IL2CPP String Marshalling Guard:** Every string setter MUST check managed equality (`if (string.Equals(_lastRenderedText, resolved, StringComparison.Ordinal)) return;`) before touching `UILabel.text` to prevent redundant `ManagedStringToIl2Cpp` native allocations.
* **Float Epsilon / Quantization Guard:** High-frequency numeric NGUI properties (`fillAmount`, `alpha`, `slider.value`) MUST apply an epsilon guard (default `MathF.Abs(old - next) < 0.001f`) to prevent sub-pixel floating-point jitter from rebuilding NGUI meshes at 60 FPS.

### 2.9. Native Popups, `SettingsSession`, & `ModOptions.Specs` Integration

* **Native Popups Service (`Almanac.Ui.Popups`):**
  * Resolves `Panel_Confirmation` via `InterfaceManager.GetPanel<Panel_Confirmation>()` (loading on demand if uncached) and exposes imperative workflows (`Popups.Confirm`, `Popups.TextInput`) consuming `LocText`.
  * **Stale-Callback Cancellation Token (Visibility/Session Epoch):** Every popup request is bound to a **visibility/session epoch** (incremented on `OnHide()`, `Panel_*.Enable(false)`, AND `Unmount()`). Whether a scene load unmounts the host OR a forced gameplay interruption (`QuitCurrentScreens()` $\rightarrow$ `Enable(false)` without `Unmount()`) closes and reverts the page while the popup is open, late popup callbacks are discarded as no-ops.
* **`SettingsSession` (`ModOptions`):**
  * Pure C# transactional buffer decoupled from Unity/NGUI, binding `ModOptions.Specs.BindingSpec<T>` (`Get`/`Set`/`OnPreview`) to `Almanac.Ui.Models.ValueModel<T>`.
  * Maintains committed snapshots vs. live edit values: user edits update `ValueModel<T>` and invoke `OnPreview` immediately while marking `IsDirty = true`; `Commit()` writes pending values via `Binding.Set()` and triggers `OnConfirm`; `Revert()` restores committed values to models (and re-invokes `OnPreview` to restore dependent UI state).
  * **Lifecycle:** `Refresh()` reloads committed values from `Binding.Get()` on `OnShow()` (and after re-`Mount()`); `Revert()` automatically runs on `OnHide()`, `Enable(false)`, or `Unmount()` so panel closes or reloads never leave stale uncommitted edits.
* **`ModOptions.Specs`:** Immutable, validated data blueprints. `Registry.Build()` validates the specification graph via `Visitor` passes and compiles it into an unmounted `Almanac.Ui` tree + `SettingsSession` bindings, mounted by `OptionsMenuHost` on `Panel_OptionsMenu.Initialize()`.

### 2.10. Strict Lifecycle, Ownership, Fault Boundaries, and Threading Invariants

1. **Pure construction:** `Element` constructors MUST NOT call Unity/NGUI APIs or require `GameObject`/`Theme`.
2. **Strict State Machine Transitions & Atomic Intra-Mod `Mount()`:**
   * Calling `Mount()` when `IsDisposed == true` MUST throw `ObjectDisposedException`.
   * Calling `Mount()` when `IsMounted == true` MUST throw `InvalidOperationException` (fail-fast against double-mount bugs).
   * `Mount()` MUST apply the stored `_isVisible` state immediately (`Utils.SetActive(Root, _isVisible)`), never inheriting a prefab's default active state.
   * **Atomic Rollback (within a mod branch):** Standard `Element` / `ContainerElement` wraps `OnMount()` and child mounting in `try / catch`; if an exception occurs partway through, it rolls back via `Unmount(parentDestroying: false)` before rethrowing, leaving zero partial `GameObject`s or leaked subscriptions.
   * Calling `parentB.AddChild(child)` when `child.Parent is not null` MUST throw `InvalidOperationException` (reparenting requires an explicit `parentA.RemoveChild(child)` first).
3. **Destruction-Aware `Unmount(bool parentDestroying)` & `GCHandle` Safety:**
   * Removes the element from `UiRuntime.DirtyLayoutQueue` and recursively unmounts children first.
   * **Always** clears NGUI `EventDelegate` lists (`onClick`, `onChange`, etc.) whenever the underlying Unity widget is still alive (`widget != null`)—even when `parentDestroying == true`—to release Il2CppInterop `GCHandle` trampolines and suppress posthumous `OnDisable()` / `OnHover(false)` callbacks.
   * Calls `NGUITools.Destroy(Root)` ONLY when `parentDestroying == false`; skips `NGUITools.Destroy(Root)` when `parentDestroying == true`.
   * Clears cached `MountContext` and nulls all Unity/NGUI references.
   * **Callback Entry Guard:** Every NGUI callback lambda inside an `Element` MUST start with `if (!IsMounted || IsDisposed) return;`.
4. **Subscription Separation (No Lapsed Listener Leaks):**
   * **Internal `Element` $\rightarrow$ `Model` handlers:** Subscribed in `OnMount()` (`+=`), unsubscribed in `OnUnmount()` (`-=`).
   * **External `Consumer` $\rightarrow$ `Model`** and **External `Consumer` $\rightarrow$ `Element`** callbacks: Preserved intact across `Unmount()`/`Mount()` cycles. An `Element` MUST NEVER call `ClearListeners()` on an externally-owned `Model`.
5. **Explicit `RemoveChild` vs. `Dispose` Semantics & Re-Entrancy Safety:**
   * `RemoveChild(child)` calls `child.Unmount(parentDestroying: false)` and clears `child.Parent`, preserving `child`'s C# state and event subscribers for reuse.
   * `Dispose()` is permanent: sets `IsDisposed = true`, detaches from parent, calls `Unmount(parentDestroying: false)`, **clears the element's own C# events** (e.g., `Clicked = null`), and disposes owned children—while never clearing listeners on externally-owned `Models`.
   * `ContainerElement` and `UiRuntime` iterate over safe snapshots during `Tick()` and event dispatch so an element disposing or removing itself inside its own callback cannot corrupt active iteration.
6. **Explicit Cross-Mod `FaultBoundary` Isolation:**
   * Unlike intra-mod `ContainerElement`s (which roll back atomically and rethrow), **cross-mod host root containers act as explicit `FaultBoundary` scopes**: each mod's branch is mounted, ticked, localized, and flushed inside its own `try / catch`.
   * If a third-party mod branch throws during `Mount()`, **only that mod's branch** is rolled back via `Unmount(parentDestroying: false)` and marked `Faulted` (logged via `MelonLogger.Error`); previously mounted mod branches remain intact, and subsequent mod branches continue normally.
7. **Unity/IL2CPP Safe Dictionary Keys:**
   * Internal registries keyed by `UnityEngine.Object` (`GameObject`, `Panel_Base`) MUST use **`ReferenceEqualityComparer.Instance`** or `GetInstanceID()`, never the default equality comparer (which breaks when Unity destroys the key object).
8. **Strict Main-Thread Affinity (Both `Mounted` and `Unmounted`):**
   * ALL reads and mutations on the `Element` tree and `Models`—whether `Mounted` or `Unmounted`—MUST execute on the Unity Main Thread (enforced by `#if DEBUG` thread assertions in `UiRuntime`) to eliminate TOCTOU races between background threads and `Host.Mount()`. Network layers (`SignalFire.Client`) must marshal onto the main thread queue prior to touching `Almanac.Ui`.

---

## 3. SRP Responsibility Matrix

| Module / Layer | Single Responsibility | Sole Axis of Change | Headless `dotnet test`? |
| :--- | :--- | :--- | :---: |
| **`Almanac.Ui.Models`** | Control values, clamping, stepping, selection (`SelectionModel`), scroll window math (`ScrollWindowModel`), user value callbacks | Changing control or navigation behavior | ✅ Yes |
| **`Almanac.Ui.Layout`** | Pure geometry calculators (`VerticalStackLayout`, `HorizontalFlowLayout`) | Changing layout/spacing rules | ✅ Yes |
| **`Almanac.Ui.Theming`** (`ThemeReader`, `NguiWidgetFactory`) | 3-tier TLD asset extraction (Reference `UIAtlas`), re-entrant donor loading, depth calibration, raw `m_Prefab` instantiation & sanitization (zero live `Generic*Spawner`) | TLD game update changed prefabs, fonts, or atlases | ❌ No (Unity) |
| **`Almanac.Ui.Elements`** | Minimal retained visual state + NGUI projection of `Models` and `Layout`, parent layout invalidation | Adding widget types or visual properties | ❌ No (thin layer) |
| **`Almanac.Ui.Popups`** | Imperative modal dialogs over `Panel_Confirmation` with visibility/session-epoch cancellation tokens | Changing popup flows or `Panel_Confirmation` integration | ❌ No (Unity) |
| **`Almanac.Ui.Runtime`** (`UiRuntime`) | Active host registry (`ReferenceEqualityComparer`), re-entrancy-safe two-phase `DirtyLayoutQueue`, post-`OnLocalize` & `OnLateUpdate` viewport broadcast (`ImmediatelyCreateDrawCalls`), IL2CPP-registered `ActivationRelay`, `TryDestroyPanel_Internal` interception, cross-mod `FaultBoundary`, main-thread guard | Changing global UI engine lifecycle | ✅ Yes (via interfaces) |
| **`Almanac.Ui.Hosts`** (`*Host`) | Deterministic Harmony hooks for a specific `Panel_*` (`Update` Prefix, `Enable` Prefix/Postfix, `OnCancel`, `OnOptionsClicked`, `ConfigureMenu`, `UpdateButtonLegend`), 1-frame input cooldown, `m_Tabs` hygiene, vanilla footer coordination, projecting virtualized entries | TLD game update changed a specific `Panel_*` | ❌ No (Unity/Harmony) |
| **`ModOptions.Specs` + `Registry`** | Declarative option specs, graph validation (`Visitor`), compilation to `Almanac.Ui` | Changing mod configuration API | ✅ Yes |
| **`ModOptions.SettingsSession`** | Pure C# edit/commit/revert transaction buffer & `OnPreview` dispatch over `ValueModel<T>` | Changing settings transaction semantics | ✅ Yes |

---

## 4. Alternatives Considered

### Alternative 1: Direct NGUI Adapters without Unmounted State

* **Pros:** Minimal initial code for a single long-lived panel (`Panel_OptionsMenu`).
* **Why rejected:** Fails requirement #4 (`UnloadMainMenuPanels()` destroys `Panel_MainMenu` and attached `GameObject`s, wiping dynamic state); prevents constructing UI during `OnInitializeMelon()`; forces every mod (`SignalFire`) to duplicate rebuild logic, localization hooks, and `IsDisposed` checks.

### Alternative 2: Split Dual-Tree DOM (`DomNode` Tree + Separate `NguiView` Tree)

* **Pros:** Maximum theoretical decoupling; full tree headless testing without Unity.
* **Why rejected:** Roughly doubles class count (~15–20 widget types $\times$ 2 = 30–40 classes) across Main Menu, Options, Inventory, and HUD; adds extensive `Node <-> View` observer plumbing; abstracts a rendering backend (NGUI) that will never change in TLD; conflicts directly with minimizing total code.

### Alternative 3: Declarative Virtual DOM + Keyed Reconciler (React / Flutter Style)

* **Pros:** Pure functional `Render()` model; automatic full-tree consistency across panel reloads and language switches.
* **Why rejected:** High complexity for a reliable NGUI keyed reconciler preserving scroll offsets, gamepad focus, `TweenAlpha` transitions, and colliders; unacceptable GC pressure for 60 FPS HUD updates.

---

## 5. Consequences

### Positive

* **~50% fewer classes than Split DOM** with zero `Node <-> View` event plumbing.
* **Single unified infrastructure** (`UiRuntime`, `Mount`/`Unmount`, `ActivationRelay`, `ILocalizable`, `IViewportAware`, two-phase `DirtyLayoutQueue`, `FaultBoundary`) across all panel hosts.
* **Minimal-allocation 60 FPS HUD updates:** Isolated `UIPanel` prevents vanilla HUD rebuilds; selective per-marker `UIPanel` transforms move on GPU without exploding Draw Calls; equality & float-epsilon guards avoid redundant IL2CPP string marshalling and mesh churn.
* **Clean, testable core:** All math (`Models`, `Layout`), transactions (`SettingsSession`), graph validation (`Visitor`), and orchestration (`UiRuntime`) are pure C# testable via `dotnet test`.
* **IL2CPP-hardened lifecycle:** Confirmed `TryDestroyPanel_Internal` interception with `__state`, zero live `Generic*Spawner` inactive-`Awake()` bugs, `GCHandle`-safe `EventDelegate` cleanup, `ReferenceEqualityComparer` registries, atomic intra-mod `Mount()` rollback isolated by cross-mod `FaultBoundary`, 1-frame overlay input cooldown, single-source `Cancel`/`Confirm` dispatch, visibility-epoch popup cancellation, Reference `UIAtlas` preservation, and post-`UILocalize` activation triggers.

### Negative and Mitigations

* **`IsMounted` branching in `Element` setters:** Visual setters must guard NGUI accesses (`if (_nguiWidget != null)`).
  * *Mitigation:* Base helper methods + `Microsoft.Unity.Analyzers` (`UNT0007`/`UNT0008`/`UNT0029`) enforce safe Unity null checks at compile time.
* **Partial headless testability of `Elements`:** `OnMount`/`OnUnmount` paths require the Unity runtime.
  * *Mitigation:* Keep `Elements` strictly thin by moving all non-trivial logic into pure C# `Models`, `Layout`, `SettingsSession`, and `UiRuntime`.
* **Strict Main-Thread Affinity:** Background threads cannot mutate even unmounted elements.
  * *Mitigation:* `#if DEBUG` assertions catch violations immediately; `SignalFire.Client` marshals network callbacks onto Unity's main thread.

---

## 6. Pre-Implementation Verification Gates (Disassembly Checks)

Before implementing `UiRuntime` and `PanelHost` hooks, verify the following IL2CPP behaviors in the TLD binary:

1. **`InterfaceManager.TryDestroyPanel_Internal` (`0xCC1000`):** Confirm whether it invokes deferred `UnityEngine.Object.Destroy` (enabling Prefix `__state` + Postfix `if (__result)`) or `DestroyImmediate` (requiring Prefix validation).
2. **`InterfaceManager.UnloadMainMenuPanels` (`0xCBF790`):** Confirm whether it delegates to `TryDestroyPanel_Internal` or calls `Addressables.ReleaseInstance` / `Object.Destroy` directly.
3. **`BasicMenu.SetItemSelected` & `AddLineBreak`:** Confirm whether `SetItemSelected` modifies `m_MenuScrollOffset` internally (determining restore order) and whether `AddLineBreak()` inserts an entry into `m_ItemModelList` (affecting index math).
4. **Early `InterfaceManager.LoadPanel<Panel_OptionsMenu>()`:** Confirm whether calling `LoadPanel<Panel_OptionsMenu>()` during `Panel_MainMenu` startup triggers unwanted boot side effects (e.g., premature `ApplyAllOptions()`).
5. **`Panel_MainMenu` & `Panel_OptionsMenu` `ConfigureMenu()` & `OnSelectionUpdate`:** Confirm whether `ConfigureMenu()` invokes `m_BasicMenu.Refresh()` internally, and whether vanilla `OnSelectionUpdate` indexes into vanilla arrays using `value` or `itemIndex`.

---

## 7. Follow-Up ADRs

* **ADR-0002:** Localization & `LocText` Architecture (multi-language keys, fallback behavior, `FontSizeConfig` overrides).
* **ADR-0003:** `Panel_HUD` Host & High-Frequency Widget Integration.
* **ADR-0004:** `Panel_Inventory` Host & Extension Architecture (pending `Panel_Inventory` dump analysis).
