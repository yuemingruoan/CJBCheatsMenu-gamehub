using Microsoft.Xna.Framework;
using StardewValley;
using StardewValley.Buffs;
using StardewValley.Menus;
using StardewValley.Objects;
using StardewValley.TerrainFeatures;
using StardewValley.Tools;

namespace CJBCheatsMenu;

internal sealed class CheatManager
{
    private const string SpeedBuffId = "com.gamehub.stardew.cjb.speed";
    private const string LuckBuffId = "com.gamehub.stardew.cjb.luck";

    private double? _savedDailyLuck;
    private bool _wasScytheSwinging;

    public void ApplyPerTickCheats(ModConfig config)
    {
        if (!Game1.hasLoadedGame || Game1.player == null)
            return;

        Farmer player = Game1.player;

        if (config.InfiniteHealth && player.health < player.maxHealth)
            player.health = player.maxHealth;

        if (config.InfiniteStamina && player.Stamina < player.MaxStamina)
            player.Stamina = player.MaxStamina;

        if (config.FreezeTime || (config.FreezeTimeIndoors && Game1.currentLocation != null && !Game1.currentLocation.IsOutdoors))
        {
            Game1.gameTimeInterval = 0;
        }

        if (config.InstantCatch && Game1.activeClickableMenu is BobberBar bar)
        {
            bar.bobberInBar = true;
            bar.distanceFromCatching = 1f;
            if (bar.treasure)
            {
                bar.treasureCaught = true;
                bar.treasureCatchLevel = 1f;
            }
        }

        if (config.HarvestWithScythe)
            ProcessScytheHarvest(player);
        else
            _wasScytheSwinging = false;
    }

    public void ApplyOneSecondCheats(ModConfig config)
    {
        if (!Game1.hasLoadedGame || Game1.player == null)
            return;

        SyncSpeedBuff(config);
        SyncLuckCheat(config);

        if (config.AutoWaterCrops)
            WaterAllCrops(notify: false);

        if (config.AutoFeedAnimals)
            FeedAllAnimals(notify: false);
    }

    public void OnDayStarted(ModConfig config)
    {
        _savedDailyLuck = null;
        ApplyOneSecondCheats(config);
    }

    public void OnReturnedToTitle()
    {
        _savedDailyLuck = null;
        _wasScytheSwinging = false;
    }

    public void SyncSpeedBuff(ModConfig config)
    {
        if (!Game1.hasLoadedGame || Game1.player == null)
            return;

        int speed = Math.Clamp(config.MoveSpeedBoost, 0, 10);
        var buffs = Game1.player.buffs;
        if (speed <= 0)
        {
            if (buffs.IsApplied(SpeedBuffId))
                buffs.Remove(SpeedBuffId);
            return;
        }

        if (buffs.AppliedBuffs.TryGetValue(SpeedBuffId, out var existing) &&
            Math.Abs(existing.effects.Speed.Value - speed) < 0.01f)
        {
            return;
        }

        var effects = new BuffEffects();
        effects.Speed.Value = speed;
        var buff = new Buff(
            id: SpeedBuffId,
            source: "CJB Cheats Menu",
            displaySource: "CJB Cheats Menu",
            duration: Buff.ENDLESS,
            iconTexture: null,
            iconSheetIndex: -1,
            effects: effects,
            isDebuff: false,
            displayName: "Speed Boost",
            description: $"+{speed} movement speed")
        {
            visible = false
        };
        buffs.Apply(buff);
    }

    public void SyncLuckCheat(ModConfig config)
    {
        if (!Game1.hasLoadedGame || Game1.player == null)
            return;

        var player = Game1.player;
        if (config.MaxLuck)
        {
            _savedDailyLuck ??= player.team.sharedDailyLuck.Value;
            player.team.sharedDailyLuck.Value = 0.12;

            if (!player.buffs.IsApplied(LuckBuffId))
            {
                var effects = new BuffEffects();
                effects.LuckLevel.Value = 10f;
                var buff = new Buff(
                    id: LuckBuffId,
                    source: "CJB Cheats Menu",
                    displaySource: "CJB Cheats Menu",
                    duration: Buff.ENDLESS,
                    iconTexture: null,
                    iconSheetIndex: -1,
                    effects: effects,
                    isDebuff: false,
                    displayName: "Max Luck",
                    description: "+10 Luck")
                {
                    visible = false
                };
                player.buffs.Apply(buff);
            }
        }
        else
        {
            if (_savedDailyLuck.HasValue)
            {
                player.team.sharedDailyLuck.Value = _savedDailyLuck.Value;
                _savedDailyLuck = null;
            }
            if (player.buffs.IsApplied(LuckBuffId))
                player.buffs.Remove(LuckBuffId);
        }
    }

