# Wizards Dynamic Menu API Reference

This reference describes the public API in version 1.0.3. The library targets Godot .NET; menu generation and controls must run inside Godot.

```csharp
using Godot;
using WizardsDynamicMenu;
using WizardsDynamicMenu.Utility; // MenuPadding and MenuDefaults
using MenuButton = WizardsDynamicMenu.MenuButton; // avoids Godot.MenuButton
```

For complete examples, see the [examples guide](EXAMPLES.md); for configuration examples, see the [configuration guide](CONFIGURATION.md).

## DynamicMenu

`DynamicMenu` generates entries inside an existing `Panel` in the current scene. Attach your script to that `Panel` (class derives from `Panel`, class/file/node names match) and pass `Name`.

```csharp
// In a script attached to a Panel named "MainMenu" (class MainMenu : Panel)
var menu = new DynamicMenu(GetTree(), Name, new()
{
    new MenuTitle { Text = "Main Menu" },
    new MenuButton
    {
        Text = "Start",
        Binding = nameof(OnStart),
        Caller = this,
        Signal = Button.SignalName.Pressed
    }
});
menu.GenerateMenu();
```

The `name` argument must be the node name of a `Panel` that is a direct child of the current scene's root (passing `Name` from a script on that Panel guarantees this); `OnStart` must be a method on the caller. For buttons `Pressed` has no arguments. Signal handlers for other signals must accept their signal's arguments.

### Constructors and properties

- `DynamicMenu(SceneTree sceneTree, string name, List<MenuCore> entries = null, MenuConfig config = null)` sets the panel path from `name`, defaults entries to an empty list, and uses `Resources.Menu` when no configuration is provided.
- `DynamicMenu()` leaves properties uninitialized; set them before use.
- `Name` (`StringName`) identifies the menu and is also used by `MenuExit()`.
- `newPanelName` (`NodePath`) is the path used by `GenerateMenu()` relative to the current scene. Changing it does not change `Name`.
- `Tree` (`SceneTree`), `Entries` (`List<MenuCore>`), and `Config` (`MenuConfig`) control the scene, entries, and configuration.
- `Padding` (`MenuPadding`) optionally adds an outer margin; it is separate from `Config.Padding`.

### Methods

- `GenerateMenu()` adds generated nodes to the target panel. It returns without generating anything if the current scene or panel cannot be found. Calling it again adds another set of nodes; it does not clear the previous set.
- `MenuExit()` queues the **panel itself** for deletion, including all its children, using `Name` as the current-scene path. Recreate the panel before generating another menu if it was removed.
- `Flatten()` enumerates entries and nested container children in order; `FindById(string id)` returns the first matching entry or `null`.
- `ValidateMenu()` returns `false` when a required `MenuInput` is empty. It checks empty strings, not whitespace or other input rules. Call it after generating the controls.
- `GetValidationError()` currently returns the **first required input**, whether or not it is empty; it is not reliable for identifying the failing input. To find the first empty required input, use:

  ```csharp
  using System.Linq;

  var invalid = menu.Flatten().OfType<MenuInput>()
      .FirstOrDefault(input => input.Required && string.IsNullOrEmpty(input.Control.Text));
  ```

- `CreateStringName(List<StringName> strings)` concatenates the supplied names.

## Menu entries

All entries inherit from `MenuCore`:

| Property | Meaning |
| --- | --- |
| `Id` (`string`) | Optional identifier used by `FindById`. |
| `Text` (`StringName`) | Button or label text. For an input, this is its label, not its value. |
| `Required` (`bool`) | Enables empty-value validation for `MenuInput`. |
| `Binding`, `Signal` (`StringName`), `Caller` (`GodotObject`) | When `Binding` is set on a button or input, `GenerateMenu()` connects the named signal to that method on `Caller`. Set all three. |
| `ScrollSection` (`bool`) | Places a top-level entry in the scroll section. That section generates buttons and containers; other entry types are skipped. Children of a scroll container are rendered normally. |
| `Padding` (`MenuPadding`) | Optional entry margins. |
| `Control`, `Label` | Generated Godot controls, available after generation. |
| `ControlHost`, `LabelHost` | The corresponding control or its margin wrapper. |

### `MenuButton`

`Control` is a `Godot.Button`. `Slot` is publicly readable with an internal setter; generation does not assign a slot number. Buttons may instead be wired after `GenerateMenu()` with `button.Control.Pressed += handler`.

### `MenuInput`

`Control` is a `LineEdit`, `Label` is its label, and `TextValue` (`StringName`) reads or writes `Control.Text`. These require generation first. `ExpandLabel` defaults to `true`; `StretchRatio` defaults to `1`.

An input can bind `LineEdit.SignalName.TextChanged` to a method accepting a `string`.

### `MenuText`, `MenuTitle`, and `MenuInfo`

`MenuText` renders a label; `Alignment` optionally sets its horizontal alignment. `MenuInfo` is an informational `MenuText`. `MenuTitle` applies the configured title alignment, size, and optional font weight, overriding its `Alignment`.

### `MenuSpacer`

`Size` defaults to `MenuDefaults.Spacing.Medium` (8 pixels) along the parent box's axis. `Expand` defaults to `false` and sets horizontal expansion when enabled.

### `MenuContainer`

