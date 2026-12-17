using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using StardewValley;
using StardewValley.BellsAndWhistles;
using StardewValley.Menus;

namespace CJBCheatsMenu;

internal sealed class CheatsMenu : IClickableMenu
{
    private enum CheatTab
    {
        Player = 0,
        Farm = 1,
        Time = 2,
        Warps = 3,
        Weather = 4
    }

    private sealed class MenuControl
    {
        public string Label { get; init; } = "";
        public Rectangle Bounds { get; init; }
        public Func<bool>? IsChecked { get; init; }
        public Func<bool>? IsHighlighted { get; init; }
        public Action OnClick { get; init; } = static () => { };
        public bool IsToggle { get; init; }
    }

    private static readonly string[] TabNames = { "Player", "Farm", "Time", "Warps", "Weather" };

    private readonly ModConfig _config;
    private readonly CheatManager _cheats;
    private readonly Action _saveConfig;

    private CheatTab _currentTab;
    private readonly List<(CheatTab Tab, Rectangle Bounds, string Label)> _tabs = new();
    private readonly List<MenuControl> _controls = new();
    private int _hoveredControlIndex = -1;
    private int _hoveredTabIndex = -1;

    private const int MenuWidth = 820;
    private const int MenuHeight = 580;

    public CheatsMenu(ModConfig config, CheatManager cheats, Action saveConfig)
        : base(0, 0, MenuWidth, MenuHeight, showUpperRightCloseButton: true)
    {
        _config = config;
        _cheats = cheats;
        _saveConfig = saveConfig;
        _currentTab = (CheatTab)Math.Clamp(config.DefaultTab, 0, TabNames.Length - 1);

        Recenter();
        RebuildLayout();
    }

    private void Recenter()
    {
        Vector2 topLeft = Utility.getTopLeftPositionForCenteringOnScreen(MenuWidth, MenuHeight);
        xPositionOnScreen = (int)topLeft.X;
        yPositionOnScreen = Math.Max(48, (int)topLeft.Y + 12);
        initializeUpperRightCloseButton();
    }

    public override void gameWindowSizeChanged(Rectangle oldBounds, Rectangle newBounds)
    {
        base.gameWindowSizeChanged(oldBounds, newBounds);
        Recenter();
        RebuildLayout();
    }

    private void RebuildLayout()
    {
        _tabs.Clear();
        _controls.Clear();

        // Top tabs bar
        int tabWidth = 148;
        int tabHeight = 48;
        int tabStartX = xPositionOnScreen + 24;
        int tabY = yPositionOnScreen - tabHeight + 8;

        for (int i = 0; i < TabNames.Length; i++)
        {
            _tabs.Add(((CheatTab)i, new Rectangle(tabStartX + i * (tabWidth + 8), tabY, tabWidth, tabHeight), TabNames[i]));
        }

        int contentX = xPositionOnScreen + 36;
        int contentY = yPositionOnScreen + 86;
        int fullWidth = width - 72;

        switch (_currentTab)
        {
            case CheatTab.Player:
                BuildPlayerTab(contentX, contentY, fullWidth);
                break;
            case CheatTab.Farm:
                BuildFarmTab(contentX, contentY, fullWidth);
                break;
            case CheatTab.Time:
                BuildTimeTab(contentX, contentY, fullWidth);
                break;
            case CheatTab.Warps:
                BuildWarpsTab(contentX, contentY, fullWidth);
                break;
            case CheatTab.Weather:
                BuildWeatherTab(contentX, contentY, fullWidth);
                break;
        }
    }

