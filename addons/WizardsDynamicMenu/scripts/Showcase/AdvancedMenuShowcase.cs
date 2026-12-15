using Godot;
using System;
using System.Collections.Generic;
using System.Linq;
using WizardsDynamicMenu.Utility;

namespace WizardsDynamicMenu.Examples;

public partial class AdvancedMenuShowcase : Control
{
    private enum Page { Main, Settings, GameSettings, DisplaySettings, Controls, Save, Load, Help }
    private enum Device { Keyboard, Controller }
    private sealed record SaveSlot(string WorldName, string PlayerName, bool HardMode, DateTime SavedAt);

    private const int SlotCount = 12;
    private static readonly StringName JumpAction = "menu_wizard_example_jump";
    private static readonly StringName InteractAction = "menu_wizard_example_interact";
    private static readonly StringName[] Actions = [JumpAction, InteractAction];

    private readonly SaveSlot[] _slots = new SaveSlot[SlotCount];
    private readonly Dictionary<MenuButton, Action> _handlers = new();
    private readonly List<StringName> _createdActions = new();
    private DynamicMenu _menu;
    private Panel _panel;
    private Page _page;
    private Page _helpParent = Page.Main;
    private string _worldName = "My World";
    private string _playerName = "Player";
    private bool _hardMode;
    private bool _highContrast;
    private string _status = "Example saves and bindings last only while this scene is open.";
    private StringName _captureAction;
    private Device _captureDevice;

    public override void _Ready()
    {
        _panel = GetNode<Panel>("MenuPanel");
        foreach (var action in Actions)
        {
            if (InputMap.HasAction(action))
                throw new InvalidOperationException($"Example input action already exists: {action}");
            InputMap.AddAction(action);
            _createdActions.Add(action);
        }

        ResetBindings();
        _menu = new DynamicMenu(GetTree(), "MenuPanel")
        {
            Padding = new MenuPadding(20, 16, 20, 16)
        };
        Callable.From(() => ShowPage(Page.Main)).CallDeferred();
    }

    public override void _ExitTree()
    {
        foreach (var action in _createdActions)
            InputMap.EraseAction(action);
    }

    public override void _Input(InputEvent input)
    {
        if (_captureAction == null)
            return;

        if (input is InputEventKey { Pressed: true, Echo: false, Keycode: Key.Escape })
        {
            _captureAction = null;
            _status = "Rebinding cancelled.";
            GetViewport().SetInputAsHandled();
            ShowPage(Page.Controls);
            return;
        }

        using var binding = NormalizeInput(input, _captureDevice);
        if (binding == null)
            return;

        Rebind(_captureAction, _captureDevice, binding);
        _captureAction = null;
        _status = "Binding updated for this example session.";
        GetViewport().SetInputAsHandled();
        ShowPage(Page.Controls);
    }

    public override void _UnhandledInput(InputEvent input)
    {
        if (input is not InputEventKey { Pressed: true, Echo: false, Keycode: Key.Escape })
            return;

        if (!_panel.Visible)
            _panel.Show();
        else if (_page == Page.Main)
            _panel.Hide();
        else
            ShowPage(_page switch
            {
                Page.Controls or Page.GameSettings or Page.DisplaySettings => Page.Settings,
                Page.Help => _helpParent,
                _ => Page.Main
            });
        GetViewport().SetInputAsHandled();
    }

    private void ShowPage(Page page)
    {
        _captureAction = null;
        _page = page;
        foreach (var child in _panel.GetChildren())
        {
            _panel.RemoveChild(child);
            child.QueueFree();
        }

        _handlers.Clear();
        _menu.Config = CreateConfig(page);
        using var theme = CreateTheme(page);
        _panel.Theme = theme;
        _menu.Entries = page switch
        {
            Page.Main => BuildMainPage(),
            Page.Settings => BuildSettingsPage(),
            Page.GameSettings => BuildGameSettingsPage(),
            Page.DisplaySettings => BuildDisplaySettingsPage(),
            Page.Controls => BuildControlsPage(),
            Page.Save => BuildSlotsPage(true),
            Page.Load => BuildSlotsPage(false),
            Page.Help => BuildHelpPage(),
            _ => throw new ArgumentOutOfRangeException(nameof(page))
        };
        _menu.GenerateMenu();
        foreach (var (entry, handler) in _handlers)
            entry.Control.Pressed += handler;

        if (page == Page.Main)
        {
            var world = (MenuInput)_menu.FindById("world");
            var player = (MenuInput)_menu.FindById("player");
            world.Control.Text = _worldName;
            player.Control.Text = _playerName;
            world.Control.TextChanged += text => _worldName = text;
            player.Control.TextChanged += text => _playerName = text;
        }
    }

