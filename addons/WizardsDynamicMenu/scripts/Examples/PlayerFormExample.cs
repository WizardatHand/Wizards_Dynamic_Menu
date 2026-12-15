using Godot;
using System.Collections.Generic;
using WizardsDynamicMenu;
using WizardsDynamicMenu.Utility;

namespace WizardsDynamicMenu.Examples;

/// <summary>
/// PlayerFormExample demonstrates form-style input with labels and text fields.
/// Shows how to use MenuInput for collecting user data with validation.
/// </summary>
public partial class PlayerFormExample : Node2D
{
    private DynamicMenu _menu;
    private MenuInput _nameInput;
    private MenuInput _emailInput;
    private MenuInput _ageInput;

    public override void _Ready()
    {
        // Create a panel for the form
        var panel = new Panel { Name = "PlayerForm" };
        panel.SetAnchorsPreset(Control.LayoutPreset.Center);
        panel.CustomMinimumSize = new Vector2(500, 400);
        GetTree().CurrentScene.AddChild(panel);

        // Configure menu style for a form-like appearance
        var config = new MenuConfigBuilder()
            .WithPreset(MenuPreset.Standard)
            .WithPadding(20, 16, 20, 16)
            .WithColors(title: Colors.Cyan, text: Colors.White)
            .WithTitle("Player Information")
            .Build();

        // Create input fields - each with a label on the left and input on the right
        _nameInput = new MenuInput
        {
            Id = "name",
            Text = "Name:",
            ExpandLabel = false,  // Label keeps natural width
            Required = true,       // This field must be filled to validate
            Padding = new MenuPadding(0, 4, 8, 4)
        };

        _emailInput = new MenuInput
        {
            Id = "email",
            Text = "Email:",
            ExpandLabel = false,
            Required = true,
            Padding = new MenuPadding(0, 4, 8, 4)
        };

        _ageInput = new MenuInput
        {
            Id = "age",
            Text = "Age:",
            ExpandLabel = false,
            Required = false,  // Optional field
            Padding = new MenuPadding(0, 4, 8, 4)
        };

        // Build the menu with two-column form layout
        _menu = new DynamicMenu(GetTree(), "PlayerForm", config: config)
        {
            Padding = new MenuPadding(20, 16, 20, 16),
            Entries =
            [
                // Form title
                new MenuTitle { Text = "Player Information" },
                new MenuSpacer { Size = 16 },

                // Name field
                _nameInput,
                new MenuSpacer { Size = 8 },

                // Email field
                _emailInput,
                new MenuSpacer { Size = 8 },

                // Age field
                _ageInput,
                new MenuSpacer { Size = 16 },

                // Submit button - validates and processes form data
                new MenuButton
                {
                    Id = "submit",
                    Text = "Submit",
                    Binding = new StringName(nameof(OnSubmitPressed)),
                    Caller = this,
                    Signal = Button.SignalName.Pressed
                },

                // Cancel button - clears form and exits
                new MenuButton
                {
                    Id = "cancel",
                    Text = "Cancel",
                    Binding = new StringName(nameof(OnCancelPressed)),
                    Caller = this,
                    Signal = Button.SignalName.Pressed
                },
            ]
        };

        _menu.GenerateMenu();
    }

    /// <summary>
    /// Handler for Submit button - validates form data and processes it.
    /// Demonstrates how to access input values from MenuInput fields.
    /// </summary>
    private void OnSubmitPressed()
    {
        // Check if menu passes validation (all Required fields have values)
        if (!_menu.ValidateMenu())
        {
            var errorField = _menu.GetValidationError();
            GD.PrintErr($"Validation failed: {errorField.Text} is required!");
            return;
        }

        // Extract values from input fields
        var name = _nameInput.TextValue;
        var email = _emailInput.TextValue;
        var age = _ageInput.TextValue;

        GD.Print($"Form submitted! Name: {name}, Email: {email}, Age: {age}");
        
        // Clear form for next entry
        ClearForm();
    }

    /// <summary>
    /// Handler for Cancel button - clears the form without processing.
    /// </summary>
    private void OnCancelPressed()
    {
        GD.Print("Form cancelled.");
        ClearForm();
    }

    /// <summary>
    /// Resets all input fields to empty state.
    /// </summary>
    private void ClearForm()
    {
        _nameInput.TextValue = "";
        _emailInput.TextValue = "";
        _ageInput.TextValue = "";
    }
}
