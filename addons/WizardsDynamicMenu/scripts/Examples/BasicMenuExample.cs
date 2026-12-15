using Godot;
using WizardsDynamicMenu;
using WizardsDynamicMenu.Utility;

namespace WizardsDynamicMenu.Examples;

/// <summary>
/// BasicMenuExample demonstrates a simple vertical menu with buttons.
/// This is the foundational pattern for most menu implementations.
/// </summary>
public partial class BasicMenuExample : Node2D
{
    private DynamicMenu _menu;

    public override void _Ready()
    {
        // Create a panel to contain the menu
        var panel = new Panel { Name = "MainMenu" };
        panel.SetAnchorsPreset(Control.LayoutPreset.Center);
        panel.CustomMinimumSize = new Vector2(400, 300);
        GetTree().CurrentScene.AddChild(panel);

        // Build menu configuration with custom styling
        var config = new MenuConfigBuilder()
            .WithPreset(MenuPreset.Standard)
            .WithPadding(16, 12, 16, 12)
            .WithColors(title: Colors.LightBlue, text: Colors.White)
            .WithTitle("Main Menu")
            .Build();

        // Create menu structure with entries
        _menu = new DynamicMenu(GetTree(), "MainMenu", config: config)
        {
            Padding = new MenuPadding(16, 12, 16, 12),
            Entries =
            [
                // Title at the top
                new MenuTitle { Text = "Main Menu" },
                
                // Spacer for visual separation
                new MenuSpacer { Size = 12 },
                
                // Start button - connects to OnStartPressed
                new MenuButton
                {
                    Id = "start",
                    Text = "Start",
                    Binding = new StringName(nameof(OnStartPressed)),
                    Caller = this,
                    Signal = Button.SignalName.Pressed
                },
                
                // Options button - connects to OnOptionsPressed
                new MenuButton
                {
                    Id = "options",
                    Text = "Options",
                    Binding = new StringName(nameof(OnOptionsPressed)),
                    Caller = this,
                    Signal = Button.SignalName.Pressed
                },
                
                // Quit button - connects to OnQuitPressed
                new MenuButton
                {
                    Id = "quit",
                    Text = "Quit",
                    Binding = new StringName(nameof(OnQuitPressed)),
                    Caller = this,
                    Signal = Button.SignalName.Pressed
                },
            ]
        };

        // Generate the actual UI nodes from the menu structure
        _menu.GenerateMenu();
    }

    /// <summary>
    /// Handler for the Start button - called when button is pressed.
    /// </summary>
    private void OnStartPressed()
    {
        GD.Print("Start button pressed!");
    }

    /// <summary>
    /// Handler for the Options button - called when button is pressed.
    /// </summary>
    private void OnOptionsPressed()
    {
        GD.Print("Options button pressed!");
    }

    /// <summary>
    /// Handler for the Quit button - exits the application.
    /// </summary>
    private void OnQuitPressed()
    {
        GD.Print("Quit button pressed! Exiting...");
        GetTree().Quit();
    }
}