    public static void AddMoney(int amount)
    {
        if (!Game1.hasLoadedGame || Game1.player == null)
            return;

        Game1.player.Money = Math.Max(0, Game1.player.Money + amount);
        Game1.playSound("coin");
        Game1.addHUDMessage(HUDMessage.ForCornerTextbox($"Added +{amount:N0}g (Total: {Game1.player.Money:N0}g)"));
    }

    public static int WaterAllCrops(bool notify)
    {
        if (!Game1.hasLoadedGame)
            return 0;

        int watered = 0;
        Utility.ForEachLocation(loc =>
        {
            foreach (var tf in loc.terrainFeatures.Values)
            {
                if (tf is HoeDirt dirt && dirt.crop != null && !dirt.crop.dead.Value && dirt.state.Value != HoeDirt.watered)
                {
                    dirt.state.Value = HoeDirt.watered;
                    watered++;
                }
            }

            foreach (var obj in loc.Objects.Values)
            {
                if (obj is IndoorPot pot && pot.hoeDirt.Value is HoeDirt potDirt && potDirt.crop != null && !potDirt.crop.dead.Value)
                {
                    if (potDirt.state.Value != HoeDirt.watered)
                    {
                        pot.Water();
                        watered++;
                    }
                }
            }

            return true;
        });

        if (notify)
        {
            Game1.playSound("wateringCan");
            Game1.addHUDMessage(HUDMessage.ForCornerTextbox($"Watered {watered} crop tile(s)."));
        }

        return watered;
    }

    public static int FeedAllAnimals(bool notify)
    {
        if (!Game1.hasLoadedGame)
            return 0;

        int fedHouses = 0;
        int fedAnimals = 0;

        Utility.ForEachLocation(loc =>
        {
            if (loc is AnimalHouse house)
            {
                house.feedAllAnimals();
                fedHouses++;
            }

            foreach (var animal in loc.Animals.Values)
            {
                if (animal.fullness.Value < 255)
                {
                    animal.fullness.Value = 255;
                    fedAnimals++;
                }
            }

            return true;
        });

        if (notify)
        {
            Game1.playSound("dwop");
            Game1.addHUDMessage(HUDMessage.ForCornerTextbox($"Fed animals across {fedHouses} barn/coop(s) ({fedAnimals} topped up)."));
        }

        return fedAnimals;
    }

    public static int GrowAllCrops()
    {
        if (!Game1.hasLoadedGame)
            return 0;

        int grown = 0;
        Utility.ForEachLocation(loc =>
        {
            foreach (var tf in loc.terrainFeatures.Values)
            {
                if (tf is HoeDirt dirt && dirt.crop != null && !dirt.crop.dead.Value && !dirt.readyForHarvest())
                {
                    dirt.crop.growCompletely();
                    grown++;
                }
            }

            foreach (var obj in loc.Objects.Values)
            {
                if (obj is IndoorPot pot && pot.hoeDirt.Value is HoeDirt potDirt && potDirt.crop != null && !potDirt.crop.dead.Value && !potDirt.readyForHarvest())
                {
                    potDirt.crop.growCompletely();
                    grown++;
                }
            }

            return true;
        });

        Game1.playSound("yoba");
        Game1.addHUDMessage(HUDMessage.ForCornerTextbox($"Instantly matured {grown} crop(s)."));
        return grown;
    }

    public static int GrowAllTrees()
    {
        if (!Game1.hasLoadedGame)
            return 0;

        int grown = 0;
        Utility.ForEachLocation(loc =>
        {
            foreach (var tf in loc.terrainFeatures.Values)
            {
                if (tf is Tree tree && !tree.stump.Value && tree.growthStage.Value < Tree.treeStage)
                {
                    tree.growthStage.Value = Tree.treeStage;
                    grown++;
                }
                else if (tf is FruitTree ft)
                {
                    bool changed = false;
                    if (ft.daysUntilMature.Value > 0 || ft.growthStage.Value < FruitTree.treeStage)
                    {
                        ft.daysUntilMature.Value = 0;
                        ft.growthStage.Value = FruitTree.treeStage;
                        changed = true;
                    }
                    if (ft.IsInSeasonHere() && ft.fruit.Count < FruitTree.maxFruitsOnTrees)
                    {
                        while (ft.fruit.Count < FruitTree.maxFruitsOnTrees && ft.TryAddFruit())
                            changed = true;
                    }
                    if (changed)
                        grown++;
                }
            }

            return true;
        });

        Game1.playSound("leafrustle");
        Game1.addHUDMessage(HUDMessage.ForCornerTextbox($"Instantly grew {grown} tree(s)."));
        return grown;
    }

