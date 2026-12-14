using Godot;
using System;
using System.Collections.Generic;
using WizardsDynamicMenu;
using WizardsDynamicMenu.Utility;

namespace WizardsDynamicMenu.Examples;

/// <summary>
/// NestedMenuExample demonstrates menus nested three levels deep:
/// Level 1 (Settings) -> Level 2 (category) -> Level 3 (side-by-side detail page).
/// Level 3 uses a horizontal MenuContainer: action buttons on the left, a list of items on the right.
/// Navigation swaps the active menu panel and keeps a history stack for Back.
/// </summary>
public partial class NestedMenuShowcase : Node2D
{
    private static readonly Dictionary<string, (string Title, string[] Actions, (string Name, string[] Options)[] Items)> Details = new()
    {
        ["display"] = ("Resolution", ["Apply", "Revert"],
        [
            ("Resolution", ["1280 x 720", "1920 x 1080", "2560 x 1440", "3840 x 2160"]),
            ("Mode", ["Windowed", "Fullscreen", "Borderless"]),
            ("VSync", ["On", "Off"]),
            ("Quality", ["Low", "Medium", "High", "Ultra"]),
        ]),
        ["audio"] = ("Mixer", ["Apply", "Reset Levels"],
        [
            ("Master", ["100%", "80%", "60%", "40%", "20%", "Muted"]),
            ("Music", ["100%", "80%", "60%", "40%", "20%", "Muted"]),
            ("Effects", ["100%", "80%", "60%", "40%", "20%", "Muted"]),
            ("Voice", ["100%", "80%", "60%", "40%", "20%", "Muted"]),
        ]),
        ["game"] = ("Preferences", ["Apply", "Reset Prefs"],
        [
            ("Difficulty", ["Normal", "Easy", "Hard", "Nightmare"]),
            ("Monster Spawn", ["Normal", "Low", "High", "Swarm"]),
            ("Permadeath", ["Off", "On"]),
            ("Autosave", ["5 min", "10 min", "Off"]),
            ("Tutorial Hints", ["On", "Off"]),
        ]),
    };

    private readonly Dictionary<string, int> _choices = new();
    private readonly Dictionary<string, Action> _handlers = new();
    private DynamicMenu _menu;
    private readonly Stack<Action> _history = new();
    private Action _current;
    private int _pageCounter;
    private string _category = "display";

    public override void _Ready() => Show(ShowSettings);

    // Replaces the visible menu with a new page built by the given builder.
    private void Show(Action builder, bool remember = false)
    {
        if (remember && _current != null)
            _history.Push(_current);
        _current = builder;
        _menu?.MenuExit();
        builder();
    }

    private void Build(string title, List<MenuCore> entries, Vector2 size)
    {
        string name = $"NestedMenu{_pageCounter++}";
        var panel = new Panel { Name = new StringName(name) };
        panel.SetAnchorsPreset(Control.LayoutPreset.Center);
        panel.CustomMinimumSize = size;
        GetTree().CurrentScene.AddChild(panel);

        var config = new MenuConfigBuilder()
            .WithPreset(MenuPreset.Spacious)
            .WithPadding(20, 20, 20, 20)
            .WithColors(title: Colors.LightGreen, text: Colors.White)
            .WithTitle(title)
            .Build();

        entries.Insert(0, new MenuSpacer { Size = 16 });
        entries.Insert(0, new MenuTitle { Text = new StringName(title) });
        _menu = new DynamicMenu(GetTree(), name, config: config)
        {
            Padding = new MenuPadding(20, 20, 20, 20),
            Entries = entries
        };
        _menu.GenerateMenu();

        foreach (var (id, handler) in _handlers)
            if (_menu.FindById(id)?.Control is BaseButton button)
                button.Pressed += handler;
        _handlers.Clear();
    }

    private MenuButton Button(string id, string text, string handler) => new()
    {
        Id = id,
        Text = new StringName(text),
        Binding = new StringName(handler),
        Caller = this,
        Signal = Godot.Button.SignalName.Pressed
    };

    private MenuContainer Column(params MenuCore[] children) => new()
    {
        Layout = MenuContainerLayout.Vertical,
        ExpandVertical = false,
        Spacing = 8,
        Children = [.. children]
    };

