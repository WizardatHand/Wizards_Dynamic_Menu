# Configuring Wizards Dynamic Menu

Use `MenuConfigBuilder` to create a configuration and pass it to a menu. The full method and property reference is in [API.md](API.md#configuration).

```csharp
using Godot;
using WizardsDynamicMenu;
using WizardsDynamicMenu.Utility;

var config = new MenuConfigBuilder()
    .WithPreset(MenuPreset.Spacious)
    .WithPadding(20, 16, 20, 16)
    .WithTitleStyle(32)
    .WithTitleAlignment(HorizontalAlignment.Center)
    .Build();

// In a script attached to a Panel named "MainMenu" (class MainMenu : Panel)
var menu = new DynamicMenu(GetTree(), Name, config: config)
{
    Padding = new MenuPadding(20, 16, 20, 16)
};
```

The name passed to `DynamicMenu` must be a `Panel` that is a direct child of the current scene's root; passing `Name` from a script attached to that Panel will ensure the referece is correct. Add entries and call `menu.GenerateMenu()` after your menu setup is complete.

## Presets and defaults

`MenuPreset.Compact`, `Standard`, and `Spacious` provide different padding, stored spacing, and title sizes. `Standard` is the default. Call `WithPreset()` **before** other builder methods: it will reset the configuration values.

Pass `config:` to configure an individual menu. If omitted, the constructor uses the shared `Resources.Menu` configuration. Setting `Resources.Menu` changes the default for all new menus that lack specific configurations.

## Layout and styling

- `DynamicMenu.Padding` controls the outer margin around generated content.
- A `MenuContainer` can specify `Spacing`, `Padding`, `Panel`, `ShowBackground`, and `BackgroundColor`. A panel container uses the default `Config.Padding` when its own padding is not set.
- `MenuSpacer.Size` adds a gap. Entry `Padding` adds margins around the corresponding control.
- Title size, weight, and alignment come from `MenuConfig`; use Godot themes for other styling.

For example:

```csharp
new MenuContainer
{
    Layout = MenuContainerLayout.Vertical,
    Spacing = 10,
    Panel = true,
    ShowBackground = true,
    BackgroundColor = new Color(0.15f, 0.15f, 0.2f),
    Padding = new MenuPadding(12, 8, 12, 8),
    Children = new()
    {
        new MenuTitle { Text = "Settings" },
        new MenuInput { Text = "Player Name" }
    }
}
```

The builder also stores spacing, colors, and a title in `MenuConfig`, but version 1.0.3 does not automatically apply those values to generated entries. Set entry text, container spacing, panel background, and outer padding explicitly, or use Godot themes.
