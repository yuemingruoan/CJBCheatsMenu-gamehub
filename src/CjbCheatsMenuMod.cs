using GameHub.ModRuntime;
using StardewValley;

namespace CJBCheatsMenu;

public sealed class CjbCheatsMenuMod : IGameHubMod
{
    private IGameHubHost _host = null!;
    private ModConfig _config = new();
    private readonly CheatManager _cheats = new();

    public void Initialize(IGameHubHost host)
    {
        _host = host ?? throw new ArgumentNullException(nameof(host));
        ModI18n.Initialize(_host.ModDirectory);
        _config = _host.Config.Read<ModConfig>();

        _host.Events.ButtonPressed += OnButtonPressed;
        _host.Events.UpdateTicked += OnUpdateTicked;
        _host.Events.OneSecondUpdateTicked += OnOneSecondUpdateTicked;
        _host.Events.SaveLoaded += OnSaveLoaded;
        _host.Events.DayStarted += OnDayStarted;
        _host.Events.ReturnedToTitle += OnReturnedToTitle;

        _host.Console.RegisterCommand(
            "cjb_cheats",
            "Opens or closes the CJB Cheats Menu.",
            (_, _) => ToggleCheatsMenu());

        _host.Log.Info($"CJB Cheats Menu initialized (OpenMenuKey={_config.OpenMenuKey}, GamepadCombo={_config.EnableGamepadCombo}).");
    }

    public void Shutdown()
    {
        if (_host == null)
            return;

        _host.Events.ButtonPressed -= OnButtonPressed;
        _host.Events.UpdateTicked -= OnUpdateTicked;
        _host.Events.OneSecondUpdateTicked -= OnOneSecondUpdateTicked;
        _host.Events.SaveLoaded -= OnSaveLoaded;
        _host.Events.DayStarted -= OnDayStarted;
        _host.Events.ReturnedToTitle -= OnReturnedToTitle;
    }

    private void OnSaveLoaded(object? sender, GhSaveLoadedEventArgs e)
    {
        _cheats.ApplyOneSecondCheats(_config);
    }

    private void OnDayStarted(object? sender, GhDayStartedEventArgs e)
    {
        _cheats.OnDayStarted(_config);
    }

    private void OnReturnedToTitle(object? sender, GhReturnedToTitleEventArgs e)
    {
        _cheats.OnReturnedToTitle();
    }

    private void OnUpdateTicked(object? sender, GhUpdateTickedEventArgs e)
    {
        _cheats.ApplyPerTickCheats(_config);
    }

    private void OnOneSecondUpdateTicked(object? sender, GhUpdateTickedEventArgs e)
    {
        _cheats.ApplyOneSecondCheats(_config);
    }

    private void OnButtonPressed(object? sender, GhButtonEventArgs e)
    {
        if (!Game1.hasLoadedGame || Game1.player == null || Game1.eventUp)
            return;

        bool keyboardMatch = e.Button == _config.ResolveOpenMenuButton();
        bool gamepadMatch = _config.EnableGamepadCombo &&
                            ((e.Button == GhButton.ControllerY && _host.Input.IsDown(GhButton.RightShoulder)) ||
                             (e.Button == GhButton.RightShoulder && _host.Input.IsDown(GhButton.ControllerY)));

        if (!keyboardMatch && !gamepadMatch)
            return;

        if (Game1.activeClickableMenu is CheatsMenu)
        {
            Game1.exitActiveMenu();
            _host.Input.Suppress(e.Button);
            return;
        }

        if (Game1.activeClickableMenu == null)
        {
            OpenCheatsMenu();
            _host.Input.Suppress(e.Button);
        }
    }

    private void ToggleCheatsMenu()
    {
        if (!Game1.hasLoadedGame || Game1.player == null)
        {
            _host.Log.Warn("Load a save before opening CJB Cheats Menu.");
            return;
        }

        if (Game1.activeClickableMenu is CheatsMenu)
            Game1.exitActiveMenu();
        else if (Game1.activeClickableMenu == null)
            OpenCheatsMenu();
    }

    private void OpenCheatsMenu()
    {
        Game1.activeClickableMenu = new CheatsMenu(_config, _cheats, SaveConfig);
        Game1.playSound("bigSelect");
    }

    private void SaveConfig()
    {
        _host.Config.Write(_config);
    }
}