    // Level 1: top-level settings categories.
    private void ShowSettings() => Build("Settings",
    [
        Column(
            Button("display", "Display Settings", nameof(OnDisplayPressed)),
            Button("audio", "Audio Settings", nameof(OnAudioPressed)),
            Button("game", "Game Settings", nameof(OnGamePressed))),
        new MenuSpacer { Size = 16 },
        new MenuContainer
        {
            Layout = MenuContainerLayout.Horizontal,
            ExpandVertical = false,
            Spacing = 12,
            Children =
            [
                Button("reset", "Reset to Defaults", nameof(OnResetPressed)),
                Button("back", "Back", nameof(OnBackPressed)),
            ]
        },
    ], new Vector2(600, 500));

    // Level 2: a category page that leads to the level 3 detail page.
    private void ShowCategory()
    {
        string label = char.ToUpper(_category[0]) + _category[1..];
        Build($"{label} Settings",
        [
            new MenuInfo { Text = new StringName($"Choose a {label.ToLower()} option") },
            new MenuSpacer { Size = 8 },
            Column(
                Button("detail", $"{Details[_category].Title}...", nameof(OnDetailPressed)),
                Button("defaults", $"Restore {label} Defaults", nameof(OnCategoryDefaultsPressed))),
            new MenuSpacer { Size = 16 },
            Button("back", "Back", nameof(OnBackPressed)),
        ], new Vector2(600, 500));
    }

    // Level 3: side-by-side layout, 2 buttons on the left and a list on the right.
    private void ShowDetail()
    {
        var (title, actions, items) = Details[_category];
        var list = new List<MenuCore>();
        for (int i = 0; i < items.Length; i++)
        {
            string key = $"{_category}:{i}";
            var (name, options) = items[i];
            string id = $"value{i}";
            _choices.TryGetValue(key, out int selected);
            _handlers[id] = () =>
            {
                _choices[key] = (selected + 1) % options.Length;
                Show(ShowDetail);
            };
            list.Add(new MenuContainer
            {
                Layout = MenuContainerLayout.Horizontal,
                ExpandVertical = false,
                Spacing = 8,
                Children =
                [
                    new MenuInfo { Text = new StringName(name), Alignment = HorizontalAlignment.Left },
                    new MenuButton { Id = id, Text = new StringName(options[selected]), Padding = new MenuPadding(2, 2, 2, 2) },
                ]
            });
        }

        Build(title,
        [
            new MenuContainer
            {
                Layout = MenuContainerLayout.Horizontal,
                ExpandVertical = false,
                Spacing = 20,
                Children =
                [
                    new MenuContainer
                    {
                        Layout = MenuContainerLayout.Vertical,
                        ExpandVertical = false,
                        Spacing = 8,
                        Children =
                        [
                            Button("action1", actions[0], nameof(OnActionPressed)),
                            Button("action2", actions[1], nameof(OnRevertPressed)),
                        ]
                    },
                    new MenuContainer
                    {
                        Layout = MenuContainerLayout.Vertical,
                        ExpandVertical = false,
                        Spacing = 4,
                        Panel = true,
                        ShowBackground = true,
                        BackgroundColor = new Color(0, 0, 0, 0.35f),
                        Children = list
                    },
                ]
            },
            new MenuSpacer { Size = 16 },
            Button("back", "Back", nameof(OnBackPressed)),
        ], new Vector2(700, 500));
    }

    private void Open(string category)
    {
        _category = category;
        Show(ShowCategory, remember: true);
    }

    private void OnDisplayPressed() => Open("display");
    private void OnAudioPressed() => Open("audio");
    private void OnGamePressed() => Open("game");
    private void OnDetailPressed() => Show(ShowDetail, remember: true);
    private void OnActionPressed() => GD.Print($"{_category}: action pressed");
    private void OnRevertPressed()
    {
        foreach (string key in new List<string>(_choices.Keys))
            if (key.StartsWith(_category + ":"))
                _choices.Remove(key);
        Show(ShowDetail);
    }

    private void OnCategoryDefaultsPressed() => GD.Print($"{_category}: defaults restored");
    private void OnResetPressed() => GD.Print("Settings reset to defaults");

    private void OnBackPressed()
    {
        if (_history.Count == 0)
        {
            GD.Print("Already at the top-level menu");
            return;
        }
        Show(_history.Pop());
    }
}
