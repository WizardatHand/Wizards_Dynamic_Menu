using Godot;
using System.Collections.Generic;
using WizardsDynamicMenu;
using WizardsDynamicMenu.Utility;

namespace WizardsDynamicMenu.Examples;

/// <summary>
/// NestedMenuExample demonstrates hierarchical menu structures using MenuContainer.
/// Shows how to create nested menus with multiple levels and different layouts.
/// </summary>
public partial class NestedMenuExample : Node2D
{
    private DynamicMenu _menu;
    private bool _showingMainMenu = true;

    public override void _Ready()
    {
        // Create a panel for the menu
        var panel = new Panel { Name = "NestedMenu" };
        panel.SetAnchorsPreset(Control.LayoutPreset.Center);
        panel.CustomMinimumSize = new Vector2(600, 500);
        GetTree().CurrentScene.AddChild(panel);

        // Configure menu with custom styling
        var config = new MenuConfigBuilder()
            .WithPreset(MenuPreset.Spacious)
            .WithPadding(20, 20, 20, 20)
            .WithColors(title: Colors.LightGreen, text: Colors.White)
            .WithTitle("Settings Menu")
            .Build();

        // Build nested menu structure with containers
        _menu = new DynamicMenu(GetTree(), "NestedMenu", config: config)
        {
            Padding = new MenuPadding(20, 20, 20, 20),
            Entries =
            [
                new MenuTitle { Text = "Settings" },
                new MenuSpacer { Size = 16 },

                // Settings section with nested options
                // This MenuContainer holds multiple display-related options
                new MenuContainer
                {
                    Id = "settings_group",
                    Layout = MenuContainerLayout.Vertical,
                    ExpandVertical = false,
                    Spacing = 8,
                    Children =
                    [
                        new MenuButton
                        {
                            Id = "display",
                            Text = "Display Settings",
                            Binding = new StringName(nameof(OnDisplayPressed)),
                            Caller = this,
                            Signal = Button.SignalName.Pressed
                        },

                        new MenuButton
                        {
                            Id = "audio",
                            Text = "Audio Settings",
                            Binding = new StringName(nameof(OnAudioPressed)),
                            Caller = this,
                            Signal = Button.SignalName.Pressed
                        },

                        new MenuButton
                        {
                            Id = "controls",
                            Text = "Control Settings",
                            Binding = new StringName(nameof(OnControlsPressed)),
                            Caller = this,
                            Signal = Button.SignalName.Pressed
                        },
                    ]
                },

                new MenuSpacer { Size = 16 },

                // Horizontal button layout for action buttons
                // Demonstrates horizontal MenuContainer for side-by-side buttons
                new MenuContainer
                {
                    Id = "action_buttons",
                    Layout = MenuContainerLayout.Horizontal,
                    ExpandVertical = false,
                    Spacing = 12,
                    Children =
                    [
                        new MenuButton
                        {
                            Id = "reset",
                            Text = "Reset to Defaults",
                            Binding = new StringName(nameof(OnResetPressed)),
                            Caller = this,
                            Signal = Button.SignalName.Pressed
                        },

                        new MenuButton
                        {
                            Id = "back",
                            Text = "Back",
                            Binding = new StringName(nameof(OnBackPressed)),
                            Caller = this,
                            Signal = Button.SignalName.Pressed
                        },
                    ]
                },
            ]
        };

        _menu.GenerateMenu();
    }

    /// <summary>
    /// Handler for Display Settings button.
    /// In a full implementation, this would navigate to a display settings submenu.
    /// </summary>
    private void OnDisplayPressed()
    {
        GD.Print("Display Settings selected");
        // TODO: Show display settings submenu (brightness, resolution, etc.)
    }

    /// <summary>
    /// Handler for Audio Settings button.
    /// </summary>
    private void OnAudioPressed()
    {
        GD.Print("Audio Settings selected");
        // TODO: Show audio settings submenu (volume, effects, music, etc.)
    }

    /// <summary>
    /// Handler for Control Settings button.
    /// </summary>
    private void OnControlsPressed()
    {
        GD.Print("Control Settings selected");
        // TODO: Show control rebinding menu
    }

    /// <summary>
    /// Handler for Reset to Defaults button.
    /// Demonstrates action that affects multiple settings.
    /// </summary>
    private void OnResetPressed()
    {
        GD.Print("Settings reset to defaults");
        // TODO: Reset all settings to their default values
    }

    /// <summary>
    /// Handler for Back button - returns to main menu.
    /// </summary>
    private void OnBackPressed()
    {
        GD.Print("Returning to main menu...");
        // TODO: Return to parent menu or main menu
    }
}