    private void ProcessScytheHarvest(Farmer player)
    {
        bool swingingScythe = player.UsingTool && player.CurrentTool is MeleeWeapon weapon && weapon.isScythe();
        if (!swingingScythe)
        {
            _wasScytheSwinging = false;
            return;
        }

        if (_wasScytheSwinging)
            return;

        _wasScytheSwinging = true;
        var loc = Game1.currentLocation;
        if (loc == null)
            return;

        Point center = player.TilePoint;
        for (int dx = -2; dx <= 2; dx++)
        {
            for (int dy = -2; dy <= 2; dy++)
            {
                var tile = new Vector2(center.X + dx, center.Y + dy);
                if (loc.terrainFeatures.TryGetValue(tile, out var tf) && tf is HoeDirt dirt && dirt.readyForHarvest() && dirt.crop != null)
                {
                    if (dirt.crop.harvest((int)tile.X, (int)tile.Y, dirt, null, isForcedScytheHarvest: true))
                    {
                        if (!dirt.crop.RegrowsAfterHarvest())
                            dirt.destroyCrop(showAnimation: false);
                    }
                }
            }
        }
    }

    public static void AdjustTimeHours(int deltaHours)
    {
        if (!Game1.hasLoadedGame)
            return;

        int current = Game1.timeOfDay;
        int hours = current / 100;
        int minutes = current % 100;
        int nextHours = Math.Clamp(hours + deltaHours, 6, 25);
        int targetTime = nextHours * 100 + minutes;
        SetTimeOfDay(targetTime);
    }

    public static void SetTimeOfDay(int timeOfDay)
    {
        if (!Game1.hasLoadedGame)
            return;

        int clamped = Math.Clamp(timeOfDay, 600, 2550);
        int mins = clamped % 100;
        if (mins >= 60)
            clamped = (clamped / 100) * 100 + 50;

        Game1.timeOfDay = clamped;
        Game1.gameTimeInterval = 0;
        Game1.playSound("bigSelect");
        Game1.addHUDMessage(HUDMessage.ForCornerTextbox($"Time set to {Game1.getTimeOfDayString(Game1.timeOfDay)}"));
    }

    public static bool TryWarp(string locationName, int tileX, int tileY, int facingDirection, string label)
    {
        if (!Game1.hasLoadedGame || Game1.player == null)
            return false;

        var target = Game1.getLocationFromName(locationName);
        if (target == null)
        {
            Game1.playSound("cancel");
            Game1.addHUDMessage(HUDMessage.ForCornerTextbox($"Location '{label}' is not available yet."));
            return false;
        }

        Game1.exitActiveMenu();
        Game1.warpFarmer(locationName, tileX, tileY, facingDirection);
        Game1.playSound("wand");
        return true;
    }

    public static string GetTomorrowWeather()
    {
        if (!Game1.hasLoadedGame)
            return Game1.weather_sunny;

        string contextId = Game1.currentLocation?.GetLocationContextId() ?? "Default";
        var weather = Game1.netWorldState?.Value?.GetWeatherForLocation(contextId);
        if (weather != null && !string.IsNullOrWhiteSpace(weather.WeatherForTomorrow))
            return weather.WeatherForTomorrow;

        return Game1.weatherForTomorrow ?? Game1.weather_sunny;
    }

    public static string GetTodayWeather()
    {
        if (!Game1.hasLoadedGame)
            return Game1.weather_sunny;

        string contextId = Game1.currentLocation?.GetLocationContextId() ?? "Default";
        var weather = Game1.netWorldState?.Value?.GetWeatherForLocation(contextId);
        if (weather != null && !string.IsNullOrWhiteSpace(weather.Weather))
            return weather.Weather;

        return Game1.weather_sunny;
    }

    public static void SetTomorrowWeather(string weatherId, string displayLabel)
    {
        if (!Game1.hasLoadedGame)
            return;

        string contextId = Game1.currentLocation?.GetLocationContextId() ?? "Default";
        if (string.Equals(contextId, "Default", StringComparison.OrdinalIgnoreCase))
            Game1.weatherForTomorrow = weatherId;

        var locWeather = Game1.netWorldState?.Value?.GetWeatherForLocation(contextId);
        if (locWeather != null)
            locWeather.WeatherForTomorrow = weatherId;

        Game1.playSound("drumkit6");
        Game1.addHUDMessage(HUDMessage.ForCornerTextbox($"Tomorrow's weather ({contextId}): {displayLabel}"));
    }

    public static string FormatWeatherName(string weatherId) => weatherId switch
    {
        "Sun" => "Sunny",
        "Rain" => "Rain",
        "Storm" => "Storm (Lightning)",
        "Snow" => "Snow",
        "Wind" => "Windy / Debris",
        "GreenRain" => "Green Rain",
        "Festival" => "Festival",
        "Wedding" => "Wedding",
        _ => string.IsNullOrWhiteSpace(weatherId) ? "Sunny" : weatherId
    };
}