    private void BuildPlayerTab(int x, int y, int w)
    {
        int rowH = 52;
        int curY = y;

        AddToggle(x, curY, w, "Infinite Health", () => _config.InfiniteHealth, () =>
        {
            _config.InfiniteHealth = !_config.InfiniteHealth;
            if (_config.InfiniteHealth && Game1.player != null)
                Game1.player.health = Game1.player.maxHealth;
            _saveConfig();
        });
        curY += rowH;

        AddToggle(x, curY, w, "Infinite Stamina", () => _config.InfiniteStamina, () =>
        {
            _config.InfiniteStamina = !_config.InfiniteStamina;
            if (_config.InfiniteStamina && Game1.player != null)
                Game1.player.Stamina = Game1.player.MaxStamina;
            _saveConfig();
        });
        curY += rowH;

        AddToggle(x, curY, w, "Max Daily Luck (+10 Luck Buff & Max Fortune)", () => _config.MaxLuck, () =>
        {
            _config.MaxLuck = !_config.MaxLuck;
            _cheats.SyncLuckCheat(_config);
            _saveConfig();
        });
        curY += rowH;

        AddToggle(x, curY, w, "Instant Catch (Fishing Minigame)", () => _config.InstantCatch, () =>
        {
            _config.InstantCatch = !_config.InstantCatch;
            _saveConfig();
        });
        curY += rowH + 10;

        // Movement speed stepper row
        int btnW = 68;
        AddButton(x + 340, curY, btnW, 44, "-1", () =>
        {
            _config.MoveSpeedBoost = Math.Max(0, _config.MoveSpeedBoost - 1);
            _cheats.SyncSpeedBuff(_config);
            _saveConfig();
        });
        AddButton(x + 420, curY, btnW, 44, "+1", () =>
        {
            _config.MoveSpeedBoost = Math.Min(10, _config.MoveSpeedBoost + 1);
            _cheats.SyncSpeedBuff(_config);
            _saveConfig();
        });
        AddButton(x + 500, curY, 100, 44, "Reset", () =>
        {
            _config.MoveSpeedBoost = 0;
            _cheats.SyncSpeedBuff(_config);
            _saveConfig();
        });
        curY += 64;

        // Money buttons row
        int halfW = (w - 20) / 2;
        AddButton(x, curY, halfW, 50, "Add +10,000g", () => CheatManager.AddMoney(10_000));
        AddButton(x + halfW + 20, curY, halfW, 50, "Add +100,000g", () => CheatManager.AddMoney(100_000));
    }

    private void BuildFarmTab(int x, int y, int w)
    {
        int rowH = 54;
        int curY = y;

        AddToggle(x, curY, w, "Auto-Water All Crops (Continuous)", () => _config.AutoWaterCrops, () =>
        {
            _config.AutoWaterCrops = !_config.AutoWaterCrops;
            if (_config.AutoWaterCrops)
                CheatManager.WaterAllCrops(notify: true);
            _saveConfig();
        });
        curY += rowH;

        AddToggle(x, curY, w, "Auto-Feed All Animals (Coops & Barns)", () => _config.AutoFeedAnimals, () =>
        {
            _config.AutoFeedAnimals = !_config.AutoFeedAnimals;
            if (_config.AutoFeedAnimals)
                CheatManager.FeedAllAnimals(notify: true);
            _saveConfig();
        });
        curY += rowH;

        AddToggle(x, curY, w, "Harvest All Crops With Scythe", () => _config.HarvestWithScythe, () =>
        {
            _config.HarvestWithScythe = !_config.HarvestWithScythe;
            _saveConfig();
        });
        curY += rowH + 18;

        int halfW = (w - 20) / 2;
        AddButton(x, curY, halfW, 54, "Water All Crops Now", () => CheatManager.WaterAllCrops(notify: true));
        AddButton(x + halfW + 20, curY, halfW, 54, "Feed All Animals Now", () => CheatManager.FeedAllAnimals(notify: true));
        curY += 70;

        AddButton(x, curY, halfW, 54, "Instant Grow All Crops", () => CheatManager.GrowAllCrops());
        AddButton(x + halfW + 20, curY, halfW, 54, "Instant Grow All Trees", () => CheatManager.GrowAllTrees());
    }

    private void BuildTimeTab(int x, int y, int w)
    {
        int curY = y + 48;

        AddToggle(x, curY, w, "Freeze Time Everywhere", () => _config.FreezeTime, () =>
        {
            _config.FreezeTime = !_config.FreezeTime;
            _saveConfig();
        });
        curY += 54;

        AddToggle(x, curY, w, "Freeze Time Indoors Only", () => _config.FreezeTimeIndoors, () =>
        {
            _config.FreezeTimeIndoors = !_config.FreezeTimeIndoors;
            _saveConfig();
        });
        curY += 72;

        int halfW = (w - 20) / 2;
        AddButton(x, curY, halfW, 52, "-1 Hour", () => CheatManager.AdjustTimeHours(-1));
        AddButton(x + halfW + 20, curY, halfW, 52, "+1 Hour", () => CheatManager.AdjustTimeHours(1));
        curY += 72;

        int colW = (w - 20) / 2;
        AddButton(x, curY, colW, 52, "Set Morning (6:00 AM)", () => CheatManager.SetTimeOfDay(600));
        AddButton(x + colW + 20, curY, colW, 52, "Set Noon (12:00 PM)", () => CheatManager.SetTimeOfDay(1200));
        curY += 68;

        AddButton(x, curY, colW, 52, "Set Evening (6:00 PM)", () => CheatManager.SetTimeOfDay(1800));
        AddButton(x + colW + 20, curY, colW, 52, "Set Night (10:00 PM)", () => CheatManager.SetTimeOfDay(2200));
    }

