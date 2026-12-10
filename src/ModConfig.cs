using GameHub.ModRuntime;

namespace CJBCheatsMenu;

public sealed class ModConfig
{
    public string OpenMenuKey { get; set; } = "P";
    public bool EnableGamepadCombo { get; set; } = true;

    // Player cheats
    public bool InfiniteHealth { get; set; } = false;
    public bool InfiniteStamina { get; set; } = false;
    public int MoveSpeedBoost { get; set; } = 0;
    public bool MaxLuck { get; set; } = false;
    public bool InstantCatch { get; set; } = false;

    // Farm cheats
    public bool AutoWaterCrops { get; set; } = false;
    public bool AutoFeedAnimals { get; set; } = false;
    public bool HarvestWithScythe { get; set; } = false;

    // Time cheats
    public bool FreezeTime { get; set; } = false;
    public bool FreezeTimeIndoors { get; set; } = false;

    // Last active tab index
    public int DefaultTab { get; set; } = 0;

    public GhButton ResolveOpenMenuButton()
    {
        if (Enum.TryParse<GhButton>(OpenMenuKey, ignoreCase: true, out var parsed) && parsed != GhButton.None)
            return parsed;
        return GhButton.P;
    }
}