    private static MenuConfig CreateConfig(Page page) => new MenuConfigBuilder()
        .WithPreset(page == Page.Controls ? MenuPreset.Compact : MenuPreset.Standard)
        .WithTitleStyle(page == Page.Main ? 32 : 26)
        .WithPadding(8, 4, 8, 4)
        .Build();

    private Theme CreateTheme(Page page)
    {
        var accent = page switch
        {
            Page.Controls => new Color(0.48f, 0.30f, 0.68f),
            Page.Save or Page.Load => new Color(0.16f, 0.42f, 0.45f),
            Page.Settings or Page.GameSettings or Page.DisplaySettings or Page.Help => new Color(0.35f, 0.30f, 0.54f),
            _ => new Color(0.16f, 0.30f, 0.47f)
        };
        if (_highContrast)
            accent = accent.Lightened(0.3f);
        var theme = new Theme();
        using var panel = new StyleBoxFlat { BgColor = accent.Darkened(0.55f) };
        using var normal = ButtonStyle(accent);
        using var hover = ButtonStyle(accent.Lightened(0.22f));
        using var pressed = ButtonStyle(accent.Darkened(0.2f));
        theme.SetStylebox("panel", "Panel", panel);
        theme.SetStylebox("normal", "Button", normal);
        theme.SetStylebox("hover", "Button", hover);
        theme.SetStylebox("pressed", "Button", pressed);
        return theme;
    }

    private static StyleBoxFlat ButtonStyle(Color color) => new()
    {
        BgColor = color,
        ContentMarginLeft = 10,
        ContentMarginTop = 8,
        ContentMarginRight = 10,
        ContentMarginBottom = 8
    };

    private List<MenuCore> Header(string title, Page? parent = null)
    {
        var entries = new List<MenuCore>
        {
            new MenuTitle { Text = new StringName(title) },
            new MenuInfo { Text = new StringName(_status) },
            new MenuSpacer { Size = 8 }
        };
        if (parent.HasValue)
            entries.Add(Button("Back", () => ShowPage(parent.Value)));
        return entries;
    }

    private MenuButton Button(string text, Action handler, bool scroll = false)
    {
        var button = new MenuButton { Text = new StringName(text), ScrollSection = scroll, Padding = new MenuPadding(2, 2, 2, 2) };
        _handlers.Add(button, handler);
        return button;
    }

    private List<MenuCore> BuildMainPage()
    {
        var entries = Header("Adventure Menu");
        entries.Add(new MenuContainer
        {
            Layout = MenuContainerLayout.Horizontal,
            ExpandVertical = false,
            Spacing = 8,
            Children =
            [
                new MenuInput { Id = "world", Text = "World", Required = true, ExpandLabel = false },
                new MenuInput { Id = "player", Text = "Player", Required = true, ExpandLabel = false }
            ]
        });
        entries.Add(new MenuContainer
        {
            Layout = MenuContainerLayout.Horizontal,
            ExpandVertical = false,
            Spacing = 8,
            Children = [Button("Save", () => ShowPage(Page.Save)), Button("Load", () => ShowPage(Page.Load))]
        });
        entries.Add(new MenuContainer
        {
            Panel = true,
            ShowBackground = true,
            BackgroundColor = new Color(0.16f, 0.24f, 0.38f),
            Padding = new MenuPadding(8, 8, 8, 8),
            ExpandVertical = false,
            Spacing = 6,
            Children =
            [
                Button("Start", StartGame),
                Button("Settings", () => ShowPage(Page.Settings)),
                Button("Help", () => ShowHelp(Page.Main))
            ]
        });
        return entries;
    }