    private void BuildWarpsTab(int x, int y, int w)
    {
        var warps = new (string Label, string Loc, int Tx, int Ty, int Facing)[]
        {
            ("Farm", "Farm", 64, 15, 2),
            ("Pelican Town", "Town", 43, 57, 2),
            ("Beach", "Beach", 20, 4, 2),
            ("Mountain", "Mountain", 31, 20, 2),
            ("The Mines", "Mine", 13, 10, 2),
            ("Calico Desert", "Desert", 18, 28, 2),
            ("Ginger Island", "IslandSouth", 21, 43, 0),
            ("Cindersap Forest", "Forest", 68, 5, 2),
            ("Secret Woods", "Woods", 58, 15, 3),
            ("The Sewers", "Sewer", 16, 11, 2)
        };

        int cols = 2;
        int gapX = 20;
        int gapY = 16;
        int btnW = (w - gapX) / cols;
        int btnH = 58;

        for (int i = 0; i < warps.Length; i++)
        {
            var warp = warps[i];
            int col = i % cols;
            int row = i / cols;
            int bx = x + col * (btnW + gapX);
            int by = y + row * (btnH + gapY);

            AddButton(bx, by, btnW, btnH, $"Warp: {warp.Label}", () =>
                CheatManager.TryWarp(warp.Loc, warp.Tx, warp.Ty, warp.Facing, warp.Label));
        }
    }

    private void BuildWeatherTab(int x, int y, int w)
    {
        int curY = y + 86;
        int cols = 2;
        int gapX = 20;
        int gapY = 18;
        int btnW = (w - gapX) / cols;
        int btnH = 60;

        var weathers = new (string Id, string Label)[]
        {
            (Game1.weather_sunny, "Sunny"),
            (Game1.weather_rain, "Rain"),
            (Game1.weather_lightning, "Storm (Lightning)"),
            (Game1.weather_snow, "Snow"),
            (Game1.weather_debris, "Windy / Debris"),
            (Game1.weather_green_rain, "Green Rain")
        };

        for (int i = 0; i < weathers.Length; i++)
        {
            var item = weathers[i];
            int col = i % cols;
            int row = i / cols;
            int bx = x + col * (btnW + gapX);
            int by = curY + row * (btnH + gapY);

            AddButton(
                bx,
                by,
                btnW,
                btnH,
                $"Tomorrow: {item.Label}",
                () => CheatManager.SetTomorrowWeather(item.Id, item.Label),
                isHighlighted: () => string.Equals(CheatManager.GetTomorrowWeather(), item.Id, StringComparison.OrdinalIgnoreCase));
        }
    }

    private void AddToggle(int x, int y, int w, string label, Func<bool> getter, Action onClick)
    {
        _controls.Add(new MenuControl
        {
            Label = label,
            Bounds = new Rectangle(x, y, w, 44),
            IsToggle = true,
            IsChecked = getter,
            OnClick = onClick
        });
    }

    private void AddButton(int x, int y, int w, int h, string label, Action onClick, Func<bool>? isHighlighted = null)
    {
        _controls.Add(new MenuControl
        {
            Label = label,
            Bounds = new Rectangle(x, y, w, h),
            IsToggle = false,
            IsHighlighted = isHighlighted,
            OnClick = onClick
        });
    }

    public override void performHoverAction(int x, int y)
    {
        base.performHoverAction(x, y);

        _hoveredTabIndex = -1;
        for (int i = 0; i < _tabs.Count; i++)
        {
            if (_tabs[i].Bounds.Contains(x, y))
            {
                _hoveredTabIndex = i;
                break;
            }
        }

        _hoveredControlIndex = -1;
        for (int i = 0; i < _controls.Count; i++)
        {
            if (_controls[i].Bounds.Contains(x, y))
            {
                _hoveredControlIndex = i;
                break;
            }
        }
    }