`Children` is a list of nested entries. `Layout` is `MenuContainerLayout.Vertical` (default) or `Horizontal`; `Spacing` optionally overrides separation; `ExpandVertical` defaults to `true`.

`Panel` wraps children in a `PanelContainer`. `ShowBackground` defaults to `false`; when true, `BackgroundColor` optionally supplies the panel color. Panel padding uses the entry's `Padding`, or `Config.Padding` when not specified.

## Configuration

### `MenuConfigBuilder`

The constructor starts with the `Standard` preset. Each `With...` method returns the builder:

| Method | Effect |
| --- | --- |
| `WithPreset(MenuPreset preset)` | Resets the builder to `Compact`, `Standard`, or `Spacious`. Call before customizations. |
| `WithPadding(int left, int top, int right, int bottom)` / `WithPadding(MenuPadding padding)` | Sets configuration padding. |
| `WithSpacing(int small, int medium, int large)` | Sets the three stored spacing values. |
| `WithSpacing(int medium)` | Sets medium; small is `Math.Max(1, medium / 2)` and large is `medium * 2`. |
| `WithTitleStyle(int fontSize, int fontWeight = 900, bool bold = true)` | Sets title font values. |
| `WithTitleAlignment(HorizontalAlignment alignment)` | Sets title alignment. |
| `WithColors(Color? title = null, Color? text = null, Color? background = null)` | Sets supplied color values; `null` leaves a value unchanged. |
| `WithPrimaryColor(Color color)` | Sets title and text colors. |
| `WithTitle(string title)` | Sets the stored title. |
| `Build()` | Returns a `MenuConfig`. |

| Preset | Padding (left, top, right, bottom) | Spacing (small, medium, large) | Title size |
| --- | --- | --- | --- |
| Compact | 4, 2, 4, 2 | 2, 4, 8 | 20 |
| Standard | 16, 8, 16, 8 | 4, 8, 16 | 28 |
| Spacious | 24, 16, 24, 16 | 8, 16, 24 | 36 |

All presets use centered bold titles with weight 900, white title/text colors, no background color, and stored title `Menu`.

### `MenuConfig` and `Resources`

`MenuConfig` exposes `Padding`, `SpacingSmall`, `SpacingMedium`, `SpacingLarge`, `TitleColor`, `TextColor`, `BackgroundColor`, `TitleFontSize`, `TitleFontWeight`, `TitleBold`, `TitleAlignment`, and `Title`.

In this version, menu generation uses the title font properties and panel padding fallback. The stored spacing, colors, and title do **not** automatically style or populate generated entries. Set entry text, container spacing, panel background, outer `DynamicMenu.Padding`, or Godot themes explicitly as needed.

`Resources.Menu` is a global `MenuConfig`, initialized on first access with the standard builder. Passing `config:` to a `DynamicMenu` selects a configuration for that menu instead.

### `MenuPadding` and `MenuDefaults`

`MenuPadding` is in `WizardsDynamicMenu.Utility`; its constructor is `MenuPadding(int left = 0, int top = 0, int right = 0, int bottom = 0)`. Its four integer properties are `Left`, `Top`, `Right`, and `Bottom`.

`MenuDefaults` provides `Padding` (`Zero`, `Small`, `Medium`, `Large`), `Spacing` (`None`, `Small`, `Medium`, `Large`), `Text` (`Title`, `Blank`), `Title` styling defaults, and `Tween` button-pulse values. Padding presets are shared mutable objects; create a new `MenuPadding` instead of modifying a preset.

## InputBindingManager

`InputBindingManager` is a Godot `Node` that loads saved bindings in `_Ready()` and processes capture in `_Input()`. Its fixed `RebindableActions` are `Click` and `Right Click`; configure these actions in the project's Input Map before use. `BindingKind` is `Keyboard` (also mouse buttons) or `Controller`.

- `StartCapture(StringName action, BindingKind kind, Action done)` starts a capture; Escape cancels it. The callback runs when capture ends, including cancellation.
- `CancelCapture()` ends an active capture, invoking its callback.
- `IsBusy` remains true while capturing and for the frame capture ends.
- `Rebind(StringName action, InputEvent newEvent, BindingKind kind)` replaces bindings of that kind, handles conflicts against `RebindableActions`, and saves.
- `GetEventText(StringName action, BindingKind kind)` returns a display string or `-`.
- `ResetToDefaults()` cancels capture, reloads the project Input Map, and saves.

Bindings for the fixed action list are saved to `user://bindings.cfg`. Reset reloads the entire project's Input Map, not just those two actions.

## Other public helpers

`WizardsDynamicMenu.Objects` contains Godot control subclasses `Btn`, `Check`, `LEdit`, `Lbl`, `HBox`, and `VBox`. The first four constructors take `(StringName name, StringName text, Control.SizeFlags hflags, Control.SizeFlags vflags, MenuPadding padding = null, MenuConfig config = null)`; the box constructors omit `text`. Their `_Ready()` methods initialize node properties. Menu generation creates these controls automatically.

`WizardsDynamicMenu.Utility.ColorSchemes` stores `LowColor`, `MidColor`, and `HighColor` as HTML-color `StringName` values and provides `Standard`, `Light`, `Dark`, `Warm`, and `Cool` shared presets. `Pulse` provides speed and behavior constants, `GetBehavior(Tuple<int, int>)` for a random delay, and `IsPulse(int speed)` for a randomized speed-flag check.