    private List<MenuCore> BuildSettingsPage()
    {
        var entries = Header("Settings", Page.Main);
        entries.Add(new MenuInfo { Text = "Choose a settings page." });
        entries.Add(Button("Game Settings", () => ShowPage(Page.GameSettings)));
        entries.Add(Button("Display Settings", () => ShowPage(Page.DisplaySettings)));
        entries.Add(Button("Controls", () => ShowPage(Page.Controls)));
        entries.Add(Button("Help", () => ShowHelp(Page.Settings)));
        return entries;
    }

    private List<MenuCore> BuildGameSettingsPage()
    {
        var entries = Header("Game Settings", Page.Settings);
        entries.Add(new MenuInfo { Text = "Difficulty is included in example save slots." });
        entries.Add(Button(_hardMode ? "Difficulty: Hard" : "Difficulty: Normal", () =>
        {
            _hardMode = !_hardMode;
            _status = _hardMode ? "Difficulty set to Hard." : "Difficulty set to Normal.";
            ShowPage(Page.GameSettings);
        }));
        return entries;
    }

    private List<MenuCore> BuildDisplaySettingsPage()
    {
        var entries = Header("Display Settings", Page.Settings);
        entries.Add(new MenuInfo { Text = "Change the example's theme without changing the project's display settings." });
        entries.Add(Button(_highContrast ? "Contrast: High" : "Contrast: Standard", () =>
        {
            _highContrast = !_highContrast;
            _status = _highContrast ? "High-contrast theme enabled." : "Standard theme enabled.";
            ShowPage(Page.DisplaySettings);
        }));
        return entries;
    }

    private List<MenuCore> BuildControlsPage()
    {
        var entries = Header("Controls", Page.Settings);
        entries.Add(Button("Reset example bindings", () =>
        {
            ResetBindings();
            _status = "Example bindings reset.";
            ShowPage(Page.Controls);
        }));
        entries.Add(new MenuInfo { Text = "Select a binding, then press a key or controller input. Escape cancels." });
        foreach (var action in Actions)
        {
            var name = action == JumpAction ? "Jump" : "Interact";
            entries.Add(new MenuContainer
            {
                Layout = MenuContainerLayout.Horizontal,
                ExpandVertical = false,
                ScrollSection = true,
                Panel = true,
                ShowBackground = true,
                BackgroundColor = new Color(0.22f, 0.17f, 0.34f),
                Padding = new MenuPadding(6, 4, 6, 4),
                Children =
                [
                    new MenuInfo { Text = new StringName(name) },
                    Button(BindingText(action, Device.Keyboard), () => StartCapture(action, Device.Keyboard)),
                    Button(BindingText(action, Device.Controller), () => StartCapture(action, Device.Controller))
                ]
            });
        }
        return entries;
    }

    private List<MenuCore> BuildSlotsPage(bool saving)
    {
        var entries = Header(saving ? "Save Game" : "Load Game", Page.Main);
        entries.Add(new MenuInfo { Text = "Scroll to see all 12 slots. Data is kept in memory only." });
        for (var index = 0; index < _slots.Length; index++)
        {
            var slotIndex = index;
            var slot = _slots[index];
            var label = slot == null ? "Empty" : $"{slot.WorldName} - {slot.PlayerName} - {slot.SavedAt:g}";
            entries.Add(Button($"Slot {index + 1}: {label}", () => ChooseSlot(slotIndex, saving), true));
        }
        return entries;
    }

    private List<MenuCore> BuildHelpPage()
    {
        var entries = Header("Help", _helpParent);
        entries.Add(new MenuInfo { Text = "Enter a world and player name, then try saving and loading a slot." });
        entries.Add(new MenuInfo { Text = "Settings > Controls demonstrates keyboard and controller rebinding." });
        entries.Add(new MenuInfo { Text = "Escape goes back, or hides and reopens the main menu." });
        entries.Add(new MenuInfo { Text = "No game files or existing input actions are changed." });
        return entries;
    }

    private void ShowHelp(Page parent)
    {
        _helpParent = parent;
        ShowPage(Page.Help);
    }

    private void StartGame()
    {
        if (string.IsNullOrWhiteSpace(_worldName) || string.IsNullOrWhiteSpace(_playerName))
            _status = "Enter both a world and player name before starting.";
        else
            _status = $"Ready to start {_worldName} as {_playerName} ({(_hardMode ? "Hard" : "Normal")}).";
        ShowPage(Page.Main);
    }