    public override void receiveLeftClick(int x, int y, bool playSound = true)
    {
        base.receiveLeftClick(x, y, playSound);

        for (int i = 0; i < _tabs.Count; i++)
        {
            if (_tabs[i].Bounds.Contains(x, y))
            {
                if (_currentTab != _tabs[i].Tab)
                {
                    _currentTab = _tabs[i].Tab;
                    _config.DefaultTab = (int)_currentTab;
                    _saveConfig();
                    RebuildLayout();
                    if (playSound)
                        Game1.playSound("smallSelect");
                }
                return;
            }
        }

        for (int i = 0; i < _controls.Count; i++)
        {
            if (_controls[i].Bounds.Contains(x, y))
            {
                if (playSound)
                    Game1.playSound("drumkit6");
                _controls[i].OnClick();
                return;
            }
        }
    }

    public override void receiveKeyPress(Keys key)
    {
        if (key == Keys.Escape)
        {
            exitThisMenu();
            return;
        }
        if (key == Keys.Left || key == Keys.Q)
        {
            SwitchTabRelative(-1);
            return;
        }
        if (key == Keys.Right || key == Keys.E)
        {
            SwitchTabRelative(1);
            return;
        }

        base.receiveKeyPress(key);
    }

    public override void receiveGamePadButton(Buttons b)
    {
        if (b == Buttons.B)
        {
            exitThisMenu();
            return;
        }
        if (b == Buttons.LeftShoulder)
        {
            SwitchTabRelative(-1);
            return;
        }
        if (b == Buttons.RightShoulder)
        {
            SwitchTabRelative(1);
            return;
        }

        base.receiveGamePadButton(b);
    }

    private void SwitchTabRelative(int delta)
    {
        int next = ((int)_currentTab + delta + TabNames.Length) % TabNames.Length;
        _currentTab = (CheatTab)next;
        _config.DefaultTab = next;
        _saveConfig();
        RebuildLayout();
        Game1.playSound("smallSelect");
    }

    public override void draw(SpriteBatch b)
    {
        // Dimmed backdrop
        b.Draw(Game1.fadeToBlackRect, new Rectangle(0, 0, Game1.uiViewport.Width, Game1.uiViewport.Height), Color.Black * 0.55f);

        // Tabs behind main panel
        for (int i = 0; i < _tabs.Count; i++)
        {
            var tab = _tabs[i];
            bool active = tab.Tab == _currentTab;
            bool hovered = i == _hoveredTabIndex;
            int yOffset = active ? 0 : 6;
            Rectangle rect = new(tab.Bounds.X, tab.Bounds.Y + yOffset, tab.Bounds.Width, tab.Bounds.Height);
            Color tint = active ? Color.White : hovered ? new Color(242, 232, 210) : new Color(205, 190, 168);

            drawTextureBox(b, Game1.menuTexture, new Rectangle(0, 256, 60, 60), rect.X, rect.Y, rect.Width, rect.Height, tint, 1f, drawShadow: false);

            Vector2 size = Game1.smallFont.MeasureString(tab.Label);
            Vector2 textPos = new(rect.X + (rect.Width - size.X) / 2f, rect.Y + (rect.Height - size.Y) / 2f - 2f);
            Utility.drawTextWithShadow(b, tab.Label, Game1.smallFont, textPos, active ? new Color(110, 42, 12) : Game1.textColor);
        }

        // Main menu parchment box
        drawTextureBox(
            b,
            Game1.menuTexture,
            new Rectangle(0, 256, 60, 60),
            xPositionOnScreen,
            yPositionOnScreen,
            width,
            height,
            Color.White,
            1f,
            drawShadow: true);

        // Header title
        string header = $"CJB Cheats Menu  -  {TabNames[(int)_currentTab]}";
        SpriteText.drawString(b, header, xPositionOnScreen + 36, yPositionOnScreen + 24);
        b.Draw(Game1.staminaRect, new Rectangle(xPositionOnScreen + 32, yPositionOnScreen + 74, width - 64, 3), new Color(165, 118, 72));

        // Tab-specific live headers / status info
        DrawTabLiveStatus(b);

        // Controls
        for (int i = 0; i < _controls.Count; i++)
        {
            DrawControl(b, _controls[i], isHovered: i == _hoveredControlIndex);
        }

        // Footer hint
        string footer = $"[{_config.OpenMenuKey}] or [RB+Y] Toggle  |  [Q/E] Switch Tabs  |  [ESC] Close";
        Utility.drawTextWithShadow(
            b,
            footer,
            Game1.smallFont,
            new Vector2(xPositionOnScreen + 36, yPositionOnScreen + height - 42),
            new Color(120, 82, 48),
            0.8f);

        upperRightCloseButton?.draw(b);
        drawMouse(b);
    }

