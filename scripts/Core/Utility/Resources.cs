using WizardsDynamicMenu.Utility;

namespace WizardsDynamicMenu;

/// <summary>Provides runtime access to global menu configuration resources.</summary>
public static class Resources
{
    private static MenuConfig _menuConfig;

    /// <summary>Gets or sets the global menu configuration instance.</summary>
    public static MenuConfig Menu
    {
        get => _menuConfig ??= new MenuConfigBuilder().Build();
        set => _menuConfig = value;
    }
}