    private void ChooseSlot(int index, bool saving)
    {
        if (saving)
        {
            if (string.IsNullOrWhiteSpace(_worldName) || string.IsNullOrWhiteSpace(_playerName))
            {
                _status = "Enter a world and player name before saving.";
                ShowPage(Page.Main);
                return;
            }
            _slots[index] = new SaveSlot(_worldName, _playerName, _hardMode, DateTime.Now);
            _status = $"Saved example slot {index + 1}.";
        }
        else if (_slots[index] is { } slot)
        {
            _worldName = slot.WorldName;
            _playerName = slot.PlayerName;
            _hardMode = slot.HardMode;
            _status = $"Loaded example slot {index + 1}.";
        }
        else
        {
            _status = $"Slot {index + 1} is empty.";
            ShowPage(Page.Load);
            return;
        }
        ShowPage(Page.Main);
    }

    private void ResetBindings()
    {
        foreach (var action in Actions)
            InputMap.ActionEraseEvents(action);
        InputMap.ActionAddEvent(JumpAction, new InputEventKey { PhysicalKeycode = Key.Space });
        InputMap.ActionAddEvent(InteractAction, new InputEventKey { PhysicalKeycode = Key.E });
        InputMap.ActionAddEvent(JumpAction, new InputEventJoypadButton { ButtonIndex = JoyButton.A });
        InputMap.ActionAddEvent(InteractAction, new InputEventJoypadButton { ButtonIndex = JoyButton.B });
    }

    private void StartCapture(StringName action, Device device)
    {
        _captureAction = action;
        _captureDevice = device;
        _status = $"Press a {device.ToString().ToLowerInvariant()} input, or Escape to cancel.";
        if (_menu.Entries[1] is MenuInfo status)
            status.Control.Text = _status;
    }

    private static InputEvent NormalizeInput(InputEvent input, Device device) => (input, device) switch
    {
        (InputEventKey { Pressed: true, Echo: false } key, Device.Keyboard) =>
            new InputEventKey { PhysicalKeycode = key.PhysicalKeycode != Key.None ? key.PhysicalKeycode : key.Keycode },
        (InputEventMouseButton { Pressed: true } mouse, Device.Keyboard)
            when mouse.ButtonIndex is MouseButton.Left or MouseButton.Right or MouseButton.Middle or MouseButton.Xbutton1 or MouseButton.Xbutton2 =>
            new InputEventMouseButton { ButtonIndex = mouse.ButtonIndex },
        (InputEventJoypadButton { Pressed: true } button, Device.Controller) =>
            new InputEventJoypadButton { ButtonIndex = button.ButtonIndex },
        (InputEventJoypadMotion motion, Device.Controller) when Mathf.Abs(motion.AxisValue) > 0.5f =>
            new InputEventJoypadMotion { Axis = motion.Axis, AxisValue = Mathf.Sign(motion.AxisValue) },
        _ => null
    };

    private static bool IsDevice(InputEvent input, Device device) => device == Device.Keyboard
        ? input is InputEventKey or InputEventMouseButton
        : input is InputEventJoypadButton or InputEventJoypadMotion;

    private static string BindingText(StringName action, Device device)
    {
        var input = InputMap.ActionGetEvents(action).FirstOrDefault(e => IsDevice(e, device));
        return input == null ? "-" : input.AsText().Replace(" (Physical)", string.Empty);
    }

    private static void Rebind(StringName action, Device device, InputEvent binding)
    {
        var previous = InputMap.ActionGetEvents(action).Where(e => IsDevice(e, device)).ToList();
        foreach (var other in Actions.Where(a => a != action))
        {
            foreach (var conflict in InputMap.ActionGetEvents(other).Where(e => IsDevice(e, device) && e.IsMatch(binding, true)).ToList())
            {
                InputMap.ActionEraseEvent(other, conflict);
                var replacement = previous.FirstOrDefault(e => !e.IsMatch(binding, true));
                if (replacement != null)
                    InputMap.ActionAddEvent(other, (InputEvent)replacement.Duplicate());
            }
        }
        foreach (var old in previous)
            InputMap.ActionEraseEvent(action, old);
        InputMap.ActionAddEvent(action, binding);
    }
}
