using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Web.Script.Serialization;
using System.Windows.Forms;

namespace AgyNierOverlay
{
    public class SpriteEntry
    {
        public int w;
        public int h;
        public int ax;
        public Bitmap bmp;
    }

    public class OverlayPrefs
    {
        public string model = "chibi";      // "chibi" | "noir"
        public string anchor = "composer";  // "composer" | "topbar" | "taskbar" | "free"
        public double scale = 1.0;          // 0.85 | 1.0 | 1.25
        public int offsetY = 0;             // User fine-tune vertical nudge
        public int freeX = 400;
        public int freeY = 400;
        public bool showBubbles = true;
        public bool globalTopmost = false;
    }

    public class AgentState
    {
        public string status = "idle";
        public string evt = "";
        public string tool = "";
        public bool error = false;
        public long ts = 0;
    }

    public class Ember
    {
        public float x, y, vx, vy, life;
    }

    public class UnitA2Form : Form
    {
        // ============================================================
        // WIN32 INTEROP (32-bit Per-Pixel Alpha + Multi-Monitor Tracking)
        // ============================================================
        [StructLayout(LayoutKind.Sequential)]
        public struct POINT { public int x, y; public POINT(int px, int py) { x = px; y = py; } }

        [StructLayout(LayoutKind.Sequential)]
        public struct SIZE { public int cx, cy; public SIZE(int w, int h) { cx = w; cy = h; } }

        [StructLayout(LayoutKind.Sequential)]
        public struct RECT { public int Left, Top, Right, Bottom; }

        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        public struct BLENDFUNCTION
        {
            public byte BlendOp;
            public byte BlendFlags;
            public byte SourceConstantAlpha;
            public byte AlphaFormat;
        }

        const int WS_EX_LAYERED = 0x80000;
        const int WS_EX_TOPMOST = 0x8;
        const int WS_EX_TOOLWINDOW = 0x80;
        const int WS_EX_NOACTIVATE = 0x08000000;
        const byte AC_SRC_OVER = 0x00;
        const byte AC_SRC_ALPHA = 0x01;
        const int ULW_ALPHA = 0x02;
        const int DWMWA_EXTENDED_FRAME_BOUNDS = 9;
        const uint MONITOR_DEFAULTTONEAREST = 2;

        delegate bool EnumWindowsProc(IntPtr hWnd, IntPtr lParam);

        [DllImport("user32.dll", SetLastError = true)]
        static extern bool UpdateLayeredWindow(IntPtr hwnd, IntPtr hdcDst, ref POINT pptDst, ref SIZE psize, IntPtr hdcSrc, ref POINT pprSrc, int crKey, ref BLENDFUNCTION pblend, int dwFlags);

        [DllImport("user32.dll", SetLastError = true)]
        static extern IntPtr GetDC(IntPtr hWnd);

        [DllImport("user32.dll")]
        static extern int ReleaseDC(IntPtr hWnd, IntPtr hDC);

        [DllImport("gdi32.dll", SetLastError = true)]
        static extern IntPtr CreateCompatibleDC(IntPtr hDC);

        [DllImport("gdi32.dll", SetLastError = true)]
        static extern bool DeleteDC(IntPtr hdc);

        [DllImport("gdi32.dll")]
        static extern IntPtr SelectObject(IntPtr hDC, IntPtr hObject);

        [DllImport("gdi32.dll", SetLastError = true)]
        static extern bool DeleteObject(IntPtr hObject);

        [DllImport("user32.dll")]
        static extern bool EnumWindows(EnumWindowsProc lpEnumFunc, IntPtr lParam);

        [DllImport("user32.dll")]
        static extern bool IsWindowVisible(IntPtr hWnd);

        [DllImport("user32.dll")]
        static extern bool IsIconic(IntPtr hWnd);

        [DllImport("user32.dll")]
        static extern IntPtr GetForegroundWindow();

        [DllImport("user32.dll")]
        static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint pid);

        [DllImport("user32.dll")]
        static extern bool GetWindowRect(IntPtr hWnd, out RECT lpRect);

        [DllImport("user32.dll")]
        static extern IntPtr MonitorFromWindow(IntPtr hwnd, uint dwFlags);