    private void DrawTabLiveStatus(SpriteBatch b)
    {
        int x = xPositionOnScreen + 36;
        int y = yPositionOnScreen + 86;

        switch (_currentTab)
        {
            case CheatTab.Player:
            {
                int speedY = y + 52 * 4 + 18;
                string speedLabel = $"Movement Speed Boost: +{_config.MoveSpeedBoost} (0..+10)";
                Utility.drawTextWithShadow(b, speedLabel, Game1.smallFont, new Vector2(x + 8, speedY), Game1.textColor);

                string moneyStr = $"Current Gold: {Game1.player?.Money ?? 0:N0}g";
                Utility.drawTextWithShadow(b, moneyStr, Game1.smallFont, new Vector2(x + 8, speedY + 114), new Color(128, 86, 20));
                break;
            }
            case CheatTab.Time:
            {
                string dateStr = $"{Game1.CurrentSeasonDisplayName} {Game1.dayOfMonth}, Year {Game1.year}";
                string timeStr = Game1.getTimeOfDayString(Game1.timeOfDay);
                Utility.drawTextWithShadow(b, $"Current Time: {dateStr}  |  {timeStr}", Game1.dialogueFont, new Vector2(x + 6, y + 4), new Color(96, 48, 20));
                break;
            }
            case CheatTab.Weather:
            {
                string context = Game1.currentLocation?.GetLocationContextId() ?? "Default";
                string today = CheatManager.FormatWeatherName(CheatManager.GetTodayWeather());
                string tomorrow = CheatManager.FormatWeatherName(CheatManager.GetTomorrowWeather());
                Utility.drawTextWithShadow(b, $"Region: {context}   |   Today: {today}", Game1.smallFont, new Vector2(x + 6, y + 6), Game1.textColor);
                Utility.drawTextWithShadow(b, $"Tomorrow's Forecast: {tomorrow}", Game1.dialogueFont, new Vector2(x + 6, y + 36), new Color(36, 98, 138));
                break;
            }
        }
    }

    private static void DrawControl(SpriteBatch b, MenuControl ctrl, bool isHovered)
    {
        Rectangle r = ctrl.Bounds;

        if (ctrl.IsToggle)
        {
            if (isHovered)
                b.Draw(Game1.staminaRect, r, new Color(255, 232, 165) * 0.45f);

            bool isChecked = ctrl.IsChecked?.Invoke() == true;
            var badge = new Rectangle(r.X + 8, r.Y + 6, 70, 30);
            Color fill = isChecked ? new Color(46, 139, 64) : new Color(138, 118, 96);
            Color border = isChecked ? new Color(24, 86, 36) : new Color(92, 74, 58);

            b.Draw(Game1.staminaRect, new Rectangle(badge.X - 2, badge.Y - 2, badge.Width + 4, badge.Height + 4), border);
            b.Draw(Game1.staminaRect, badge, fill);

            string stateText = isChecked ? "ON" : "OFF";
            Vector2 stateSize = Game1.smallFont.MeasureString(stateText);
            Vector2 statePos = new(
                badge.X + (badge.Width - stateSize.X) / 2f,
                badge.Y + (badge.Height - stateSize.Y) / 2f + 1f);
            b.DrawString(Game1.smallFont, stateText, statePos + new Vector2(1, 1), Color.Black * 0.45f);
            b.DrawString(Game1.smallFont, stateText, statePos, Color.White);

            Utility.drawTextWithShadow(
                b,
                ctrl.Label,
                Game1.smallFont,
                new Vector2(r.X + 92, r.Y + 8),
                isChecked ? new Color(24, 110, 38) : Game1.textColor);
        }
        else
        {
            bool highlighted = ctrl.IsHighlighted?.Invoke() == true;
            Color tint = highlighted
                ? new Color(190, 245, 190)
                : isHovered
                    ? new Color(255, 240, 195)
                    : Color.White;

            drawTextureBox(b, Game1.menuTexture, new Rectangle(0, 256, 60, 60), r.X, r.Y, r.Width, r.Height, tint, 1f, drawShadow: false);

            Vector2 size = Game1.smallFont.MeasureString(ctrl.Label);
            Vector2 pos = new(r.X + (r.Width - size.X) / 2f, r.Y + (r.Height - size.Y) / 2f);
            Utility.drawTextWithShadow(b, ctrl.Label, Game1.smallFont, pos, highlighted ? new Color(18, 92, 32) : Game1.textColor);
        }
    }
}
