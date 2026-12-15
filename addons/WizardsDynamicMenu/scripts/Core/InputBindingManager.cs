using Godot;
using System;
using System.Linq;
using WizardsDynamicMenu.Utility;

namespace WizardsDynamicMenu;

/// <summary>Specifies the type of input device for key binding.</summary>
public enum BindingKind
{
    Keyboard,
    Controller
}

/// <summary>Manages input key bindings with save/load functionality and rebinding capture.</summary>
public partial class InputBindingManager : Node
{
	private const string ConfigPath = "user://bindings.cfg";
	private const string Section = "input";
	private const float AxisThreshold = 0.5f;

	/// <summary>Gets the list of actions that can be rebound.</summary>
	public static readonly StringName[] RebindableActions =
	[
		"Click",
		"Right Click",
	];

	private StringName _captureAction;
	private BindingKind _captureKind;
	private Action _captureDone;
	private ulong _lastCaptureEndFrame;

	// True while listening and for the frame a capture ended, so polling code (the menu's Escape check) ignores the same press.
	/// <summary>Gets whether the input manager is currently busy capturing or just finished capturing a binding.</summary>
	public bool IsBusy => _captureAction != null || _lastCaptureEndFrame == Engine.GetProcessFrames();

	/// <summary>Initializes the input binding manager and loads saved bindings.</summary>
	public override void _Ready()
	{
		ProcessMode = ProcessModeEnum.Always;
		Load();
	}

	/// <summary>Starts capturing input for rebinding the specified action.</summary>
	public void StartCapture(StringName action, BindingKind kind, Action done)
	{
		CancelCapture();
		_captureAction = action;
		_captureKind = kind;
		_captureDone = done;
	}

	/// <summary>Cancels the current input capture if one is active.</summary>
	public void CancelCapture()
	{
		if (_captureAction != null)
		{
			EndCapture();
		}
	}

	private void EndCapture()
	{
		var done = _captureDone;
		_captureAction = null;
		_captureDone = null;
		_lastCaptureEndFrame = Engine.GetProcessFrames();
		done?.Invoke();
	}

	/// <summary>Processes input events for binding capture.</summary>
	public override void _Input(InputEvent e)
	{
		if (_captureAction == null)
		{
			return;
		}

		if (e is InputEventKey { Pressed: true, Echo: false, Keycode: Key.Escape })
		{
			GetViewport().SetInputAsHandled();
			EndCapture();
			return;
		}

		var normalized = Normalize(e, _captureKind);
		if (normalized == null)
		{
			return;
		}

		Rebind(_captureAction, normalized, _captureKind);
		GetViewport().SetInputAsHandled();
		EndCapture();
	}

	private static InputEvent Normalize(InputEvent e, BindingKind kind)
	{
		if (kind == BindingKind.Keyboard)
		{
			if (e is InputEventKey { Pressed: true, Echo: false } key)
			{
				var physical = key.PhysicalKeycode != Key.None ? key.PhysicalKeycode : key.Keycode;
				return new InputEventKey { PhysicalKeycode = physical, Device = -1 };
			}

			if (e is InputEventMouseButton { Pressed: true } mouse
				&& mouse.ButtonIndex is MouseButton.Left or MouseButton.Right or MouseButton.Middle or MouseButton.Xbutton1 or MouseButton.Xbutton2)
			{
				return new InputEventMouseButton { ButtonIndex = mouse.ButtonIndex, Device = -1 };
			}

			return null;
		}

		if (e is InputEventJoypadButton { Pressed: true } button)
		{
			return new InputEventJoypadButton { ButtonIndex = button.ButtonIndex, Device = -1 };
		}

		if (e is InputEventJoypadMotion motion && Mathf.Abs(motion.AxisValue) > AxisThreshold)
		{
			return new InputEventJoypadMotion { Axis = motion.Axis, AxisValue = Mathf.Sign(motion.AxisValue), Device = -1 };
		}

		return null;
	}

	private static bool IsKind(InputEvent e, BindingKind kind) => kind == BindingKind.Keyboard
		? e is InputEventKey or InputEventMouseButton
		: e is InputEventJoypadButton or InputEventJoypadMotion;

	/// <summary>Rebinds the specified action to a new input event, handling conflicts with existing bindings.</summary>
	public void Rebind(StringName action, InputEvent newEvent, BindingKind kind)
	{
		var previous = InputMap.ActionGetEvents(action).Where(ev => IsKind(ev, kind)).ToList();

		// An action already using this input swaps with the one being rebound, so nothing silently loses its binding.
		foreach (var other in RebindableActions.Where(a => a != action))
		{
			foreach (var clash in InputMap.ActionGetEvents(other).Where(ev => IsKind(ev, kind) && ev.IsMatch(newEvent, true)).ToList())
			{
				InputMap.ActionEraseEvent(other, clash);
				var replacement = previous.FirstOrDefault(p => !p.IsMatch(newEvent, true));
				if (replacement != null)
				{
					InputMap.ActionAddEvent(other, (InputEvent)replacement.Duplicate());
				}
			}
		}

		foreach (var old in previous)
		{
			InputMap.ActionEraseEvent(action, old);
		}

		InputMap.ActionAddEvent(action, newEvent);
		Save();
	}

	/// <summary>Gets a formatted string describing the input events bound to an action.</summary>
	public string GetEventText(StringName action, BindingKind kind)
	{
		var texts = InputMap.ActionGetEvents(action).Where(ev => IsKind(ev, kind)).Select(Describe).ToList();
		return texts.Count == 0 ? "-" : string.Join(", ", texts);
	}

	private static string Describe(InputEvent e) => e switch
	{
		InputEventJoypadButton b => $"Button {(int)b.ButtonIndex}",
		InputEventJoypadMotion m => $"Axis {(int)m.Axis} {(m.AxisValue < 0 ? "-" : "+")}",
		_ => e.AsText().Replace(" (Physical)", string.Empty),
	};

	/// <summary>Resets all input bindings to the project defaults.</summary>
	public void ResetToDefaults()
	{
		CancelCapture();
		InputMap.LoadFromProjectSettings();
		Save();
	}

	private void Save()
	{
		var cfg = new ConfigFile();
		foreach (var action in RebindableActions)
		{
			cfg.SetValue(Section, action, new Godot.Collections.Array<InputEvent>(InputMap.ActionGetEvents(action)));
		}
		cfg.Save(ConfigPath);
	}

	private void Load()
	{
		var cfg = new ConfigFile();
		if (cfg.Load(ConfigPath) != Error.Ok)
		{
			return;
		}

		foreach (var key in cfg.GetSectionKeys(Section))
		{
			var action = new StringName(key);
			if (!InputMap.HasAction(action) || !RebindableActions.Contains(action))
			{
				continue;
			}

			var events = cfg.GetValue(Section, key).AsGodotArray<InputEvent>();
			InputMap.ActionEraseEvents(action);
			foreach (var ev in events)
			{
				if (ev != null)
				{
					InputMap.ActionAddEvent(action, ev);
				}
			}
		}
	}
}