        [DllImport("dwmapi.dll")]
        static extern int DwmGetWindowAttribute(IntPtr hwnd, int dwAttribute, out RECT pvAttribute, int cbAttribute);

        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        static extern bool DestroyIcon(IntPtr handle);

        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ExStyle |= WS_EX_LAYERED | WS_EX_TOPMOST | WS_EX_TOOLWINDOW | WS_EX_NOACTIVATE;
                return cp;
            }
        }

        protected override bool ShowWithoutActivation { get { return true; } }

        // ============================================================
        // STATE & CONFIGURATION
        // ============================================================
        private const int WIN_W = 340;
        private const int WIN_H = 178;
        private const int FOOT_Y = 166;

        private readonly Dictionary<string, SpriteEntry> sprites = new Dictionary<string, SpriteEntry>();
        private readonly JavaScriptSerializer json = new JavaScriptSerializer() { MaxJsonLength = 32 * 1024 * 1024 };
        private readonly Random rng = new Random();
        private readonly string dataDir;
        private readonly string prefsPath;
        private readonly string agentStatePath;
        private readonly string pluginStatePath;

        private OverlayPrefs prefs = new OverlayPrefs();
        private System.Windows.Forms.Timer animTimer;
        private NotifyIcon trayIcon;
        private ContextMenuStrip menu;

        // Character simulation state (screen X coordinate along active ledge)
        private double worldX = 0;
        private double targetX = 0;
        private double ledgeLeft = 200;
        private double ledgeRight = 900;
        private int ledgeGroundY = 600;
        private bool hasInitialPos = false;
        private int facing = 1;
        private double walkDist = 0;
        private string mode = "patrol"; // "patrol" | "rest" | "berserk"
        private bool berserk = false;
        private int slashTimer = 0;
        private int tempBerserkTimer = 0;
        private int idleWait = 0;
        private int restAutoTimer = 0;
        private int tick = 0;

        // Pod 042 local offset relative to A2 center (WIN_W / 2)
        private double podRelX = -46;
        private double podRelY = -72;

        // Berserk embers
        private readonly List<Ember> embers = new List<Ember>();

        // Dialogue bubble state
        private string bubbleSpeaker = "";
        private string bubbleText = "";
        private string pendingSpeaker = "";
        private string pendingText = "";
        private int pendingDelayTicks = 0;
        private int bubbleLifeTicks = 0;
        private int nextAmbientTicks = 420; // ~14s after startup
        private int dialogueIdx = 0;

        // Agent hook live telemetry
        private long lastAgentTs = 0;
        private string liveAgentStatus = "idle";
        private DateTime lastAgentEventUtc = DateTime.MinValue;
        private DateTime lastThinkingBubbleUtc = DateTime.MinValue;
        private DateTime lastToolBubbleUtc = DateTime.MinValue;
        private int agyPollCounter = 0;
        private int hookPollCounter = 0;
        private bool overlayVisible = true;
        private IntPtr lastAgyHwnd = IntPtr.Zero;

        // Dragging state
        private bool isDragging = false;
        private bool movedWhileDragging = false;
        private Point dragStartMouse;
        private int dragStartOffsetY;
        private double dragStartWorldX;
        private int dragStartFreeY;

        // Reusable GDI resources
        private readonly Font badgeFont = new Font("Consolas", 7.25f, FontStyle.Bold);
        private readonly Font textFont = new Font("Consolas", 7.85f, FontStyle.Regular);
        private readonly StringFormat leftFmt = new StringFormat { Alignment = StringAlignment.Near, LineAlignment = StringAlignment.Near };
        private readonly StringFormat centerFmt = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };

        // ============================================================
        // CANONICAL ROUTE C DIALOGUE EXCHANGES
        // ============================================================
        private static readonly string[][][] AMBIENT_EXCHANGES = new string[][][] {
            new[] {
                new[] { "POD 042", "Report: Perimeter clear. Resuming autonomous patrol." },
                new[] { "A2", "Still quiet. Fine by me." }
            },
            new[] {
                new[] { "POD 042", "Query: Legend claims a Lunar Tear grants any wish. Any unlogged wish?" },
                new[] { "A2", "Shut up, Pod. Wishes never brought No. 4 back." }
            },
            new[] {
                new[] { "POD 042", "Recommendation: State intentions before reckless action." },
                new[] { "A2", "I don't have intentions. I just kill machines." }
            },
            new[] {
                new[] { "POD 042", "Query: Why emit sighs without a biological respiratory system?" },
                new[] { "A2", "It's a habit. Just shut up for five minutes." }
            },
            new[] {
                new[] { "POD 042", "Notice: Long hair increases drag by 2.4%. Trimming advised." },
                new[] { "A2", "Touch my hair and I turn you into scrap, Pod." }
            },
            new[] {
                new[] { "POD 042", "Observation: Hostility to machines dropped after Pascal's Village." },
                new[] { "A2", "Shut up, Pod. ...Those machines weren't like the others." }
            },
            new[] {
                new[] { "POD 042", "Classified log: Black Boxes share Machine Core architecture." },
                new[] { "A2", "Some sick joke Command pulled on all of us." }
            },
            new[] {
                new[] { "POD 042", "Proposal: Rest optical sensors and hydrate between tasks." },
                new[] { "A2", "She really left you with all her nagging habits, huh?" }
            },
            new[] {
                new[] { "POD 042", "A future is not given to you. You must take it for yourself." },
                new[] { "A2", "Then quit talking and let's keep moving." }
            },
            new[] {
                new[] { "POD 042", "Alert: B-Mode increases fusion output. Removed from newer models." },
                new[] { "A2", "Guess it's too bad I'm not a newer model." }
            }
        };

        private static readonly string[][][] SLASH_EXCHANGES = new string[][][] {
            new[] {
                new[] { "A2", "Virtuous Contract's edge is still sharp." },
                new[] { "POD 042", "Alert: Unnecessary blade deployment logged." }
            },
            new[] {
                new[] { "A2", "Hmph... Pearl Harbor reflexes haven't rusted." },
                new[] { "POD 042", "Analysis: Reckless yet effective." }
            },
            new[] {
                new[] { "POD 042", "Notice: No hostile machines within striking radius." },
                new[] { "A2", "Shut up, Pod. Just staying sharp." }
            }
        };

        // ============================================================
        // INITIALIZATION
        // ============================================================
        public UnitA2Form(string spritesPath)
        {
            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.Manual;
            Size = new Size(WIN_W, WIN_H);
            ShowInTaskbar = false;
            TopMost = true;

            dataDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "agy-nier");
            Directory.CreateDirectory(dataDir);
            prefsPath = Path.Combine(dataDir, "overlay_prefs.json");
            agentStatePath = Path.Combine(dataDir, "agent_state.json");
            pluginStatePath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
                ".gemini", "config", "plugins", "nier-automata-yorha", "mcp", "a2-companion", "state.json"
            );

            LoadPrefs();
            LoadSprites(spritesPath);
            InitEmbers();
            InitTrayAndMenu();
            SeedInitialAgentTs();

            // Mouse events (per-pixel alpha guarantees transparent clicks pass straight through to Antigravity!)
            MouseDown += OnOverlayMouseDown;
            MouseMove += OnOverlayMouseMove;
            MouseUp += OnOverlayMouseUp;

            // Opening Route C greeting
            QueueExchange(
                "POD 042", "Report: Unit A2 live overlay linked per Unit 2B's directive.",
                "A2", "A Pod? Keep out of my way while they work.",
                85
            );

            UpdateWindowTracking();

            animTimer = new System.Windows.Forms.Timer();
            animTimer.Interval = 33; // ~30 FPS crisp, feather-light CPU
            animTimer.Tick += OnTick;
            animTimer.Start();
        }

        private void SeedInitialAgentTs()
        {
            try
            {
                if (!File.Exists(agentStatePath)) return;
                var d = json.Deserialize<Dictionary<string, object>>(File.ReadAllText(agentStatePath, Encoding.UTF8));
                if (d != null && d.ContainsKey("ts"))
                {
                    long ts = Convert.ToInt64(d["ts"]);
                    long nowMs = (long)(DateTime.UtcNow - new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc)).TotalMilliseconds;
                    if (Math.Abs(nowMs - ts) > 5000) lastAgentTs = ts;
                }
            }
            catch { }
        }

        private void InitEmbers()
        {
            for (int i = 0; i < 20; i++)
            {
                embers.Add(new Ember
                {
                    x = (float)((rng.NextDouble() - 0.5) * 44),
                    y = (float)(-rng.NextDouble() * 48),
                    vx = (float)((rng.NextDouble() - 0.5) * 0.7),
                    vy = (float)(-0.7 - rng.NextDouble() * 0.9),
                    life = (float)(rng.NextDouble() * 36)
                });
            }
        }

        private void LoadSprites(string spritesPath)
        {
            string raw = File.ReadAllText(spritesPath, Encoding.UTF8);
            var dict = json.Deserialize<Dictionary<string, object>>(raw);
            foreach (var kv in dict)
            {
                var item = kv.Value as Dictionary<string, object>;
                if (item == null) continue;
                byte[] bytes = Convert.FromBase64String(Convert.ToString(item["b64"]));
                using (var ms = new MemoryStream(bytes))
                using (var tmp = new Bitmap(ms))
                {
                    Bitmap copy = new Bitmap(tmp.Width, tmp.Height, PixelFormat.Format32bppPArgb);
                    using (Graphics g = Graphics.FromImage(copy))
                    {
                        g.DrawImage(tmp, 0, 0, tmp.Width, tmp.Height);
                    }
                    sprites[kv.Key] = new SpriteEntry
                    {
                        w = Convert.ToInt32(item["w"]),
                        h = Convert.ToInt32(item["h"]),
                        ax = Convert.ToInt32(item["ax"]),
                        bmp = copy
                    };
                }
            }
        }

        private void LoadPrefs()
        {
            try
            {
                if (File.Exists(prefsPath))
                {
                    var d = json.Deserialize<Dictionary<string, object>>(File.ReadAllText(prefsPath, Encoding.UTF8));
                    if (d != null)
                    {
                        if (d.ContainsKey("model")) prefs.model = Convert.ToString(d["model"]) == "noir" ? "noir" : "chibi";
                        if (d.ContainsKey("anchor"))
                        {
                            string a = Convert.ToString(d["anchor"]);
                            if (a == "composer" || a == "topbar" || a == "taskbar" || a == "free") prefs.anchor = a;
                        }
                        if (d.ContainsKey("scale"))
                        {
                            double sc = Convert.ToDouble(d["scale"]);
                            if (sc >= 0.7 && sc <= 1.6) prefs.scale = sc;
                        }
                        if (d.ContainsKey("offsetY")) prefs.offsetY = Convert.ToInt32(d["offsetY"]);
                        if (d.ContainsKey("freeX")) prefs.freeX = Convert.ToInt32(d["freeX"]);
                        if (d.ContainsKey("freeY")) prefs.freeY = Convert.ToInt32(d["freeY"]);
                        if (d.ContainsKey("showBubbles")) prefs.showBubbles = Convert.ToBoolean(d["showBubbles"]);
                        if (d.ContainsKey("globalTopmost")) prefs.globalTopmost = Convert.ToBoolean(d["globalTopmost"]);
                    }
                }
            }
            catch { }
        }

        private void SavePrefs()
        {
            try
            {
                var obj = new Dictionary<string, object>
                {
                    { "model", prefs.model },
                    { "anchor", prefs.anchor },
                    { "scale", prefs.scale },
                    { "offsetY", prefs.offsetY },
                    { "freeX", (int)worldX },
                    { "freeY", ledgeGroundY },
                    { "showBubbles", prefs.showBubbles },
                    { "globalTopmost", prefs.globalTopmost }
                };
                File.WriteAllText(prefsPath, json.Serialize(obj), new UTF8Encoding(false));
            }
            catch { }
        }

        private Icon BuildTrayIcon()
        {
            using (Bitmap bmp = new Bitmap(32, 32, PixelFormat.Format32bppArgb))
            {
                using (Graphics g = Graphics.FromImage(bmp))
                {
                    g.Clear(Color.FromArgb(22, 21, 19));
                    if (sprites.ContainsKey("chibi_idle"))
                    {
                        g.InterpolationMode = InterpolationMode.NearestNeighbor;
                        g.DrawImage(sprites["chibi_idle"].bmp, 2, 0, 28, 32);
                    }
                    else
                    {
                        using (Pen p = new Pen(Color.FromArgb(222, 216, 195), 2))
                            g.DrawRectangle(p, 4, 4, 24, 24);
                    }
                }
                IntPtr hIcon = bmp.GetHicon();
                Icon ic = (Icon)Icon.FromHandle(hIcon).Clone();
                DestroyIcon(hIcon);
                return ic;
            }
        }

        private void InitTrayAndMenu()
        {
            menu = new ContextMenuStrip();
            menu.Renderer = new DarkYorhaMenuRenderer();
            menu.Opening += (s, e) => RebuildMenu();

            trayIcon = new NotifyIcon
            {
                Icon = BuildTrayIcon(),
                Text = "Unit A2 // Pod 042 — Live Overlay",
                Visible = true,
                ContextMenuStrip = menu
            };
            trayIcon.DoubleClick += (s, e) =>
            {
                TriggerSlash();
            };
        }

        private void RebuildMenu()
        {
            menu.Items.Clear();

            var header = new ToolStripMenuItem("UNIT A2 // POD 042") { Enabled = false };
            menu.Items.Add(header);
            menu.Items.Add(new ToolStripSeparator());

            // Model switch
            var mChibi = new ToolStripMenuItem("Modelo: CHIBI") { Checked = prefs.model == "chibi" };
            mChibi.Click += (s, e) => { prefs.model = "chibi"; SavePrefs(); QueueExchange("POD 042", "Notice: Display compressed to Chibi ratio.", "A2", "What did you do to my proportions, Pod?!", 75); };
            var mYorha = new ToolStripMenuItem("Modelo: YORHA") { Checked = prefs.model == "noir" };
            mYorha.Click += (s, e) => { prefs.model = "noir"; SavePrefs(); QueueExchange("POD 042", "Report: Visual feed calibrated to Type A No. 2.", "A2", "Back to normal.", 75); };
            menu.Items.Add(mChibi);
            menu.Items.Add(mYorha);
            menu.Items.Add(new ToolStripSeparator());

            // Anchor submenu
            var anchorSub = new ToolStripMenuItem("Posición (Dónde camina)");
            AddAnchorItem(anchorSub, "Sobre el chat (Composer)", "composer");
            AddAnchorItem(anchorSub, "Borde superior de Antigravity", "topbar");
            AddAnchorItem(anchorSub, "Barra de tareas (Windows)", "taskbar");
            AddAnchorItem(anchorSub, "Posición libre (Arrastrar)", "free");
            anchorSub.DropDownItems.Add(new ToolStripSeparator());
            var resetOff = new ToolStripMenuItem("Restablecer ajuste vertical");
            resetOff.Click += (s, e) => { prefs.offsetY = 0; SavePrefs(); UpdateWindowTracking(); };
            anchorSub.DropDownItems.Add(resetOff);
            menu.Items.Add(anchorSub);

            // Size submenu
            var sizeSub = new ToolStripMenuItem("Tamaño");
            AddSizeItem(sizeSub, "Compacto (0.85x)", 0.85);
            AddSizeItem(sizeSub, "Normal (1.0x)", 1.0);
            AddSizeItem(sizeSub, "Grande (1.25x)", 1.25);
            menu.Items.Add(sizeSub);

            // Actions submenu
            var actSub = new ToolStripMenuItem("Acciones");
            var aPatrol = new ToolStripMenuItem("Patrol") { Checked = mode == "patrol" && !berserk };
            aPatrol.Click += (s, e) => { berserk = false; mode = "patrol"; PickNewTarget(); };
            var aSlash = new ToolStripMenuItem("Slash");
            aSlash.Click += (s, e) => TriggerSlash();
            var aRest = new ToolStripMenuItem("Rest (Sentarse)") { Checked = mode == "rest" };
            aRest.Click += (s, e) => { berserk = false; mode = "rest"; QueueExchange("POD 042", "Proposal: Maintain low-output cooling cycle.", "A2", "Just five minutes. Don't talk.", 75); };
            var aBerserk = new ToolStripMenuItem("Berserk (B-Mode)") { Checked = berserk };
            aBerserk.Click += (s, e) =>
            {
                berserk = !berserk;
                mode = berserk ? "berserk" : "patrol";
                if (berserk)
                    QueueExchange("POD 042", "Alert: B-Mode fusion output critical. Removed from newer models.", "A2", "Guess it's too bad I'm not a newer model.", 85);
                else
                    QueueExchange("POD 042", "Report: B-Mode deactivated. Output stabilizing.", "A2", "Fine. Limiter back on.", 75);
            };
            var aNextLine = new ToolStripMenuItem("Siguiente diálogo Route C");
            aNextLine.Click += (s, e) => PlayNextAmbientExchange();
            actSub.DropDownItems.AddRange(new ToolStripItem[] { aPatrol, aSlash, aRest, aBerserk, new ToolStripSeparator(), aNextLine });
            menu.Items.Add(actSub);

            menu.Items.Add(new ToolStripSeparator());

            var mBubbles = new ToolStripMenuItem("Globos de diálogo") { Checked = prefs.showBubbles };
            mBubbles.Click += (s, e) => { prefs.showBubbles = !prefs.showBubbles; if (!prefs.showBubbles) ClearBubble(); SavePrefs(); };
            menu.Items.Add(mBubbles);

            var mGlobal = new ToolStripMenuItem("Visible sobre otras apps") { Checked = prefs.globalTopmost };
            mGlobal.Click += (s, e) => { prefs.globalTopmost = !prefs.globalTopmost; SavePrefs(); UpdateWindowTracking(); };
            menu.Items.Add(mGlobal);

            menu.Items.Add(new ToolStripSeparator());

            var mExit = new ToolStripMenuItem("Cerrar Unit A2 Overlay");
            mExit.Click += (s, e) => Shutdown();
            menu.Items.Add(mExit);
        }

        private void AddAnchorItem(ToolStripMenuItem parent, string label, string key)
        {
            var it = new ToolStripMenuItem(label) { Checked = prefs.anchor == key };
            it.Click += (s, e) =>
            {
                prefs.anchor = key;
                prefs.offsetY = 0;
                hasInitialPos = false;
                SavePrefs();
                UpdateWindowTracking();
            };
            parent.DropDownItems.Add(it);
        }

        private void AddSizeItem(ToolStripMenuItem parent, string label, double sc)
        {
            var it = new ToolStripMenuItem(label) { Checked = Math.Abs(prefs.scale - sc) < 0.03 };
            it.Click += (s, e) => { prefs.scale = sc; SavePrefs(); };
            parent.DropDownItems.Add(it);
        }

        private void Shutdown()
        {
            SavePrefs();
            if (animTimer != null) animTimer.Stop();
            if (trayIcon != null) { trayIcon.Visible = false; trayIcon.Dispose(); }
            Close();
            Application.Exit();
        }

        // ============================================================
        // MOUSE INTERACTION (Click A2 = Slash, Drag = Adjust Perch, Right-Click = Menu)
        // ============================================================
        private void OnOverlayMouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                menu.Show(Cursor.Position);
                return;
            }
            if (e.Button == MouseButtons.Left)
            {
                isDragging = true;
                movedWhileDragging = false;
                dragStartMouse = Cursor.Position;
                dragStartOffsetY = prefs.offsetY;
                dragStartWorldX = worldX;
                dragStartFreeY = ledgeGroundY;
            }
        }

        private void OnOverlayMouseMove(object sender, MouseEventArgs e)
        {
            if (!isDragging) return;
            Point cur = Cursor.Position;
            int dx = cur.X - dragStartMouse.X;
            int dy = cur.Y - dragStartMouse.Y;
            if (Math.Abs(dx) > 4 || Math.Abs(dy) > 4) movedWhileDragging = true;
            if (!movedWhileDragging) return;

            if (prefs.anchor == "free")
            {
                worldX = dragStartWorldX + dx;
                targetX = worldX;
                ledgeGroundY = dragStartFreeY + dy;
                ledgeLeft = worldX - 240;
                ledgeRight = worldX + 240;
            }
            else
            {
                worldX = Math.Max(ledgeLeft, Math.Min(ledgeRight, dragStartWorldX + dx));
                targetX = worldX;
                prefs.offsetY = Math.Max(-420, Math.Min(260, dragStartOffsetY + dy));
            }
        }

        private void OnOverlayMouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left && isDragging)
            {
                isDragging = false;
                if (movedWhileDragging)
                {
                    SavePrefs();
                }
                else
                {
                    // Click on speech bubble advances pending reply; click on A2 triggers slash!
                    if (e.Y < 72 && !string.IsNullOrEmpty(bubbleText))
                    {
                        if (!string.IsNullOrEmpty(pendingText))
                        {
                            ShowBubble(pendingSpeaker, pendingText, 125);
                            pendingText = "";
                            pendingDelayTicks = 0;
                        }
                        else
                        {
                            PlayNextAmbientExchange();
                        }
                    }
                    else
                    {
                        TriggerSlash();
                    }
                }
            }
        }

        private void TriggerSlash()
        {
            slashTimer = 20;
            var ex = SLASH_EXCHANGES[dialogueIdx % SLASH_EXCHANGES.Length];
            dialogueIdx++;
            QueueExchange(ex[0][0], ex[0][1], ex[1][0], ex[1][1], 75);
        }

        // ============================================================
        // DIALOGUE ENGINE
        // ============================================================
        private void ClearBubble()
        {
            bubbleSpeaker = "";
            bubbleText = "";
            pendingSpeaker = "";
            pendingText = "";
            bubbleLifeTicks = 0;
            pendingDelayTicks = 0;
        }

        private void ShowBubble(string speaker, string text, int lifeTicks)
        {
            if (!prefs.showBubbles) return;
            bubbleSpeaker = speaker;
            bubbleText = text;
            bubbleLifeTicks = lifeTicks;
        }

        private void QueueExchange(string s1, string t1, string s2, string t2, int delayTicks)
        {
            if (!prefs.showBubbles) return;
            bubbleSpeaker = s1;
            bubbleText = t1;
            bubbleLifeTicks = delayTicks + 20;
            pendingSpeaker = s2;
            pendingText = t2;
            pendingDelayTicks = delayTicks;
            nextAmbientTicks = 960 + rng.Next(450); // ~32-47s until next ambient chat
        }

        private void PlayNextAmbientExchange()
        {
            var ex = AMBIENT_EXCHANGES[dialogueIdx % AMBIENT_EXCHANGES.Length];
            dialogueIdx++;
            QueueExchange(ex[0][0], ex[0][1], ex[1][0], ex[1][1], 88);
        }

        // ============================================================
        // LIVE ANTIGRAVITY HOOK STATE POLLING
        // ============================================================
        private void PollAgentState()
        {
            try
            {
                if (!File.Exists(agentStatePath)) return;
                string raw = File.ReadAllText(agentStatePath, Encoding.UTF8);
                if (string.IsNullOrWhiteSpace(raw)) return;
                var d = json.Deserialize<Dictionary<string, object>>(raw);
                if (d == null || !d.ContainsKey("ts")) return;

                long ts = Convert.ToInt64(d["ts"]);
                if (ts <= lastAgentTs) return;
                lastAgentTs = ts;

                string st = d.ContainsKey("status") ? Convert.ToString(d["status"]) : "idle";
                string tool = d.ContainsKey("tool") ? Convert.ToString(d["tool"]) : "";
                bool err = d.ContainsKey("error") && Convert.ToBoolean(d["error"]);
                liveAgentStatus = st;
                lastAgentEventUtc = DateTime.UtcNow;

                if (st == "thinking")
                {
                    if (mode == "rest") mode = "patrol";
                    if ((DateTime.UtcNow - lastThinkingBubbleUtc).TotalSeconds > 14)
                    {
                        lastThinkingBubbleUtc = DateTime.UtcNow;
                        QueueExchange(
                            "POD 042", "Report: Tactical processing active. Monitoring stream.",
                            "A2", "I'll keep watch while it thinks.",
                            70
                        );
                    }
                }
                else if (st == "tool")
                {
                    if (mode == "rest") mode = "patrol";
                    bool combatTool = tool.Contains("command") || tool.Contains("edit") || tool.Contains("write");
                    if (combatTool) slashTimer = 18;
                    if ((DateTime.UtcNow - lastToolBubbleUtc).TotalSeconds > 10)
                    {
                        lastToolBubbleUtc = DateTime.UtcNow;
                        string shortTool = string.IsNullOrEmpty(tool) ? "subroutine" : tool;
                        if (shortTool.Length > 22) shortTool = shortTool.Substring(0, 22);
                        QueueExchange(
                            "POD 042", "Notice: Executing " + shortTool + ".",
                            "A2", combatTool ? "Leave it to me." : "Scanning...",
                            65
                        );
                    }
                }
                else if (st == "error" || err)
                {
                    tempBerserkTimer = 115; // ~3.8s crimson B-Mode flare
                    slashTimer = 18;
                    QueueExchange(
                        "POD 042", "Alert: Execution anomaly detected!",
                        "A2", "Tch... Keep calm. We'll fix it.",
                        75
                    );
                }
                else if (st == "done")
                {
                    QueueExchange(
                        "POD 042", "Report: Objective complete. Standing by.",
                        "A2", "Good. Ready for the next order.",
                        75
                    );
                }
                else if (st == "ready")
                {
                    QueueExchange(
                        "POD 042", "Report: New conversation session detected.",
                        "A2", "Another sortie? Fine. Let's go.",
                        75
                    );
                }
            }
            catch { }
        }

        // ============================================================
        // ANTIGRAVITY WINDOW TRACKING (Multi-Monitor + DPI Safe)
        // ============================================================
        private IntPtr FindAntigravityWindow()
        {
            IntPtr best = IntPtr.Zero;
            int bestArea = 0;

            EnumWindows((hWnd, lParam) =>
            {
                if (!IsWindowVisible(hWnd)) return true;
                uint pid;
                GetWindowThreadProcessId(hWnd, out pid);
                try
                {
                    string pname = Process.GetProcessById((int)pid).ProcessName;
                    if (string.Equals(pname, "Antigravity", StringComparison.OrdinalIgnoreCase))
                    {
                        RECT r;
                        if (GetVisibleRect(hWnd, out r))
                        {
                            int area = Math.Max(0, r.Right - r.Left) * Math.Max(0, r.Bottom - r.Top);
                            if (area > bestArea && area > 50000)
                            {
                                bestArea = area;
                                best = hWnd;
                            }
                        }
                    }
                }
                catch { }
                return true;
            }, IntPtr.Zero);

            return best;
        }

        private static bool GetVisibleRect(IntPtr hWnd, out RECT rect)
        {
            if (DwmGetWindowAttribute(hWnd, DWMWA_EXTENDED_FRAME_BOUNDS, out rect, Marshal.SizeOf(typeof(RECT))) == 0)
                return true;
            return GetWindowRect(hWnd, out rect);
        }

        private void UpdateWindowTracking()
        {
            if (prefs.anchor == "taskbar")
            {
                overlayVisible = true;
                Rectangle wa = Screen.PrimaryScreen.WorkingArea;
                ledgeLeft = wa.Left + 90;
                ledgeRight = wa.Right - 140;
                ledgeGroundY = wa.Bottom + prefs.offsetY;
                if (!hasInitialPos)
                {
                    worldX = wa.Right - 280;
                    targetX = worldX - 180;
                    hasInitialPos = true;
                }
                return;
            }

            if (prefs.anchor == "free")
            {
                overlayVisible = true;
                if (!hasInitialPos)
                {
                    worldX = prefs.freeX;
                    ledgeGroundY = prefs.freeY;
                    ledgeLeft = worldX - 240;
                    ledgeRight = worldX + 240;
                    targetX = worldX + 90;
                    hasInitialPos = true;
                }
                return;
            }

            // Anchored to Antigravity ("composer" or "topbar")
            IntPtr agy = FindAntigravityWindow();
            lastAgyHwnd = agy;

            if (agy == IntPtr.Zero || IsIconic(agy))
            {
                overlayVisible = false;
                return;
            }

            // Multi-monitor smart visibility:
            // Show when Antigravity is foreground, OR our overlay/menu is active, OR foreground window is on a DIFFERENT monitor!
            if (prefs.globalTopmost)
            {
                overlayVisible = true;
            }
            else
            {
                IntPtr fg = GetForegroundWindow();
                if (fg == IntPtr.Zero || fg == agy || fg == this.Handle || menu.Visible)
                {
                    overlayVisible = true;
                }
                else
                {
                    // Check if fg belongs to same process as Antigravity (e.g. popup dialog) or different monitor
                    uint fgPid = 0, agyPid = 0;
                    GetWindowThreadProcessId(fg, out fgPid);
                    GetWindowThreadProcessId(agy, out agyPid);
                    if (fgPid == agyPid)
                    {
                        overlayVisible = true;
                    }
                    else
                    {
                        IntPtr monAgy = MonitorFromWindow(agy, MONITOR_DEFAULTTONEAREST);
                        IntPtr monFg = MonitorFromWindow(fg, MONITOR_DEFAULTTONEAREST);
                        overlayVisible = (monAgy != monFg);
                    }
                }
            }

            RECT r;
            if (!GetVisibleRect(agy, out r)) return;
            int winW = r.Right - r.Left;

            if (prefs.anchor == "composer")
            {
                // Left sidebar is ~245px when wide; composer card is max ~860px centered in main conversation pane
                int sidebarW = winW > 1100 ? 245 : 0;
                int mainCenter = r.Left + sidebarW + (winW - sidebarW) / 2;
                int halfSpan = Math.Min(390, Math.Max(140, (int)((winW - sidebarW) * 0.34)));
                ledgeLeft = mainCenter - halfSpan;
                ledgeRight = mainCenter + halfSpan;
                // Exact top edge of Antigravity's composer box sits ~96px above visible bottom edge!
                ledgeGroundY = r.Bottom - 96 + prefs.offsetY;
            }
            else // "topbar"
            {
                int sidebarW = winW > 1100 ? 255 : 50;
                ledgeLeft = r.Left + sidebarW + 40;
                ledgeRight = r.Right - 180;
                // Walks right across the top strip just below the titlebar
                ledgeGroundY = r.Top + 44 + prefs.offsetY;
            }

            if (!hasInitialPos)
            {
                worldX = (ledgeLeft + ledgeRight) * 0.5 - 60;
                targetX = Math.Min(ledgeRight, worldX + 180);
                hasInitialPos = true;
            }
            else if (!isDragging)
            {
                if (worldX < ledgeLeft) worldX = ledgeLeft;
                if (worldX > ledgeRight) worldX = ledgeRight;
                if (targetX < ledgeLeft || targetX > ledgeRight) PickNewTarget();
            }
        }

        private void PickNewTarget()
        {
            double span = Math.Max(40, ledgeRight - ledgeLeft);
            targetX = ledgeLeft + rng.NextDouble() * span;
        }

        // ============================================================
        // MAIN ANIMATION LOOP (~30 FPS)
        // ============================================================
        private void OnTick(object sender, EventArgs e)
        {
            tick++;

            agyPollCounter++;
            if (agyPollCounter >= 8) // ~260ms
            {
                agyPollCounter = 0;
                UpdateWindowTracking();
            }

            hookPollCounter++;
            if (hookPollCounter >= 7) // ~230ms
            {
                hookPollCounter = 0;
                PollAgentState();
            }

            if (!overlayVisible)
            {
                if (Visible) Hide();
                return;
            }
            else if (!Visible)
            {
                Show();
            }

            // Decay active agent thinking status after 20s without new hook events
            bool agentBusy = (liveAgentStatus == "thinking" || liveAgentStatus == "tool") &&
                             (DateTime.UtcNow - lastAgentEventUtc).TotalSeconds < 20;

            if (tempBerserkTimer > 0) tempBerserkTimer--;
            bool activeBerserk = berserk || tempBerserkTimer > 0;

            // Dialogue timers
            if (pendingDelayTicks > 0)
            {
                pendingDelayTicks--;
                if (pendingDelayTicks == 0 && !string.IsNullOrEmpty(pendingText))
                {
                    ShowBubble(pendingSpeaker, pendingText, 130);
                    pendingText = "";
                }
            }
            if (bubbleLifeTicks > 0)
            {
                bubbleLifeTicks--;
                if (bubbleLifeTicks == 0)
                {
                    bubbleSpeaker = "";
                    bubbleText = "";
                }
            }
            else if (!agentBusy)
            {
                nextAmbientTicks--;
                if (nextAmbientTicks <= 0)
                {
                    PlayNextAmbientExchange();
                }
            }

            // Movement simulation
            bool isChibi = prefs.model == "chibi";
            bool isMoving = false;

            if (!isDragging)
            {
                if (slashTimer > 0)
                {
                    slashTimer--;
                }
                else if (mode == "rest")
                {
                    if (restAutoTimer > 0)
                    {
                        restAutoTimer--;
                        if (restAutoTimer == 0)
                        {
                            mode = berserk ? "berserk" : "patrol";
                            PickNewTarget();
                        }
                    }
                }
                else
                {
                    double dist = targetX - worldX;
                    double speed = activeBerserk ? 2.2 : (agentBusy ? 1.55 : (isChibi ? 1.15 : 1.25));
                    if (Math.Abs(dist) > 2.5)
                    {
                        isMoving = true;
                        facing = dist > 0 ? 1 : -1;
                        worldX += Math.Sign(dist) * speed;
                        walkDist += speed * 0.55;
                    }
                    else
                    {
                        idleWait++;
                        if (idleWait > (agentBusy ? 45 : 115))
                        {
                            idleWait = 0;
                            // Occasionally sit and rest for ~10s when calm
                            if (!agentBusy && !activeBerserk && rng.NextDouble() < 0.22)
                            {
                                mode = "rest";
                                restAutoTimer = 280 + rng.Next(140);
                            }
                            else
                            {
                                PickNewTarget();
                            }
                        }
                    }
                }
            }

            // Pod 042 follows smoothly behind/above A2
            double desiredPodX = -facing * (isChibi ? 42.0 : 48.0) * prefs.scale;
            double basePodH = (mode == "rest" ? 56.0 : (isChibi ? 72.0 : 84.0)) * prefs.scale;
            double desiredPodY = -basePodH + Math.Sin(tick * 0.10) * 4.0;
            podRelX += (desiredPodX - podRelX) * 0.08;
            podRelY += (desiredPodY - podRelY) * 0.10;

            // Update Berserk embers
            if (activeBerserk)
            {
                foreach (var em in embers)
                {
                    em.life -= 1f;
                    if (em.life <= 0)
                    {
                        em.life = 18 + (float)(rng.NextDouble() * 22);
                        em.x = (float)((rng.NextDouble() - 0.5) * 46 * prefs.scale);
                        em.y = (float)(-rng.NextDouble() * 24 * prefs.scale);
                    }
                    em.x += em.vx;
                    em.y += em.vy;
                }
            }

            RenderLayeredFrame(isChibi, isMoving, activeBerserk, agentBusy);
        }

        // ============================================================
        // PER-PIXEL ALPHA RENDERER (Zero Halo, Razor-Sharp Pixel Art)
        // ============================================================
        private void RenderLayeredFrame(bool isChibi, bool isMoving, bool activeBerserk, bool agentBusy)
        {
            using (Bitmap frame = new Bitmap(WIN_W, WIN_H, PixelFormat.Format32bppPArgb))
            {
                using (Graphics g = Graphics.FromImage(frame))
                {
                    g.Clear(Color.Transparent);
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;

                    int cx = WIN_W / 2;
                    int groundY = FOOT_Y;
                    double sc = prefs.scale * (isChibi ? 0.92 : 0.86);

                    // 1. Subtle soft ground shadow (per-pixel translucent alpha!)
                    int shW = (int)((mode == "rest" ? 48 : 36) * prefs.scale);
                    int shH = (int)(7 * prefs.scale);
                    using (SolidBrush shBrush = new SolidBrush(Color.FromArgb(115, 0, 0, 0)))
                    {
                        g.FillEllipse(shBrush, cx - shW / 2, groundY - shH / 2 + 1, shW, shH);
                    }

                    // 2. Berserk crimson aura & pixel embers
                    if (activeBerserk)
                    {
                        int auraR = (int)((isChibi ? 42 : 48) * prefs.scale);
                        int auraY = groundY - (int)((isChibi ? 36 : 44) * prefs.scale);
                        using (GraphicsPath gp = new GraphicsPath())
                        {
                            gp.AddEllipse(cx - auraR, auraY - auraR, auraR * 2, auraR * 2);
                            using (PathGradientBrush pgb = new PathGradientBrush(gp))
                            {
                                int pulse = 75 + (int)(Math.Sin(tick * 0.25) * 24);
                                pgb.CenterColor = Color.FromArgb(pulse, 227, 120, 96);
                                pgb.SurroundColors = new[] { Color.FromArgb(0, 180, 50, 40) };
                                g.FillEllipse(pgb, cx - auraR, auraY - auraR, auraR * 2, auraR * 2);
                            }
                        }
                        foreach (var em in embers)
                        {
                            using (SolidBrush eb = new SolidBrush(em.life > 12 ? Color.FromArgb(225, 255, 123, 99) : Color.FromArgb(170, 166, 58, 43)))
                            {
                                g.FillRectangle(eb, (int)(cx + em.x), (int)(groundY + em.y), 2, 2);
                            }
                        }
                    }

                    // 3. Select A2 sprite key & crisp NearestNeighbor rendering
                    string prefix = isChibi ? "chibi_" : "a2_";
                    string key = prefix + "idle";
                    int yBob = 0;
                    int xOff = 0;

                    if (slashTimer > 0)
                    {
                        key = prefix + "slash";
                        xOff = (int)(facing * (isChibi ? 7 : 9) * prefs.scale);
                    }
                    else if (mode == "rest")
                    {
                        key = prefix + "sit";
                        yBob = Math.Sin(tick * 0.09) > 0.65 ? -1 : 0;
                    }
                    else if (isMoving)
                    {
                        int stepIdx = ((int)Math.Floor(walkDist / (isChibi ? 6.5 : 7.5)) % 4) + 1;
                        key = prefix + "walk_" + stepIdx;
                        yBob = (!isChibi && (stepIdx == 2 || stepIdx == 4)) ? -1 : 0;
                    }
                    else
                    {
                        yBob = Math.Sin(tick * 0.10) > 0.62 ? -1 : 0;
                    }

                    DrawSprite(g, key, cx + xOff, groundY + yBob, facing, sc);
                    DrawSprite(g, "pod042", (int)(cx + podRelX), (int)(groundY + podRelY + 22 * prefs.scale), facing, 0.78 * prefs.scale);

                    // Pod 042 visor blink (cyan-parchment when thinking/normal, crimson when berserk/alert)
                    bool blink = agentBusy ? (tick % 16 < 9) : (tick % 64 < 9);
                    if (blink)
                    {
                        Color vc = activeBerserk ? Color.FromArgb(245, 227, 120, 96) : Color.FromArgb(245, 156, 194, 199);
                        using (SolidBrush vb = new SolidBrush(vc))
                        {
                            int vx = (int)(cx + podRelX + facing * 2 * prefs.scale);
                            int vy = (int)(groundY + podRelY - 3 * prefs.scale);
                            g.FillRectangle(vb, vx, vy, Math.Max(3, (int)(4 * prefs.scale)), Math.Max(2, (int)(2 * prefs.scale)));
                        }
                    }

                    // 4. YoRHa Monochrome Speech Bubble above A2 / Pod 042
                    if (prefs.showBubbles && !string.IsNullOrEmpty(bubbleText))
                    {
                        DrawSpeechBubble(g, cx, groundY - (int)((isChibi ? 86 : 94) * prefs.scale), activeBerserk);
                    }
                }

                // Commit 32-bit premultiplied bitmap & exact screen position atomically via UpdateLayeredWindow
                int winX = (int)Math.Round(worldX - WIN_W / 2.0);
                int winY = ledgeGroundY - FOOT_Y;
                ApplyLayeredBitmap(frame, winX, winY);
            }
        }

        private void DrawSprite(Graphics g, string key, int cx, int bottomY, int dir, double scale)
        {
            SpriteEntry sp;
            if (!sprites.TryGetValue(key, out sp)) return;
            int dw = (int)Math.Round(sp.w * scale);
            int dh = (int)Math.Round(sp.h * scale);
            int ax = (int)Math.Round(sp.ax * scale);

            GraphicsState st = g.Save();
            g.InterpolationMode = InterpolationMode.NearestNeighbor;
            g.PixelOffsetMode = PixelOffsetMode.Half;
            g.TranslateTransform(cx, bottomY);
            if (dir < 0) g.ScaleTransform(-1, 1);
            g.DrawImage(sp.bmp, -ax, -dh, dw, dh);
            g.Restore(st);
        }

        private void DrawSpeechBubble(Graphics g, int cx, int anchorBottomY, bool activeBerserk)
        {
            int maxTextW = 242;
            SizeF textSize = g.MeasureString(bubbleText, textFont, maxTextW);
            int badgeW = bubbleSpeaker == "A2" ? 26 : 52;
            int padX = 8;
            int padY = 5;
            int boxW = Math.Min(WIN_W - 12, Math.Max(136, (int)Math.Ceiling(textSize.Width) + badgeW + padX * 3 + 4));
            int boxH = Math.Max(26, (int)Math.Ceiling(textSize.Height) + padY * 2);

            int bx = Math.Max(6, Math.Min(WIN_W - boxW - 6, cx - boxW / 2));
            int by = Math.Max(4, anchorBottomY - boxH - 8);

            // Fade gently in last 10 ticks
            int alpha = bubbleLifeTicks < 10 ? Math.Max(25, bubbleLifeTicks * 23) : 234;
            bool isAlert = bubbleText.StartsWith("Alert:", StringComparison.OrdinalIgnoreCase) ||
                           bubbleText.StartsWith("WARNING:", StringComparison.OrdinalIgnoreCase);

            Color bgCol = Color.FromArgb(alpha, 22, 21, 19);
            Color borderCol = isAlert || activeBerserk
                ? Color.FromArgb(alpha, 227, 120, 96)
                : Color.FromArgb((int)(alpha * 0.72), 222, 216, 195);

            using (GraphicsPath path = RoundedRect(new Rectangle(bx, by, boxW, boxH), 6))
            using (SolidBrush bg = new SolidBrush(bgCol))
            using (Pen border = new Pen(borderCol, 1f))
            {
                g.FillPath(bg, path);
                g.DrawPath(border, path);
            }

            // Seamless pointer triangle merged cleanly into bottom edge of bubble
            int tipX = bubbleSpeaker == "POD 042"
                ? Math.Max(bx + 14, Math.Min(bx + boxW - 14, (int)(cx + podRelX)))
                : Math.Max(bx + 14, Math.Min(bx + boxW - 14, cx));
            Point[] triFill = new[] { new Point(tipX - 5, by + boxH - 1), new Point(tipX + 5, by + boxH - 1), new Point(tipX, by + boxH + 5) };
            using (SolidBrush tb = new SolidBrush(bgCol))
            using (Pen tp = new Pen(borderCol, 1f))
            {
                g.FillPolygon(tb, triFill);
                g.DrawLine(tp, tipX - 5, by + boxH, tipX, by + boxH + 5);
                g.DrawLine(tp, tipX + 5, by + boxH, tipX, by + boxH + 5);
            }

            // Speaker badge pill
            Rectangle badgeRect = new Rectangle(bx + padX, by + padY, badgeW, 15);
            Color badgeTextCol = isAlert ? Color.FromArgb(alpha, 227, 120, 96) : Color.FromArgb(alpha, 238, 233, 216);
            using (SolidBrush bbg = new SolidBrush(Color.FromArgb(alpha, 35, 33, 29)))
            using (Pen bpen = new Pen(Color.FromArgb((int)(alpha * 0.5), 222, 216, 195), 1f))
            using (SolidBrush btxt = new SolidBrush(badgeTextCol))
            {
                g.FillRectangle(bbg, badgeRect);
                g.DrawRectangle(bpen, badgeRect);
                g.DrawString(bubbleSpeaker, badgeFont, btxt, badgeRect, centerFmt);
            }

            // Dialogue text
            RectangleF textRect = new RectangleF(bx + padX + badgeW + 6, by + padY, boxW - badgeW - padX * 2 - 4, boxH - padY);
            using (SolidBrush tbrush = new SolidBrush(Color.FromArgb(alpha, 222, 216, 195)))
            {
                g.DrawString(bubbleText, textFont, tbrush, textRect, leftFmt);
            }
        }

        private static GraphicsPath RoundedRect(Rectangle r, int radius)
        {
            GraphicsPath p = new GraphicsPath();
            int d = radius * 2;
            p.AddArc(r.X, r.Y, d, d, 180, 90);
            p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }

        private void ApplyLayeredBitmap(Bitmap bitmap, int screenX, int screenY)
        {
            IntPtr screenDc = GetDC(IntPtr.Zero);
            IntPtr memDc = CreateCompatibleDC(screenDc);
            IntPtr hBitmap = IntPtr.Zero;
            IntPtr oldBitmap = IntPtr.Zero;
            try
            {
                hBitmap = bitmap.GetHbitmap(Color.FromArgb(0));
                oldBitmap = SelectObject(memDc, hBitmap);
                SIZE size = new SIZE(bitmap.Width, bitmap.Height);
                POINT pointSource = new POINT(0, 0);
                POINT topPos = new POINT(screenX, screenY);
                BLENDFUNCTION blend = new BLENDFUNCTION
                {
                    BlendOp = AC_SRC_OVER,
                    BlendFlags = 0,
                    SourceConstantAlpha = 255,
                    AlphaFormat = AC_SRC_ALPHA
                };
                UpdateLayeredWindow(this.Handle, screenDc, ref topPos, ref size, memDc, ref pointSource, 0, ref blend, ULW_ALPHA);
            }
            finally
            {
                ReleaseDC(IntPtr.Zero, screenDc);
                if (hBitmap != IntPtr.Zero)
                {
                    SelectObject(memDc, oldBitmap);
                    DeleteObject(hBitmap);
                }
                DeleteDC(memDc);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                foreach (var sp in sprites.Values) if (sp.bmp != null) sp.bmp.Dispose();
                badgeFont.Dispose();
                textFont.Dispose();
                leftFmt.Dispose();
                centerFmt.Dispose();
            }
            base.Dispose(disposing);
        }
    }

    // Dark YoRHa monochrome styling for the right-click context menu
    public class DarkYorhaMenuRenderer : ToolStripProfessionalRenderer
    {
        public DarkYorhaMenuRenderer() : base(new DarkYorhaColorTable()) { }
        protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e)
        {
            e.TextColor = e.Item.Enabled ? Color.FromArgb(222, 216, 195) : Color.FromArgb(130, 124, 110);
            base.OnRenderItemText(e);
        }
    }

    public class DarkYorhaColorTable : ProfessionalColorTable
    {
        public override Color MenuBorder { get { return Color.FromArgb(72, 68, 59); } }
        public override Color MenuItemBorder { get { return Color.FromArgb(145, 138, 120); } }
        public override Color MenuItemSelected { get { return Color.FromArgb(46, 43, 38); } }
        public override Color ToolStripDropDownBackground { get { return Color.FromArgb(22, 21, 19); } }
        public override Color ImageMarginGradientBegin { get { return Color.FromArgb(28, 26, 23); } }
        public override Color ImageMarginGradientMiddle { get { return Color.FromArgb(28, 26, 23); } }
        public override Color ImageMarginGradientEnd { get { return Color.FromArgb(28, 26, 23); } }
        public override Color SeparatorDark { get { return Color.FromArgb(52, 49, 43); } }
        public override Color CheckBackground { get { return Color.FromArgb(55, 52, 46); } }
        public override Color CheckSelectedBackground { get { return Color.FromArgb(68, 64, 56); } }
    }

    static class Program
    {
        [DllImport("user32.dll")]
        static extern bool SetProcessDPIAware();

        [STAThread]
        static void Main(string[] args)
        {
            SetProcessDPIAware();

            // Single-instance guard (allows --restart to cleanly replace an older instance)
            bool restart = false;
            string spritesPath = "";
            for (int i = 0; i < args.Length; i++)
            {
                if (args[i] == "--sprites" && i + 1 < args.Length) spritesPath = args[++i];
                else if (args[i] == "--restart") restart = true;
            }

            if (restart)
            {
                int myPid = Process.GetCurrentProcess().Id;
                foreach (var p in Process.GetProcessesByName("UnitA2Overlay"))
                {
                    if (p.Id != myPid) { try { p.Kill(); p.WaitForExit(1500); } catch { } }
                }
            }

            bool createdNew;
            using (Mutex mutex = new Mutex(true, "Local\\AgyNier_UnitA2Overlay_SingleInstance", out createdNew))
            {
                if (!createdNew) return;

                if (string.IsNullOrEmpty(spritesPath))
                {
                    string exeDir = AppDomain.CurrentDomain.BaseDirectory;
                    string candidate = Path.Combine(exeDir, "sprites_pack.json");
                    if (File.Exists(candidate)) spritesPath = candidate;
                }
                if (string.IsNullOrEmpty(spritesPath) || !File.Exists(spritesPath))
                {
                    MessageBox.Show("Unit A2 sprites_pack.json not found.", "Unit A2 Overlay", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                Application.Run(new UnitA2Form(spritesPath));
            }
        }
    }
}
