# Wizards Dynamic Menu

Programmatically build dynamic menus in Godot using C#.

## Install

Copy `addons/WizardsDynamicMenu/` from this repository into your project's `addons/` directory, or install it through the Godot Asset Library. Open **Project → Project Settings → Plugins** and enable **Wizards Dynamic Menu**. The C# scripts are compiled as part of your Godot .NET project.

## Quick start

Add a `Panel` named `GameMenu` directly under the current scene's root, then attach a script named `GameMenu.cs` to that panel. The menu is built inside the panel by passing the node's own `Name`:

```csharp
using Godot;
using WizardsDynamicMenu;

public partial class GameMenu : Panel
{
    public override void _Ready()
    {
        var menu = new DynamicMenu(GetTree(), Name, new()
        {
            new MenuTitle { Text = "Main Menu" },
            new WizardsDynamicMenu.MenuButton { Text = "Start Game", Binding = nameof(OnStartClicked), Caller = this, Signal = Button.SignalName.Pressed },
            new WizardsDynamicMenu.MenuButton { Text = "Quit", Binding = nameof(OnQuitClicked), Caller = this, Signal = Button.SignalName.Pressed }
        });

        menu.GenerateMenu();
    }

    private void OnStartClicked() => GD.Print("Start game");
    private void OnQuitClicked() => GetTree().Quit();
}
```

The examples use `WizardsDynamicMenu.MenuButton` to distinguish it from `Godot.MenuButton`. Alternatively, you can choose to use the `using` statement `using MenuButton = WizardsDynamicMenu.MenuButton;` if you don't want the fully qualified name in your methods.

## Example scenes

After building the project, open a scene in `addons/WizardsDynamicMenu/scenes/` and press F6 to run it. The four scenes demonstrate a basic menu, a player form, nested settings, and an advanced menu.

## Documentation

The full guides are maintained in the [Wizards Dynamic Menu repository](https://github.com/WizardatHand/Wizards_Dynamic_Menu):

- [Quickstart](https://github.com/WizardatHand/Wizards_Dynamic_Menu/blob/main/QUICKSTART.md)
- [Examples](https://github.com/WizardatHand/Wizards_Dynamic_Menu/blob/main/EXAMPLES.md)
- [Configuration](https://github.com/WizardatHand/Wizards_Dynamic_Menu/blob/main/CONFIGURATION.md)
- [API reference](https://github.com/WizardatHand/Wizards_Dynamic_Menu/blob/main/API.md)

## License

See the included `LICENSE` file.

## Publisher and contact

Published by Wizard At Hand (Matt Heidenreich).

Contact: [Matt@WizardAtHand.com](mailto:Matt@WizardAtHand.com)
