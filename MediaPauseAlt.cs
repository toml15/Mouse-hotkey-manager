using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;
using Microsoft.Win32;

namespace MediaPauseAlt
{
    static class Program
    {
        private static Mutex mutex = null;

        [STAThread]
        static void Main(string[] args)
        {
            try
            {
                bool createdNew;
                mutex = new Mutex(true, "MediaPauseAlt_SingleInstance_Mutex_9988", out createdNew);
                if (!createdNew)
                {
                    MessageBox.Show("MediaPauseAlt läuft bereits in der Taskleiste!\nKlicke mit der rechten Maustaste auf das Symbol neben der Uhrzeit, um das Overlay zu öffnen.", 
                                    "MediaPauseAlt", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);

                bool showOverlay = (args != null && args.Length > 0 && (args[0] == "--overlay" || args[0] == "--settings"));
                Application.Run(new TrayApplicationContext(showOverlay));
            }
            catch (Exception ex)
            {
                try
                {
                    string dir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "MediaPauseAlt");
                    if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
                    File.WriteAllText(Path.Combine(dir, "debug.log"), ex.ToString());
                }
                catch { }
                MessageBox.Show("Fehler beim Starten: " + ex.Message, "MediaPauseAlt Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    public static class Logger
    {
        private static readonly Queue<string> logQueue = new Queue<string>();
        private static readonly object queueLock = new object();
        private static bool isWorkerRunning = false;

        private static string LogPath
        {
            get
            {
                string appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
                string dir = Path.Combine(appData, "MediaPauseAlt");
                if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
                return Path.Combine(dir, "actions.log");
            }
        }

        public static event Action<string> OnLogAdded;

        public static void Log(string message)
        {
            string timestamp = DateTime.Now.ToString("HH:mm:ss.fff");
            string line = "[" + timestamp + "] " + message;

            lock (queueLock)
            {
                logQueue.Enqueue(line);
                if (!isWorkerRunning)
                {
                    isWorkerRunning = true;
                    ThreadPool.QueueUserWorkItem(ProcessLogQueue);
                }
            }

            if (OnLogAdded != null)
            {
                try
                {
                    OnLogAdded(line);
                }
                catch { }
            }
        }

        private static void ProcessLogQueue(object state)
        {
            while (true)
            {
                string line = null;
                lock (queueLock)
                {
                    if (logQueue.Count > 0)
                    {
                        line = logQueue.Dequeue();
                    }
                    else
                    {
                        isWorkerRunning = false;
                        break;
                    }
                }

                if (line != null)
                {
                    try
                    {
                        File.AppendAllText(LogPath, line + Environment.NewLine);
                    }
                    catch { }
                }
            }
        }
    }

    public class KeyItem
    {
        public int VkCode { get; set; }
        public string Name { get; set; }

        public KeyItem(int vk, string name)
        {
            this.VkCode = vk;
            this.Name = name;
        }

        public override string ToString()
        {
            return Name;
        }
    }

    public class ActionItem
    {
        public string Key { get; set; }
        public string DisplayName { get; set; }

        public ActionItem(string key, string displayName)
        {
            this.Key = key;
            this.DisplayName = displayName;
        }

        public override string ToString()
        {
            return DisplayName;
        }
    }

    public class ButtonProfile
    {
        public string ButtonId = "XButton1"; // XButton1, XButton2, Middle, Right, Left
        public bool Enabled = true;
        public bool RequireAlt = true;
        public bool RequireCtrl = false;
        public bool RequireShift = false;
        public bool RequireWin = false;
        public int CustomKeyVk = 0;
        public string CustomKeyName = "Keine";
        public string Action = "PlayPause";
        public string CustomAppPath = "";
        public bool SuppressClick = true;

        public ButtonProfile Clone()
        {
            return new ButtonProfile()
            {
                ButtonId = this.ButtonId,
                Enabled = this.Enabled,
                RequireAlt = this.RequireAlt,
                RequireCtrl = this.RequireCtrl,
                RequireShift = this.RequireShift,
                RequireWin = this.RequireWin,
                CustomKeyVk = this.CustomKeyVk,
                CustomKeyName = this.CustomKeyName,
                Action = this.Action,
                CustomAppPath = this.CustomAppPath,
                SuppressClick = this.SuppressClick
            };
        }

        public string GetButtonDisplayName()
        {
            if (ButtonId == "XButton1") return "Maustaste 4 (Zurück)";
            if (ButtonId == "XButton2") return "Maustaste 5 (Vorwärts)";
            if (ButtonId == "Middle") return "Mittelklick (Mausrad)";
            if (ButtonId == "Right") return "Rechtsklick";
            if (ButtonId == "Left") return "Linksklick";
            return ButtonId;
        }

        public string GetComboText()
        {
            if (!Enabled) return "(Deaktiviert)";

            string mods = "";
            if (RequireCtrl) mods += "Strg + ";
            if (RequireAlt) mods += "Alt + ";
            if (RequireShift) mods += "Shift + ";
            if (RequireWin) mods += "Win + ";
            if (CustomKeyVk > 0 && !string.IsNullOrEmpty(CustomKeyName) && CustomKeyName != "Keine")
            {
                mods += CustomKeyName + " + ";
            }

            string btn = GetButtonDisplayName();
            return (mods + btn).Trim();
        }

        public string GetActionText()
        {
            if (!Enabled) return "Deaktiviert";
            switch (Action)
            {
                // Medien
                case "PlayPause": return "⏯ Wiedergabe / Pause";
                case "Stop": return "⏹ Stopp";
                case "NextTrack": return "⏭ Nächster Titel";
                case "PrevTrack": return "⏮ Vorheriger Titel";
                case "VolUp": return "🔊 Lautstärke höher";
                case "VolDown": return "🔉 Lautstärke niedriger";
                case "Mute": return "🔇 Stummschalten";

                // Maus
                case "DoubleClick": return "🖱️ Doppelklick";
                case "MiddleClick": return "🖱️ Mittelklick";
                case "RightClick": return "🖱️ Rechtsklick";
                case "ScrollUp": return "🔼 Nach oben scrollen";
                case "ScrollDown": return "🔽 Nach unten scrollen";
                case "ScrollLeft": return "◀️ Nach links scrollen";
                case "ScrollRight": return "▶️ Nach rechts scrollen";
                case "BrowserBack": return "🔙 Zurück (Browser)";
                case "BrowserForward": return "🔜 Vorwärts (Browser)";

                // Bearbeitung
                case "Copy": return "📋 Kopieren (Strg + C)";
                case "Cut": return "✂️ Ausschneiden (Strg + X)";
                case "Paste": return "📥 Einfügen (Strg + V)";
                case "Undo": return "↩️ Rückgängig (Strg + Z)";
                case "Redo": return "↪️ Wiederholen (Strg + Y)";
                case "SelectAll": return "🔤 Alles auswählen (Strg + A)";
                case "Find": return "🔍 Suchen (Strg + F)";
                case "Save": return "💾 Speichern (Strg + S)";

                // Windows
                case "Screenshot": return "📸 Screenshot (Snipping Tool)";
                case "Desktop": return "🪟 Desktop anzeigen (Win + D)";
                case "TaskView": return "📑 Task-Ansicht (Win + Tab)";
                case "AltTab": return "🔄 Fenster wechseln (Alt + Tab)";
                case "CloseTab": return "❌ Tab schließen (Strg + W)";
                case "CloseWindow": return "🛑 Fenster schließen (Alt + F4)";
                case "NewTab": return "➕ Neuer Tab (Strg + T)";
                case "Refresh": return "🔄 Seite neu laden (F5)";
                case "LockPC": return "🔒 PC sperren (Win + L)";
                case "Explorer": return "📁 Explorer öffnen";
                case "Settings": return "⚙️ Windows Einstellungen";
                case "StartApp": return "🚀 App starten";

                default: return "⏯ Wiedergabe / Pause";
            }
        }
    }

    public class AppSettings
    {
        public bool Autostart = true;
        public bool ShowOsd = true;
        public Dictionary<string, ButtonProfile> Profiles = new Dictionary<string, ButtonProfile>();

        private static readonly object configLock = new object();

        public AppSettings()
        {
            // Initial defaults for all 5 mouse buttons
            Profiles["XButton1"] = new ButtonProfile { ButtonId = "XButton1", Enabled = true, RequireAlt = true, Action = "PlayPause" };
            Profiles["XButton2"] = new ButtonProfile { ButtonId = "XButton2", Enabled = false, RequireAlt = true, Action = "Screenshot" };
            Profiles["Middle"] = new ButtonProfile { ButtonId = "Middle", Enabled = false, RequireAlt = true, Action = "DoubleClick" };
            Profiles["Right"] = new ButtonProfile { ButtonId = "Right", Enabled = false, RequireAlt = true, Action = "Copy" };
            Profiles["Left"] = new ButtonProfile { ButtonId = "Left", Enabled = false, RequireAlt = true, Action = "Paste" };
        }

        private static string ConfigPath
        {
            get
            {
                string appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
                string dir = Path.Combine(appData, "MediaPauseAlt");
                if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
                return Path.Combine(dir, "settings.ini");
            }
        }

        public static AppSettings Load()
        {
            AppSettings s = new AppSettings();
            lock (configLock)
            {
                try
                {
                    if (File.Exists(ConfigPath))
                    {
                        string currentSection = "Global";
                        foreach (string line in File.ReadAllLines(ConfigPath))
                        {
                            string trimmed = line.Trim();
                            if (string.IsNullOrEmpty(trimmed) || trimmed.StartsWith("#")) continue;

                            if (trimmed.StartsWith("[") && trimmed.EndsWith("]"))
                            {
                                currentSection = trimmed.Substring(1, trimmed.Length - 2).Trim();
                                continue;
                            }

                            int idx = trimmed.IndexOf('=');
                            if (idx > 0)
                            {
                                string key = trimmed.Substring(0, idx).Trim();
                                string val = trimmed.Substring(idx + 1).Trim();

                                if (currentSection == "Global" || currentSection == "Settings")
                                {
                                    if (string.Compare(key, "Autostart", true) == 0) bool.TryParse(val, out s.Autostart);
                                    else if (string.Compare(key, "ShowOsd", true) == 0) bool.TryParse(val, out s.ShowOsd);

                                    // Legacy migration into XButton1
                                    if (s.Profiles.ContainsKey("XButton1"))
                                    {
                                        ButtonProfile p = s.Profiles["XButton1"];
                                        if (string.Compare(key, "RequireAlt", true) == 0) bool.TryParse(val, out p.RequireAlt);
                                        else if (string.Compare(key, "RequireCtrl", true) == 0) bool.TryParse(val, out p.RequireCtrl);
                                        else if (string.Compare(key, "RequireShift", true) == 0) bool.TryParse(val, out p.RequireShift);
                                        else if (string.Compare(key, "RequireWin", true) == 0) bool.TryParse(val, out p.RequireWin);
                                        else if (string.Compare(key, "CustomKeyVk", true) == 0) int.TryParse(val, out p.CustomKeyVk);
                                        else if (string.Compare(key, "CustomKeyName", true) == 0) p.CustomKeyName = val;
                                        else if (string.Compare(key, "Action", true) == 0) p.Action = val;
                                        else if (string.Compare(key, "CustomAppPath", true) == 0) p.CustomAppPath = val;
                                        else if (string.Compare(key, "SuppressClick", true) == 0) bool.TryParse(val, out p.SuppressClick);
                                    }
                                }
                                else if (s.Profiles.ContainsKey(currentSection))
                                {
                                    ButtonProfile p = s.Profiles[currentSection];
                                    if (string.Compare(key, "Enabled", true) == 0) bool.TryParse(val, out p.Enabled);
                                    else if (string.Compare(key, "RequireAlt", true) == 0) bool.TryParse(val, out p.RequireAlt);
                                    else if (string.Compare(key, "RequireCtrl", true) == 0) bool.TryParse(val, out p.RequireCtrl);
                                    else if (string.Compare(key, "RequireShift", true) == 0) bool.TryParse(val, out p.RequireShift);
                                    else if (string.Compare(key, "RequireWin", true) == 0) bool.TryParse(val, out p.RequireWin);
                                    else if (string.Compare(key, "CustomKeyVk", true) == 0) int.TryParse(val, out p.CustomKeyVk);
                                    else if (string.Compare(key, "CustomKeyName", true) == 0) p.CustomKeyName = val;
                                    else if (string.Compare(key, "Action", true) == 0) p.Action = val;
                                    else if (string.Compare(key, "CustomAppPath", true) == 0) p.CustomAppPath = val;
                                    else if (string.Compare(key, "SuppressClick", true) == 0) bool.TryParse(val, out p.SuppressClick);
                                }
                            }
                        }
                    }
                }
                catch { }
            }
            return s;
        }

        public void Save()
        {
            lock (configLock)
            {
                try
                {
                    List<string> lines = new List<string>();
                    lines.Add("[Global]");
                    lines.Add("Autostart=" + Autostart);
                    lines.Add("ShowOsd=" + ShowOsd);
                    lines.Add("");

                    string[] buttonKeys = new string[] { "XButton1", "XButton2", "Middle", "Right", "Left" };
                    foreach (string bKey in buttonKeys)
                    {
                        if (Profiles.ContainsKey(bKey))
                        {
                            ButtonProfile p = Profiles[bKey];
                            lines.Add("[" + bKey + "]");
                            lines.Add("Enabled=" + p.Enabled);
                            lines.Add("RequireAlt=" + p.RequireAlt);
                            lines.Add("RequireCtrl=" + p.RequireCtrl);
                            lines.Add("RequireShift=" + p.RequireShift);
                            lines.Add("RequireWin=" + p.RequireWin);
                            lines.Add("CustomKeyVk=" + p.CustomKeyVk);
                            lines.Add("CustomKeyName=" + p.CustomKeyName);
                            lines.Add("Action=" + p.Action);
                            lines.Add("CustomAppPath=" + p.CustomAppPath);
                            lines.Add("SuppressClick=" + p.SuppressClick);
                            lines.Add("");
                        }
                    }

                    File.WriteAllLines(ConfigPath, lines.ToArray());
                }
                catch { }
            }
        }

        public AppSettings Clone()
        {
            AppSettings clone = new AppSettings();
            clone.Autostart = this.Autostart;
            clone.ShowOsd = this.ShowOsd;
            foreach (var kvp in this.Profiles)
            {
                clone.Profiles[kvp.Key] = kvp.Value.Clone();
            }
            return clone;
        }

        public int GetActiveProfilesCount()
        {
            int count = 0;
            foreach (var p in Profiles.Values)
            {
                if (p.Enabled) count++;
            }
            return count;
        }

        public string GetOverviewSummary()
        {
            List<string> active = new List<string>();
            string[] buttonKeys = new string[] { "XButton1", "XButton2", "Middle", "Right", "Left" };
            foreach (string k in buttonKeys)
            {
                if (Profiles.ContainsKey(k) && Profiles[k].Enabled)
                {
                    active.Add(Profiles[k].GetComboText() + " ➔ " + Profiles[k].GetActionText());
                }
            }
            if (active.Count == 0) return "Keine Hotkeys aktiv";
            return string.Join(" | ", active.ToArray());
        }
    }

    public class TrayApplicationContext : ApplicationContext
    {
        private NotifyIcon trayIcon;
        private ContextMenuStrip trayMenu;
        private ToolStripMenuItem statusMenuItem;
        private ToolStripMenuItem enableMenuItem;
        private ToolStripMenuItem overlayMenuItem;
        private ToolStripMenuItem autostartMenuItem;
        private ToolStripMenuItem osdMenuItem;

        private IntPtr hookId = IntPtr.Zero;
        private WinApi.LowLevelMouseProc mouseProc;
        private bool isEnabled = true;
        private AppSettings settings;
        private OverlayForm overlayForm = null;
        private System.Windows.Forms.Timer watchdogTimer;

        // Suppression state flags for full DOWN and UP block
        private volatile bool suppressXButton1Up = false;
        private volatile bool suppressXButton2Up = false;
        private volatile bool suppressLeftUp = false;
        private volatile bool suppressMiddleUp = false;
        private volatile bool suppressRightUp = false;

        public TrayApplicationContext(bool showOverlayImmediately)
        {
            settings = AppSettings.Load();

            mouseProc = HookCallback;
            SetHook();

            Logger.Log("=== Hotkey & Mouse Manager initialisiert ===");
            Logger.Log("Aktive Profile: " + settings.GetActiveProfilesCount() + " aktiv (" + settings.GetOverviewSummary() + ")");

            // Build Tray Menu
            trayMenu = new ContextMenuStrip();
            trayMenu.Font = new Font("Segoe UI", 9F);

            statusMenuItem = new ToolStripMenuItem("Hotkey & Mouse Manager (" + settings.GetActiveProfilesCount() + " aktiv)") { Enabled = false };
            trayMenu.Items.Add(statusMenuItem);
            trayMenu.Items.Add(new ToolStripSeparator());

            overlayMenuItem = new ToolStripMenuItem("⚙️ Tasten-Overlay & Profile öffnen...", null, (s, e) => ShowOverlay());
            overlayMenuItem.Font = new Font(trayMenu.Font, FontStyle.Bold);
            trayMenu.Items.Add(overlayMenuItem);

            enableMenuItem = new ToolStripMenuItem("Aktiviert", null, OnToggleEnable) { Checked = true };
            trayMenu.Items.Add(enableMenuItem);

            osdMenuItem = new ToolStripMenuItem("Visuelles OSD-Overlay (Toast)", null, OnToggleOsd) { Checked = settings.ShowOsd };
            trayMenu.Items.Add(osdMenuItem);

            autostartMenuItem = new ToolStripMenuItem("Mit Windows starten (Autostart)", null, OnToggleAutostart);
            autostartMenuItem.Checked = IsAutostartEnabled();
            trayMenu.Items.Add(autostartMenuItem);

            if (!IsAutostartEnabled() && settings.Autostart)
            {
                SetAutostart(true);
                autostartMenuItem.Checked = true;
            }

            trayMenu.Items.Add(new ToolStripSeparator());
            trayMenu.Items.Add(new ToolStripMenuItem("Beenden", null, OnExit));

            // Create Tray Icon
            Icon icon = CreateTrayIcon();
            trayIcon = new NotifyIcon()
            {
                Icon = icon,
                ContextMenuStrip = trayMenu,
                Text = "Hotkey & Mouse Manager (" + settings.GetActiveProfilesCount() + " aktiv)",
                Visible = true
            };

            trayIcon.DoubleClick += (s, e) => ShowOverlay();
            trayIcon.Click += (s, e) => {
                MouseEventArgs me = e as MouseEventArgs;
                if (me != null && me.Button == MouseButtons.Left) ShowOverlay();
            };

            // Watchdog timer to ensure hook stays active forever
            watchdogTimer = new System.Windows.Forms.Timer();
            watchdogTimer.Interval = 5000;
            watchdogTimer.Tick += (s, e) => {
                if (hookId == IntPtr.Zero && isEnabled)
                {
                    SetHook();
                }
            };
            watchdogTimer.Start();

            if (showOverlayImmediately)
            {
                ShowOverlay();
            }
            else
            {
                trayIcon.ShowBalloonTip(3000, "Hotkey & Mouse Manager Aktiv", 
                    settings.GetActiveProfilesCount() + " Maustasten-Hotkeys aktiv.\nKlicke auf das Symbol für die Einstellungen.", ToolTipIcon.Info);
            }
        }

        public void ShowOverlay()
        {
            if (overlayForm == null || overlayForm.IsDisposed)
            {
                overlayForm = new OverlayForm(settings, OnSettingsSaved);
            }
            overlayForm.Show();
            overlayForm.WindowState = FormWindowState.Normal;
            overlayForm.BringToFront();
            overlayForm.Activate();
        }

        private void OnSettingsSaved(AppSettings newSettings)
        {
            this.settings = newSettings;
            this.settings.Save();

            // Refresh hook immediately on save so it stays 100% responsive
            RefreshHook();

            Logger.Log("⚙️ Profile gespeichert (" + settings.GetActiveProfilesCount() + " aktiv): " + settings.GetOverviewSummary());

            statusMenuItem.Text = "Hotkey & Mouse Manager (" + settings.GetActiveProfilesCount() + " aktiv)";
            trayIcon.Text = "Hotkey & Mouse Manager (" + settings.GetActiveProfilesCount() + " aktiv)";
            osdMenuItem.Checked = settings.ShowOsd;

            if (autostartMenuItem.Checked != settings.Autostart)
            {
                SetAutostart(settings.Autostart);
                autostartMenuItem.Checked = settings.Autostart;
            }
        }

        private Icon CreateTrayIcon()
        {
            using (Bitmap bmp = new Bitmap(32, 32))
            {
                using (Graphics g = Graphics.FromImage(bmp))
                {
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    using (SolidBrush bgBrush = new SolidBrush(Color.FromArgb(0, 122, 204)))
                    {
                        g.FillEllipse(bgBrush, 2, 2, 28, 28);
                    }
                    using (SolidBrush fgBrush = new SolidBrush(Color.White))
                    {
                        g.FillRectangle(fgBrush, 10, 9, 4, 14);
                        g.FillRectangle(fgBrush, 18, 9, 4, 14);
                    }
                }
                IntPtr hIcon = bmp.GetHicon();
                return Icon.FromHandle(hIcon);
            }
        }

        private void SetHook()
        {
            try
            {
                using (Process curProcess = Process.GetCurrentProcess())
                using (ProcessModule curModule = curProcess.MainModule)
                {
                    hookId = WinApi.SetWindowsHookEx(WinApi.WH_MOUSE_LL, mouseProc, WinApi.GetModuleHandle(curModule.ModuleName), 0);
                }
            }
            catch (Exception ex)
            {
                Logger.Log("[HOOK-FEHLER] " + ex.Message);
            }
        }

        private void Unhook()
        {
            if (hookId != IntPtr.Zero)
            {
                WinApi.UnhookWindowsHookEx(hookId);
                hookId = IntPtr.Zero;
            }
        }

        private void RefreshHook()
        {
            Unhook();
            SetHook();
        }

        private IntPtr HookCallback(int nCode, IntPtr wParam, IntPtr lParam)
        {
            if (nCode >= 0 && isEnabled)
            {
                try
                {
                    int msg = wParam.ToInt32();
                    WinApi.MSLLHOOKSTRUCT hookStruct = (WinApi.MSLLHOOKSTRUCT)Marshal.PtrToStructure(lParam, typeof(WinApi.MSLLHOOKSTRUCT));
                    uint xbutton = (hookStruct.mouseData >> 16);

                    // 1. Check for button UP of a previously suppressed action (PREVENTS MOUSE EVENT LEAKING)
                    if (msg == WinApi.WM_XBUTTONUP && xbutton == 1 && suppressXButton1Up)
                    {
                        suppressXButton1Up = false;
                        Logger.Log("[HOOK] Standard-Mausfunktion für Maustaste 4 (UP) blockiert.");
                        return (IntPtr)1; // Consume UP
                    }
                    if (msg == WinApi.WM_XBUTTONUP && xbutton == 2 && suppressXButton2Up)
                    {
                        suppressXButton2Up = false;
                        Logger.Log("[HOOK] Standard-Mausfunktion für Maustaste 5 (UP) blockiert.");
                        return (IntPtr)1; // Consume UP
                    }
                    if (msg == WinApi.WM_LBUTTONUP && suppressLeftUp)
                    {
                        suppressLeftUp = false;
                        Logger.Log("[HOOK] Standard-Mausfunktion für Linksklick (UP) blockiert.");
                        return (IntPtr)1; // Consume UP
                    }
                    if (msg == WinApi.WM_MBUTTONUP && suppressMiddleUp)
                    {
                        suppressMiddleUp = false;
                        Logger.Log("[HOOK] Standard-Mausfunktion für Mittelklick (UP) blockiert.");
                        return (IntPtr)1; // Consume UP
                    }
                    if (msg == WinApi.WM_RBUTTONUP && suppressRightUp)
                    {
                        suppressRightUp = false;
                        Logger.Log("[HOOK] Standard-Mausfunktion für Rechtsklick (UP) blockiert.");
                        return (IntPtr)1; // Consume UP
                    }

                    // 2. Identify incoming mouse button and look up profile
                    string buttonKey = null;
                    if (msg == WinApi.WM_XBUTTONDOWN && xbutton == 1) buttonKey = "XButton1";
                    else if (msg == WinApi.WM_XBUTTONDOWN && xbutton == 2) buttonKey = "XButton2";
                    else if (msg == WinApi.WM_MBUTTONDOWN) buttonKey = "Middle";
                    else if (msg == WinApi.WM_RBUTTONDOWN) buttonKey = "Right";
                    else if (msg == WinApi.WM_LBUTTONDOWN) buttonKey = "Left";

                    if (buttonKey != null && settings.Profiles.ContainsKey(buttonKey))
                    {
                        ButtonProfile profile = settings.Profiles[buttonKey];
                        if (profile.Enabled)
                        {
                            bool altDown = (WinApi.GetAsyncKeyState(WinApi.VK_MENU) & 0x8000) != 0 ||
                                           (WinApi.GetAsyncKeyState(WinApi.VK_LMENU) & 0x8000) != 0 ||
                                           (WinApi.GetAsyncKeyState(WinApi.VK_RMENU) & 0x8000) != 0;

                            bool ctrlDown = (WinApi.GetAsyncKeyState(WinApi.VK_CONTROL) & 0x8000) != 0 ||
                                            (WinApi.GetAsyncKeyState(WinApi.VK_LCONTROL) & 0x8000) != 0 ||
                                            (WinApi.GetAsyncKeyState(WinApi.VK_RCONTROL) & 0x8000) != 0;

                            bool shiftDown = (WinApi.GetAsyncKeyState(WinApi.VK_SHIFT) & 0x8000) != 0 ||
                                             (WinApi.GetAsyncKeyState(WinApi.VK_LSHIFT) & 0x8000) != 0 ||
                                             (WinApi.GetAsyncKeyState(WinApi.VK_RSHIFT) & 0x8000) != 0;

                            bool winDown = (WinApi.GetAsyncKeyState(WinApi.VK_LWIN) & 0x8000) != 0 ||
                                           (WinApi.GetAsyncKeyState(WinApi.VK_RWIN) & 0x8000) != 0;

                            bool customKeyDown = true;
                            if (profile.CustomKeyVk > 0)
                            {
                                customKeyDown = (WinApi.GetAsyncKeyState(profile.CustomKeyVk) & 0x8000) != 0;
                            }

                            bool modifiersMatch = true;
                            if (profile.RequireAlt && !altDown) modifiersMatch = false;
                            if (profile.RequireCtrl && !ctrlDown) modifiersMatch = false;
                            if (profile.RequireShift && !shiftDown) modifiersMatch = false;
                            if (profile.RequireWin && !winDown) modifiersMatch = false;
                            if (profile.CustomKeyVk > 0 && !customKeyDown) modifiersMatch = false;

                            bool anyKeyRequired = profile.RequireAlt || profile.RequireCtrl || profile.RequireShift || profile.RequireWin || (profile.CustomKeyVk > 0);
                            if (!anyKeyRequired || modifiersMatch)
                            {
                                // Arm suppression for corresponding UP event
                                if (profile.SuppressClick)
                                {
                                    if (buttonKey == "XButton1") suppressXButton1Up = true;
                                    else if (buttonKey == "XButton2") suppressXButton2Up = true;
                                    else if (buttonKey == "Middle") suppressMiddleUp = true;
                                    else if (buttonKey == "Right") suppressRightUp = true;
                                    else if (buttonKey == "Left") suppressLeftUp = true;
                                }

                                Logger.Log(string.Format("[TRIGGER] {0} erkannt! Aktion: {1}", 
                                    profile.GetComboText(), profile.GetActionText()));

                                // Execute action asynchronously on ThreadPool
                                ActionExecutor.ExecuteAsync(profile.Action, profile.CustomAppPath, profile.CustomKeyVk);

                                if (settings.ShowOsd)
                                {
                                    string text = profile.GetActionText();
                                    OsdManager.ShowOsd(text);
                                }

                                if (profile.SuppressClick)
                                {
                                    Logger.Log("[HOOK] Standard-Mausfunktion für " + profile.GetButtonDisplayName() + " (DOWN) blockiert.");
                                    return (IntPtr)1; // Eat DOWN event
                                }
                            }
                        }
                    }
                }
                catch { }
            }
            return WinApi.CallNextHookEx(hookId, nCode, wParam, lParam);
        }

        private void OnToggleEnable(object sender, EventArgs e)
        {
            isEnabled = !isEnabled;
            enableMenuItem.Checked = isEnabled;
            trayIcon.Text = isEnabled ? "Hotkey & Mouse Manager (" + settings.GetActiveProfilesCount() + " aktiv)" : "Hotkey & Mouse Manager - Deaktiviert";
            Logger.Log("Status geändert: " + (isEnabled ? "Aktiviert" : "Deaktiviert"));
        }

        private void OnToggleOsd(object sender, EventArgs e)
        {
            settings.ShowOsd = !settings.ShowOsd;
            settings.Save();
            osdMenuItem.Checked = settings.ShowOsd;
            Logger.Log("OSD-Overlay: " + (settings.ShowOsd ? "Ein" : "Aus"));
        }

        private void OnToggleAutostart(object sender, EventArgs e)
        {
            bool newState = !autostartMenuItem.Checked;
            SetAutostart(newState);
            autostartMenuItem.Checked = newState;
            settings.Autostart = newState;
            settings.Save();
        }

        private bool IsAutostartEnabled()
        {
            try
            {
                using (RegistryKey key = Registry.CurrentUser.OpenSubKey(@"SOFTWARE\Microsoft\Windows\CurrentVersion\Run", false))
                {
                    return key != null && key.GetValue("MediaPauseAlt") != null;
                }
            }
            catch
            {
                return false;
            }
        }

        private void SetAutostart(bool enable)
        {
            try
            {
                using (RegistryKey key = Registry.CurrentUser.OpenSubKey(@"SOFTWARE\Microsoft\Windows\CurrentVersion\Run", true))
                {
                    if (enable)
                    {
                        string exePath = Application.ExecutablePath;
                        key.SetValue("MediaPauseAlt", "\"" + exePath + "\"");
                    }
                    else
                    {
                        key.DeleteValue("MediaPauseAlt", false);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Fehler beim Ändern des Autostarts: " + ex.Message, "Fehler", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void OnExit(object sender, EventArgs e)
        {
            if (watchdogTimer != null)
            {
                watchdogTimer.Stop();
                watchdogTimer.Dispose();
            }
            Unhook();
            if (trayIcon != null)
            {
                trayIcon.Visible = false;
                trayIcon.Dispose();
            }
            if (overlayForm != null && !overlayForm.IsDisposed)
            {
                overlayForm.Dispose();
            }
            ExitThread();
        }
    }

    public static class ActionExecutor
    {
        public static void ExecuteAsync(string action, string customAppPath, int customKeyVk)
        {
            ThreadPool.QueueUserWorkItem((state) =>
            {
                try
                {
                    // 1. Release ALL physically held modifier keys completely
                    ReleaseAllModifiers(customKeyVk);
                    Thread.Sleep(25);

                    // 2. Clear any active Windows Alt menu bar mode
                    DismissAltMenuMode();
                    Thread.Sleep(15);

                    // 3. Perform the target action via SendInput / Shell / Process
                    ExecuteDirect(action, customAppPath);

                    Logger.Log("[AKTION] '" + action + "' erfolgreich ausgeführt!");
                }
                catch (Exception ex)
                {
                    Logger.Log("[FEHLER] Bei Ausführung von " + action + ": " + ex.Message);
                }
            });
        }

        private static void DismissAltMenuMode()
        {
            WinApi.keybd_event((byte)WinApi.VK_MENU, 0, WinApi.KEYEVENTF_KEYUP, UIntPtr.Zero);
            WinApi.keybd_event(0xA4, 0, WinApi.KEYEVENTF_KEYUP, UIntPtr.Zero); // LMENU
            WinApi.keybd_event(0xA5, 0, WinApi.KEYEVENTF_KEYUP, UIntPtr.Zero); // RMENU
        }

        public static void ReleaseAllModifiers(int customKeyVk)
        {
            List<WinApi.INPUT> inputs = new List<WinApi.INPUT>();

            ushort[] modKeys = new ushort[] {
                0x12, 0xA4, 0xA5, // VK_MENU, VK_LMENU, VK_RMENU (Alt)
                0x11, 0xA2, 0xA3, // VK_CONTROL, VK_LCONTROL, VK_RCONTROL (Ctrl)
                0x10, 0xA0, 0xA1, // VK_SHIFT, VK_LSHIFT, VK_RSHIFT (Shift)
                0x5B, 0x5C        // VK_LWIN, VK_RWIN (Win)
            };

            foreach (ushort vk in modKeys)
            {
                if ((WinApi.GetAsyncKeyState(vk) & 0x8000) != 0)
                {
                    inputs.Add(CreateKeyInput(vk, WinApi.KEYEVENTF_KEYUP));
                }
            }

            if (customKeyVk > 0 && (WinApi.GetAsyncKeyState(customKeyVk) & 0x8000) != 0)
            {
                inputs.Add(CreateKeyInput((ushort)customKeyVk, WinApi.KEYEVENTF_KEYUP));
            }

            if (inputs.Count > 0)
            {
                WinApi.SendInput((uint)inputs.Count, inputs.ToArray(), Marshal.SizeOf(typeof(WinApi.INPUT)));
            }
        }

        private static void ExecuteDirect(string action, string customAppPath)
        {
            switch (action)
            {
                // --- Medien ---
                case "PlayPause":
                    SendKey(WinApi.VK_MEDIA_PLAY_PAUSE, true);
                    break;
                case "Stop":
                    SendKey(WinApi.VK_MEDIA_STOP, true);
                    break;
                case "NextTrack":
                    SendKey(WinApi.VK_MEDIA_NEXT_TRACK, true);
                    break;
                case "PrevTrack":
                    SendKey(WinApi.VK_MEDIA_PREV_TRACK, true);
                    break;
                case "VolUp":
                    SendKey(WinApi.VK_VOLUME_UP, true);
                    break;
                case "VolDown":
                    SendKey(WinApi.VK_VOLUME_DOWN, true);
                    break;
                case "Mute":
                    SendKey(WinApi.VK_VOLUME_MUTE, true);
                    break;

                // --- Bearbeitung & Befehle ---
                case "Copy":
                    SendCombo(WinApi.VK_CONTROL, 0x43); // Ctrl + C
                    break;
                case "Cut":
                    SendCombo(WinApi.VK_CONTROL, 0x58); // Ctrl + X
                    break;
                case "Paste":
                    SendCombo(WinApi.VK_CONTROL, 0x56); // Ctrl + V
                    break;
                case "Undo":
                    SendCombo(WinApi.VK_CONTROL, 0x5A); // Ctrl + Z
                    break;
                case "Redo":
                    SendCombo(WinApi.VK_CONTROL, 0x59); // Ctrl + Y
                    break;
                case "SelectAll":
                    SendCombo(WinApi.VK_CONTROL, 0x41); // Ctrl + A
                    break;
                case "Find":
                    SendCombo(WinApi.VK_CONTROL, 0x46); // Ctrl + F
                    break;
                case "Save":
                    SendCombo(WinApi.VK_CONTROL, 0x53); // Ctrl + S
                    break;

                // --- Tabs & Fenster ---
                case "CloseTab":
                    SendCombo(WinApi.VK_CONTROL, 0x57); // Ctrl + W
                    break;
                case "NewTab":
                    SendCombo(WinApi.VK_CONTROL, 0x54); // Ctrl + T
                    break;
                case "CloseWindow":
                    SendCombo(WinApi.VK_MENU, WinApi.VK_F4); // Alt + F4
                    break;
                case "Refresh":
                    SendKey(WinApi.VK_F5, false); // F5
                    break;
                case "BrowserBack":
                    SendKey(WinApi.VK_BROWSER_BACK, true);
                    break;
                case "BrowserForward":
                    SendKey(WinApi.VK_BROWSER_FORWARD, true);
                    break;

                // --- Windows & System ---
                case "Screenshot":
                    try
                    {
                        Process.Start(new ProcessStartInfo("ms-screenclip:") { UseShellExecute = true });
                    }
                    catch
                    {
                        SendWinShiftS(); // Fallback Win + Shift + S
                    }
                    break;
                case "Desktop":
                    ToggleDesktop();
                    break;
                case "TaskView":
                    SendCombo(WinApi.VK_LWIN, WinApi.VK_TAB); // Win + Tab
                    break;
                case "AltTab":
                    SendCombo(WinApi.VK_MENU, WinApi.VK_TAB); // Alt + Tab
                    break;
                case "LockPC":
                    WinApi.LockWorkStation();
                    break;
                case "Explorer":
                    Process.Start("explorer.exe");
                    break;
                case "Settings":
                    Process.Start(new ProcessStartInfo("ms-settings:") { UseShellExecute = true });
                    break;

                // --- Maus-Aktionen ---
                case "DoubleClick":
                    SendMouseClick(WinApi.MOUSEEVENTF_LEFTDOWN, WinApi.MOUSEEVENTF_LEFTUP, 2);
                    break;
                case "MiddleClick":
                    SendMouseClick(WinApi.MOUSEEVENTF_MIDDLEDOWN, WinApi.MOUSEEVENTF_MIDDLEUP, 1);
                    break;
                case "RightClick":
                    SendMouseClick(WinApi.MOUSEEVENTF_RIGHTDOWN, WinApi.MOUSEEVENTF_RIGHTUP, 1);
                    break;
                case "ScrollUp":
                    SendMouseWheel(240, false);
                    break;
                case "ScrollDown":
                    SendMouseWheel(-240, false);
                    break;
                case "ScrollLeft":
                    SendMouseWheel(-240, true);
                    break;
                case "ScrollRight":
                    SendMouseWheel(240, true);
                    break;

                // --- Start-App ---
                case "StartApp":
                    if (!string.IsNullOrEmpty(customAppPath) && File.Exists(customAppPath))
                    {
                        try
                        {
                            Process.Start(new ProcessStartInfo(customAppPath) { UseShellExecute = true });
                        }
                        catch { }
                    }
                    break;
            }
        }

        private static void ToggleDesktop()
        {
            try
            {
                Type shellType = Type.GetTypeFromProgID("Shell.Application");
                if (shellType != null)
                {
                    object shell = Activator.CreateInstance(shellType);
                    shellType.InvokeMember("ToggleDesktop", System.Reflection.BindingFlags.InvokeMethod, null, shell, null);
                    return;
                }
            }
            catch { }
            SendCombo(WinApi.VK_LWIN, 0x44); // Fallback: Win + D
        }

        public static void SendKey(ushort vk, bool isExtended)
        {
            uint extraFlags = isExtended ? WinApi.KEYEVENTF_EXTENDEDKEY : 0;
            ushort scan = (ushort)WinApi.MapVirtualKey(vk, 0);

            WinApi.INPUT[] inputs = new WinApi.INPUT[2];
            inputs[0] = CreateKeyInput(vk, scan, extraFlags);
            inputs[1] = CreateKeyInput(vk, scan, extraFlags | WinApi.KEYEVENTF_KEYUP);

            WinApi.SendInput(2, inputs, Marshal.SizeOf(typeof(WinApi.INPUT)));
        }

        public static void SendCombo(ushort modVk, ushort keyVk)
        {
            ushort modScan = (ushort)WinApi.MapVirtualKey(modVk, 0);
            ushort keyScan = (ushort)WinApi.MapVirtualKey(keyVk, 0);

            WinApi.INPUT[] inputs = new WinApi.INPUT[4];
            inputs[0] = CreateKeyInput(modVk, modScan, 0);
            inputs[1] = CreateKeyInput(keyVk, keyScan, 0);
            inputs[2] = CreateKeyInput(keyVk, keyScan, WinApi.KEYEVENTF_KEYUP);
            inputs[3] = CreateKeyInput(modVk, modScan, WinApi.KEYEVENTF_KEYUP);

            WinApi.SendInput(4, inputs, Marshal.SizeOf(typeof(WinApi.INPUT)));
        }

        public static void SendWinShiftS()
        {
            ushort winScan = (ushort)WinApi.MapVirtualKey(WinApi.VK_LWIN, 0);
            ushort shiftScan = (ushort)WinApi.MapVirtualKey(WinApi.VK_SHIFT, 0);
            ushort sScan = (ushort)WinApi.MapVirtualKey(0x53, 0); // 'S'

            WinApi.INPUT[] inputs = new WinApi.INPUT[6];
            inputs[0] = CreateKeyInput(WinApi.VK_LWIN, winScan, 0);
            inputs[1] = CreateKeyInput(WinApi.VK_SHIFT, shiftScan, 0);
            inputs[2] = CreateKeyInput(0x53, sScan, 0);
            inputs[3] = CreateKeyInput(0x53, sScan, WinApi.KEYEVENTF_KEYUP);
            inputs[4] = CreateKeyInput(WinApi.VK_SHIFT, shiftScan, WinApi.KEYEVENTF_KEYUP);
            inputs[5] = CreateKeyInput(WinApi.VK_LWIN, winScan, WinApi.KEYEVENTF_KEYUP);

            WinApi.SendInput(6, inputs, Marshal.SizeOf(typeof(WinApi.INPUT)));
        }

        public static void SendMouseWheel(int delta, bool horizontal)
        {
            WinApi.INPUT[] inputs = new WinApi.INPUT[1];
            inputs[0] = new WinApi.INPUT();
            inputs[0].type = WinApi.INPUT_MOUSE;
            inputs[0].U.mi.dx = 0;
            inputs[0].U.mi.dy = 0;
            inputs[0].U.mi.mouseData = delta;
            inputs[0].U.mi.dwFlags = horizontal ? WinApi.MOUSEEVENTF_HWHEEL : WinApi.MOUSEEVENTF_WHEEL;
            inputs[0].U.mi.time = 0;
            inputs[0].U.mi.dwExtraInfo = IntPtr.Zero;

            WinApi.SendInput(1, inputs, Marshal.SizeOf(typeof(WinApi.INPUT)));
        }

        public static void SendMouseClick(uint downFlag, uint upFlag, int count)
        {
            List<WinApi.INPUT> inputs = new List<WinApi.INPUT>();
            for (int i = 0; i < count; i++)
            {
                WinApi.INPUT down = new WinApi.INPUT();
                down.type = WinApi.INPUT_MOUSE;
                down.U.mi.dwFlags = downFlag;
                inputs.Add(down);

                WinApi.INPUT up = new WinApi.INPUT();
                up.type = WinApi.INPUT_MOUSE;
                up.U.mi.dwFlags = upFlag;
                inputs.Add(up);
            }
            WinApi.SendInput((uint)inputs.Count, inputs.ToArray(), Marshal.SizeOf(typeof(WinApi.INPUT)));
        }

        private static WinApi.INPUT CreateKeyInput(ushort vk, uint dwFlags)
        {
            return CreateKeyInput(vk, (ushort)WinApi.MapVirtualKey(vk, 0), dwFlags);
        }

        private static WinApi.INPUT CreateKeyInput(ushort vk, ushort scan, uint dwFlags)
        {
            WinApi.INPUT input = new WinApi.INPUT();
            input.type = WinApi.INPUT_KEYBOARD;
            input.U.ki.wVk = vk;
            input.U.ki.wScan = scan;
            input.U.ki.dwFlags = dwFlags;
            input.U.ki.time = 0;
            input.U.ki.dwExtraInfo = IntPtr.Zero;
            return input;
        }
    }

    public class OverlayForm : Form
    {
        private AppSettings workingSettings;
        private Action<AppSettings> onSaveCallback;
        private string currentSelectedButtonId = "XButton1";

        // Tab Buttons
        private Dictionary<string, Button> tabButtons = new Dictionary<string, Button>();

        // Controls for current profile
        private CheckBox chkEnableButton;
        private CheckBox chkAlt;
        private CheckBox chkCtrl;
        private CheckBox chkShift;
        private CheckBox chkWin;
        private ComboBox cmbCustomKey;
        private ComboBox cmbAction;
        private TextBox txtAppPath;
        private Button btnBrowseApp;
        private Panel pnlAppPicker;
        private CheckBox chkSuppress;
        private Label lblPreviewBadge;

        // Global controls
        private CheckBox chkAutostart;
        private CheckBox chkOsd;
        private Label lblOverviewSummary;
        private Button btnSave;
        private System.Windows.Forms.Timer saveFeedbackTimer;
        private TextBox txtLiveLog;

        private bool isUpdatingUi = false;

        // Form dragging support
        public const int WM_NCLBUTTONDOWN = 0xA1;
        public const int HT_CAPTION = 0x2;

        [DllImport("user32.dll")]
        public static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);
        [DllImport("user32.dll")]
        public static extern bool ReleaseCapture();

        public OverlayForm(AppSettings initialSettings, Action<AppSettings> onSave)
        {
            this.workingSettings = initialSettings.Clone();
            this.onSaveCallback = onSave;

            InitializeOverlayUI();
            SelectButtonTab("XButton1");
            UpdateOverviewSummary();

            Logger.OnLogAdded += AppendLogLine;
        }

        private void AppendLogLine(string line)
        {
            if (this.IsDisposed || !this.IsHandleCreated) return;
            this.BeginInvoke(new Action(() =>
            {
                try
                {
                    txtLiveLog.AppendText(line + Environment.NewLine);
                    txtLiveLog.SelectionStart = txtLiveLog.Text.Length;
                    txtLiveLog.ScrollToCaret();
                }
                catch { }
            }));
        }

        private void InitializeOverlayUI()
        {
            // Window Style: Modern Dark Theme
            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Size = new Size(560, 740);
            this.BackColor = Color.FromArgb(24, 24, 37);
            this.ForeColor = Color.FromArgb(220, 220, 240);
            this.Font = new Font("Segoe UI", 9.5F);
            this.ShowInTaskbar = true;
            this.TopMost = true;

            // Custom Title Bar
            Panel pnlTitle = new Panel()
            {
                Dock = DockStyle.Top,
                Height = 44,
                BackColor = Color.FromArgb(30, 30, 46)
            };
            pnlTitle.MouseDown += (s, e) => {
                if (e.Button == MouseButtons.Left)
                {
                    ReleaseCapture();
                    SendMessage(Handle, WM_NCLBUTTONDOWN, HT_CAPTION, 0);
                }
            };

            Label lblTitle = new Label()
            {
                Text = "Hotkey & Mouse Action Manager",
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(147, 197, 253),
                Location = new Point(14, 12),
                AutoSize = true
            };
            lblTitle.MouseDown += (s, e) => {
                if (e.Button == MouseButtons.Left)
                {
                    ReleaseCapture();
                    SendMessage(Handle, WM_NCLBUTTONDOWN, HT_CAPTION, 0);
                }
            };
            pnlTitle.Controls.Add(lblTitle);

            Button btnClose = new Button()
            {
                Text = "✕",
                Size = new Size(34, 30),
                Location = new Point(514, 7),
                FlatStyle = FlatStyle.Flat,
                ForeColor = Color.FromArgb(200, 200, 220),
                BackColor = Color.Transparent,
                Cursor = Cursors.Hand
            };
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.FlatAppearance.MouseOverBackColor = Color.FromArgb(239, 68, 68);
            btnClose.Click += (s, e) => this.Hide();
            pnlTitle.Controls.Add(btnClose);

            this.Controls.Add(pnlTitle);

            int currentY = 50;

            // 1. Mouse Button Selector Tabs Card
            Panel pnlTabs = CreateCardPanel(14, currentY, 532, 66, Color.FromArgb(30, 30, 46));
            Label lblTabsHeader = new Label()
            {
                Text = "WÄHLE DIE ZU BELEGENDE MAUSTASTE AUS:",
                Font = new Font("Segoe UI", 7.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(148, 163, 184),
                Location = new Point(10, 6),
                AutoSize = true
            };
            pnlTabs.Controls.Add(lblTabsHeader);

            string[] btnIds = new string[] { "XButton1", "XButton2", "Middle", "Right", "Left" };
            string[] btnLabels = new string[] { "Maus 4 (Zurück)", "Maus 5 (Vor)", "Mittelklick", "Rechtsklick", "Linksklick" };
            for (int i = 0; i < btnIds.Length; i++)
            {
                string bid = btnIds[i];
                Button btnTab = new Button()
                {
                    Text = btnLabels[i],
                    Location = new Point(8 + i * 104, 24),
                    Size = new Size(100, 34),
                    FlatStyle = FlatStyle.Flat,
                    BackColor = (i == 0) ? Color.FromArgb(59, 130, 246) : Color.FromArgb(40, 40, 58),
                    ForeColor = Color.White,
                    Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                    Cursor = Cursors.Hand
                };
                btnTab.FlatAppearance.BorderSize = 0;
                btnTab.Click += (s, e) => SelectButtonTab(bid);
                tabButtons[bid] = btnTab;
                pnlTabs.Controls.Add(btnTab);
            }
            this.Controls.Add(pnlTabs);

            currentY += 72;

            // 2. Overview of ONLY Active Buttons Card (Directly below Tabs!)
            Panel pnlOverview = CreateCardPanel(14, currentY, 532, 80, Color.FromArgb(28, 28, 42));
            Label lblOvTitle = new Label()
            {
                Text = "📌 AKTIV BELEGTE MAUSTASTEN:",
                Font = new Font("Segoe UI", 7.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(147, 197, 253),
                Location = new Point(10, 6),
                AutoSize = true
            };
            pnlOverview.Controls.Add(lblOvTitle);

            lblOverviewSummary = new Label()
            {
                Location = new Point(10, 24),
                Size = new Size(512, 50),
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(110, 231, 183),
                Text = ""
            };
            pnlOverview.Controls.Add(lblOverviewSummary);
            this.Controls.Add(pnlOverview);

            currentY += 86;

            // 3. Active Profile Settings Card
            Panel pnlProfile = CreateCardPanel(14, currentY, 532, 286, Color.FromArgb(33, 33, 50));

            // Enable Checkbox for selected button
            chkEnableButton = new CheckBox()
            {
                Text = "⚡ Hotkey für diese Maustaste aktivieren",
                Location = new Point(14, 8),
                AutoSize = true,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(96, 165, 250),
                Cursor = Cursors.Hand
            };
            chkEnableButton.CheckedChanged += (s, e) => {
                if (isUpdatingUi) return;
                SaveCurrentUiToWorkingProfile();
                UpdatePreviewBadge();
                UpdateOverviewSummary();
            };
            pnlProfile.Controls.Add(chkEnableButton);

            // Preview Badge
            lblPreviewBadge = new Label()
            {
                Text = "[ Maustaste 4 ]: [ ALT ] + [ Maustaste 4 ] ➔ ⏯ Wiedergabe / Pause",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.FromArgb(147, 197, 253),
                Location = new Point(14, 34),
                AutoSize = true
            };
            pnlProfile.Controls.Add(lblPreviewBadge);

            // Modifiers Label
            Label lblModTitle = new Label()
            {
                Text = "Tastatur-Tasten (gedrückt halten):",
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(200, 200, 230),
                Location = new Point(14, 62),
                AutoSize = true
            };
            pnlProfile.Controls.Add(lblModTitle);

            chkAlt = CreateStyledCheckBox("ALT", 18, 82, true);
            chkCtrl = CreateStyledCheckBox("STRG", 120, 82, false);
            chkShift = CreateStyledCheckBox("SHIFT", 220, 82, false);
            chkWin = CreateStyledCheckBox("WIN", 330, 82, false);

            EventHandler onModifierChanged = (s, e) => {
                if (isUpdatingUi) return;
                SaveCurrentUiToWorkingProfile();
                UpdatePreviewBadge();
                UpdateOverviewSummary();
            };

            chkAlt.CheckedChanged += onModifierChanged;
            chkCtrl.CheckedChanged += onModifierChanged;
            chkShift.CheckedChanged += onModifierChanged;
            chkWin.CheckedChanged += onModifierChanged;

            pnlProfile.Controls.Add(chkAlt);
            pnlProfile.Controls.Add(chkCtrl);
            pnlProfile.Controls.Add(chkShift);
            pnlProfile.Controls.Add(chkWin);

            // Custom Key Selector
            Label lblCustomKey = new Label()
            {
                Text = "⌨️ + Beliebige Taste vom gesamten Keyboard:",
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(200, 200, 230),
                Location = new Point(14, 110),
                AutoSize = true
            };
            pnlProfile.Controls.Add(lblCustomKey);

            cmbCustomKey = new ComboBox()
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Location = new Point(16, 130),
                Width = 500,
                BackColor = Color.FromArgb(45, 45, 65),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9F),
                DropDownHeight = 350
            };
            PopulateKeyboardKeys(cmbCustomKey);
            cmbCustomKey.SelectedIndexChanged += (s, e) => {
                if (isUpdatingUi) return;
                SaveCurrentUiToWorkingProfile();
                UpdatePreviewBadge();
                UpdateOverviewSummary();
            };
            pnlProfile.Controls.Add(cmbCustomKey);

            // Action Selector
            Label lblActTitle = new Label()
            {
                Text = "Auszuführende Aktion:",
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(200, 200, 230),
                Location = new Point(14, 162),
                AutoSize = true
            };
            pnlProfile.Controls.Add(lblActTitle);

            cmbAction = new ComboBox()
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Location = new Point(16, 182),
                Width = 500,
                BackColor = Color.FromArgb(45, 45, 65),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9F),
                DropDownHeight = 350
            };
            PopulateActions(cmbAction);
            cmbAction.SelectedIndexChanged += (s, e) => {
                if (isUpdatingUi) return;
                SaveCurrentUiToWorkingProfile();
                UpdatePreviewBadge();
                UpdateAppPickerVisibility();
                UpdateOverviewSummary();
            };
            pnlProfile.Controls.Add(cmbAction);

            // App Picker Sub-Panel
            pnlAppPicker = new Panel()
            {
                Location = new Point(14, 212),
                Size = new Size(504, 38),
                BackColor = Color.Transparent,
                Visible = false
            };

            txtAppPath = new TextBox()
            {
                Location = new Point(2, 6),
                Width = 380,
                BackColor = Color.FromArgb(45, 45, 65),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 8.5F)
            };
            txtAppPath.TextChanged += (s, e) => {
                if (isUpdatingUi) return;
                SaveCurrentUiToWorkingProfile();
            };
            pnlAppPicker.Controls.Add(txtAppPath);

            btnBrowseApp = new Button()
            {
                Text = "📁 Durchsuchen",
                Location = new Point(390, 4),
                Size = new Size(110, 26),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(59, 130, 246),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnBrowseApp.FlatAppearance.BorderSize = 0;
            btnBrowseApp.Click += OnBrowseAppClick;
            pnlAppPicker.Controls.Add(btnBrowseApp);
            pnlProfile.Controls.Add(pnlAppPicker);

            // Suppress Click Checkbox
            chkSuppress = CreateStyledCheckBox("Original-Mausklick vollständig unterdrücken (Blockiert Standard-Vor/Zurück/Klick)", 16, 256, true);
            chkSuppress.CheckedChanged += (s, e) => {
                if (isUpdatingUi) return;
                SaveCurrentUiToWorkingProfile();
            };
            pnlProfile.Controls.Add(chkSuppress);

            this.Controls.Add(pnlProfile);

            currentY += 292;

            // 4. Global Options Card
            Panel pnlGlobal = CreateCardPanel(14, currentY, 532, 54, Color.FromArgb(33, 33, 50));
            chkAutostart = CreateStyledCheckBox("Mit Windows starten (Autostart)", 16, 6, workingSettings.Autostart);
            chkOsd = CreateStyledCheckBox("Visuelles OSD-Overlay (Toast) beim Auslösen einblenden", 16, 28, workingSettings.ShowOsd);
            chkAutostart.CheckedChanged += (s, e) => workingSettings.Autostart = chkAutostart.Checked;
            chkOsd.CheckedChanged += (s, e) => workingSettings.ShowOsd = chkOsd.Checked;

            pnlGlobal.Controls.Add(chkAutostart);
            pnlGlobal.Controls.Add(chkOsd);
            this.Controls.Add(pnlGlobal);

            currentY += 60;

            // 5. Live Log Card
            Panel pnlLog = CreateCardPanel(14, currentY, 532, 106, Color.FromArgb(20, 20, 30));
            Label lblLogTitle = new Label()
            {
                Text = "📋 Live-Diagnose (Erkannte Tasten & Aktionen in Echtzeit):",
                Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                ForeColor = Color.FromArgb(147, 197, 253),
                Location = new Point(8, 4),
                AutoSize = true
            };
            pnlLog.Controls.Add(lblLogTitle);

            Button btnClearLog = new Button()
            {
                Text = "Log leeren",
                Location = new Point(440, 2),
                Size = new Size(80, 20),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(35, 35, 50),
                ForeColor = Color.FromArgb(180, 180, 200),
                Font = new Font("Segoe UI", 7.5F),
                Cursor = Cursors.Hand
            };
            btnClearLog.FlatAppearance.BorderSize = 0;
            btnClearLog.Click += (s, e) => txtLiveLog.Clear();
            pnlLog.Controls.Add(btnClearLog);

            txtLiveLog = new TextBox()
            {
                Location = new Point(6, 24),
                Size = new Size(518, 76),
                Multiline = true,
                ReadOnly = true,
                ScrollBars = ScrollBars.Vertical,
                BackColor = Color.FromArgb(15, 15, 23),
                ForeColor = Color.FromArgb(110, 231, 183),
                Font = new Font("Consolas", 8F),
                BorderStyle = BorderStyle.None
            };
            pnlLog.Controls.Add(txtLiveLog);
            this.Controls.Add(pnlLog);

            currentY += 112;

            // 6. Bottom Buttons
            btnSave = new Button()
            {
                Text = "💾 Alle Hotkeys speichern & anwenden",
                Location = new Point(14, currentY),
                Size = new Size(400, 42),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(59, 130, 246),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Click += OnSaveClick;
            this.Controls.Add(btnSave);

            Button btnCloseBottom = new Button()
            {
                Text = "Schließen",
                Location = new Point(424, currentY),
                Size = new Size(122, 42),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(38, 38, 55),
                ForeColor = Color.FromArgb(180, 180, 200),
                Font = new Font("Segoe UI", 9.5F),
                Cursor = Cursors.Hand
            };
            btnCloseBottom.FlatAppearance.BorderSize = 0;
            btnCloseBottom.Click += (s, e) => this.Hide();
            this.Controls.Add(btnCloseBottom);

            saveFeedbackTimer = new System.Windows.Forms.Timer();
            saveFeedbackTimer.Interval = 2000;
            saveFeedbackTimer.Tick += (s, e) => {
                saveFeedbackTimer.Stop();
                btnSave.Text = "💾 Alle Hotkeys speichern & anwenden";
                btnSave.BackColor = Color.FromArgb(59, 130, 246);
            };
        }

        private void SelectButtonTab(string buttonId)
        {
            currentSelectedButtonId = buttonId;

            // Update Tab button colors
            foreach (var kvp in tabButtons)
            {
                if (kvp.Key == buttonId)
                {
                    kvp.Value.BackColor = Color.FromArgb(59, 130, 246);
                    kvp.Value.ForeColor = Color.White;
                }
                else
                {
                    kvp.Value.BackColor = Color.FromArgb(40, 40, 58);
                    kvp.Value.ForeColor = Color.FromArgb(180, 180, 200);
                }
            }

            // Load profile into UI
            if (workingSettings.Profiles.ContainsKey(buttonId))
            {
                ButtonProfile p = workingSettings.Profiles[buttonId];
                isUpdatingUi = true;

                chkEnableButton.Checked = p.Enabled;
                chkAlt.Checked = p.RequireAlt;
                chkCtrl.Checked = p.RequireCtrl;
                chkShift.Checked = p.RequireShift;
                chkWin.Checked = p.RequireWin;

                // Custom Key
                int selectedKeyIdx = 0;
                for (int i = 0; i < cmbCustomKey.Items.Count; i++)
                {
                    KeyItem ki = cmbCustomKey.Items[i] as KeyItem;
                    if (ki != null && ki.VkCode == p.CustomKeyVk)
                    {
                        selectedKeyIdx = i;
                        break;
                    }
                }
                cmbCustomKey.SelectedIndex = selectedKeyIdx;

                // Action
                int selectedActionIdx = 0;
                for (int i = 0; i < cmbAction.Items.Count; i++)
                {
                    ActionItem ai = cmbAction.Items[i] as ActionItem;
                    if (ai != null && ai.Key == p.Action)
                    {
                        selectedActionIdx = i;
                        break;
                    }
                }
                cmbAction.SelectedIndex = selectedActionIdx;

                txtAppPath.Text = p.CustomAppPath;
                chkSuppress.Checked = p.SuppressClick;

                isUpdatingUi = false;

                UpdateAppPickerVisibility();
                UpdatePreviewBadge();
            }
        }

        private void SaveCurrentUiToWorkingProfile()
        {
            if (workingSettings.Profiles.ContainsKey(currentSelectedButtonId))
            {
                ButtonProfile p = workingSettings.Profiles[currentSelectedButtonId];
                p.Enabled = chkEnableButton.Checked;
                p.RequireAlt = chkAlt.Checked;
                p.RequireCtrl = chkCtrl.Checked;
                p.RequireShift = chkShift.Checked;
                p.RequireWin = chkWin.Checked;

                KeyItem ki = cmbCustomKey.SelectedItem as KeyItem;
                if (ki != null)
                {
                    p.CustomKeyVk = ki.VkCode;
                    p.CustomKeyName = (ki.VkCode > 0) ? ki.Name.Replace("Taste ", "").Replace("'", "") : "Keine";
                }

                ActionItem ai = cmbAction.SelectedItem as ActionItem;
                if (ai != null)
                {
                    p.Action = ai.Key;
                }

                p.CustomAppPath = txtAppPath.Text.Trim();
                p.SuppressClick = chkSuppress.Checked;
            }
        }

        private void UpdatePreviewBadge()
        {
            if (workingSettings.Profiles.ContainsKey(currentSelectedButtonId))
            {
                ButtonProfile p = workingSettings.Profiles[currentSelectedButtonId];
                if (!p.Enabled)
                {
                    lblPreviewBadge.Text = "[" + p.GetButtonDisplayName() + "]: ❌ Deaktiviert (Führt normalen Mausklick aus)";
                    lblPreviewBadge.ForeColor = Color.FromArgb(156, 163, 175);
                }
                else
                {
                    lblPreviewBadge.Text = "[" + p.GetButtonDisplayName() + "]: " + p.GetComboText() + " ➔ " + p.GetActionText();
                    lblPreviewBadge.ForeColor = Color.FromArgb(96, 165, 250);
                }
            }
        }

        private void UpdateOverviewSummary()
        {
            string[] buttonKeys = new string[] { "XButton1", "XButton2", "Middle", "Right", "Left" };
            List<string> activeLines = new List<string>();
            foreach (string k in buttonKeys)
            {
                if (workingSettings.Profiles.ContainsKey(k))
                {
                    ButtonProfile p = workingSettings.Profiles[k];
                    if (p.Enabled)
                    {
                        activeLines.Add(string.Format("• {0}:  {1}  ➔  {2}", p.GetButtonDisplayName(), p.GetComboText(), p.GetActionText()));
                    }
                }
            }

            if (activeLines.Count == 0)
            {
                lblOverviewSummary.Text = "ℹ️ Noch keine Maustasten belegt. Wähle oben eine Maustaste aus und aktiviere sie.";
                lblOverviewSummary.ForeColor = Color.FromArgb(156, 163, 175);
            }
            else
            {
                lblOverviewSummary.Text = string.Join("\n", activeLines.ToArray());
                lblOverviewSummary.ForeColor = Color.FromArgb(110, 231, 183);
            }
        }

        private void UpdateAppPickerVisibility()
        {
            ActionItem ai = cmbAction.SelectedItem as ActionItem;
            bool isStartApp = (ai != null && ai.Key == "StartApp");
            pnlAppPicker.Visible = isStartApp;
        }

        private void OnBrowseAppClick(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Ausführbare Dateien (*.exe;*.bat;*.cmd;*.lnk)|*.exe;*.bat;*.cmd;*.lnk|Alle Dateien (*.*)|*.*";
                ofd.Title = "Anwendung auswählen";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    txtAppPath.Text = ofd.FileName;
                    SaveCurrentUiToWorkingProfile();
                }
            }
        }

        private void PopulateKeyboardKeys(ComboBox cmb)
        {
            cmb.Items.Add(new KeyItem(0, "-- Keine (Nur Standard-Modifikatoren) --"));

            // Letters A-Z
            for (char c = 'A'; c <= 'Z'; c++)
            {
                cmb.Items.Add(new KeyItem((int)c, "Taste '" + c + "'"));
            }

            // Numbers 0-9
            for (char c = '0'; c <= '9'; c++)
            {
                cmb.Items.Add(new KeyItem((int)c, "Taste '" + c + "' (Ziffernreihe)"));
            }

            // Function Keys F1-F12
            for (int i = 1; i <= 12; i++)
            {
                cmb.Items.Add(new KeyItem(0x70 + (i - 1), "F" + i));
            }

            // Special & Navigation Keys
            cmb.Items.Add(new KeyItem(0x20, "Leertaste (Space)"));
            cmb.Items.Add(new KeyItem(0x0D, "Eingabetaste (Enter)"));
            cmb.Items.Add(new KeyItem(0x09, "Tabulator (Tab)"));
            cmb.Items.Add(new KeyItem(0x1B, "Escape (Esc)"));
            cmb.Items.Add(new KeyItem(0x08, "Rücktaste (Backspace)"));
            cmb.Items.Add(new KeyItem(0x2E, "Entfernen (Entf / Delete)"));
            cmb.Items.Add(new KeyItem(0x2D, "Einfügen (Einfg / Insert)"));
            cmb.Items.Add(new KeyItem(0x24, "Pos 1 (Home)"));
            cmb.Items.Add(new KeyItem(0x23, "Ende (End)"));
            cmb.Items.Add(new KeyItem(0x21, "Bild Auf (Page Up)"));
            cmb.Items.Add(new KeyItem(0x22, "Bild Ab (Page Down)"));
            cmb.Items.Add(new KeyItem(0x26, "Pfeiltaste Oben (Up)"));
            cmb.Items.Add(new KeyItem(0x28, "Pfeiltaste Unten (Down)"));
            cmb.Items.Add(new KeyItem(0x25, "Pfeiltaste Links (Left)"));
            cmb.Items.Add(new KeyItem(0x27, "Pfeiltaste Rechts (Right)"));
            cmb.Items.Add(new KeyItem(0x2C, "Drucken (PrintScreen)"));
            cmb.Items.Add(new KeyItem(0x14, "Feststelltaste (Caps Lock)"));
            cmb.Items.Add(new KeyItem(0x90, "Nummern-Taste (NumLock)"));
            cmb.Items.Add(new KeyItem(0x91, "Rollen (Scroll Lock)"));
            cmb.Items.Add(new KeyItem(0x13, "Pause"));

            // Numpad
            for (int i = 0; i <= 9; i++)
            {
                cmb.Items.Add(new KeyItem(0x60 + i, "Nummernblock " + i));
            }
            cmb.Items.Add(new KeyItem(0x6A, "Nummernblock *"));
            cmb.Items.Add(new KeyItem(0x6B, "Nummernblock +"));
            cmb.Items.Add(new KeyItem(0x6D, "Nummernblock -"));
            cmb.Items.Add(new KeyItem(0x6E, "Nummernblock ,"));
            cmb.Items.Add(new KeyItem(0x6F, "Nummernblock /"));

            // German OEM keys
            cmb.Items.Add(new KeyItem(0xDE, "Ä"));
            cmb.Items.Add(new KeyItem(0xC0, "Ö"));
            cmb.Items.Add(new KeyItem(0xBA, "Ü"));
            cmb.Items.Add(new KeyItem(0xDB, "ß / ?"));
            cmb.Items.Add(new KeyItem(0xBB, "+ / *"));
            cmb.Items.Add(new KeyItem(0xBD, "- / _"));
            cmb.Items.Add(new KeyItem(0xBC, ", / ;"));
            cmb.Items.Add(new KeyItem(0xBE, ". / :"));
            cmb.Items.Add(new KeyItem(0xBF, "# / '"));
            cmb.Items.Add(new KeyItem(0xDC, "^ / °"));
            cmb.Items.Add(new KeyItem(0xE2, "< / > / |"));
        }

        private void PopulateActions(ComboBox cmb)
        {
            // Medien (aus Screenshot 2)
            cmb.Items.Add(new ActionItem("PlayPause", "🎵 Wiedergabe / Pause"));
            cmb.Items.Add(new ActionItem("Stop", "⏹ Stopp"));
            cmb.Items.Add(new ActionItem("NextTrack", "⏭ Nächster Titel"));
            cmb.Items.Add(new ActionItem("PrevTrack", "⏮ Vorheriger Titel"));
            cmb.Items.Add(new ActionItem("VolUp", "🔊 Lautstärke höher"));
            cmb.Items.Add(new ActionItem("VolDown", "🔉 Lautstärke niedriger"));
            cmb.Items.Add(new ActionItem("Mute", "🔇 Lautstärke stumm schalten"));

            // Maus-Aktionen (aus Screenshot 1)
            cmb.Items.Add(new ActionItem("DoubleClick", "🖱️ Doppelklick"));
            cmb.Items.Add(new ActionItem("MiddleClick", "🖱️ Mittelklick"));
            cmb.Items.Add(new ActionItem("RightClick", "🖱️ Sekundäre Klickfunktion (Rechtsklick)"));
            cmb.Items.Add(new ActionItem("ScrollUp", "🔼 Nach oben scrollen"));
            cmb.Items.Add(new ActionItem("ScrollDown", "🔽 Nach unten scrollen"));
            cmb.Items.Add(new ActionItem("ScrollLeft", "◀️ Nach links scrollen"));
            cmb.Items.Add(new ActionItem("ScrollRight", "▶️ Nach rechts scrollen"));
            cmb.Items.Add(new ActionItem("BrowserBack", "🔙 Hinten / Zurück (Browser)"));
            cmb.Items.Add(new ActionItem("BrowserForward", "🔜 Vor / Vorwärts (Browser)"));

            // Bearbeitung (aus Screenshot 3)
            cmb.Items.Add(new ActionItem("Copy", "📋 Kopieren (Strg + C)"));
            cmb.Items.Add(new ActionItem("Cut", "✂️ Ausschneiden (Strg + X)"));
            cmb.Items.Add(new ActionItem("Paste", "📥 Einfügen (Strg + V)"));
            cmb.Items.Add(new ActionItem("Undo", "↩️ Rückgängig (Strg + Z)"));
            cmb.Items.Add(new ActionItem("Redo", "↪️ Wiederholen (Strg + Y)"));
            cmb.Items.Add(new ActionItem("SelectAll", "🔤 Alles auswählen (Strg + A)"));
            cmb.Items.Add(new ActionItem("Find", "🔍 Suchen (Strg + F)"));
            cmb.Items.Add(new ActionItem("Save", "💾 Speichern (Strg + S)"));

            // Windows & Navigation
            cmb.Items.Add(new ActionItem("Screenshot", "📸 Screenshot (Snipping Tool)"));
            cmb.Items.Add(new ActionItem("Desktop", "🪟 Desktop anzeigen (Win + D)"));
            cmb.Items.Add(new ActionItem("TaskView", "📑 Task-Ansicht (Win + Tab)"));
            cmb.Items.Add(new ActionItem("AltTab", "🔄 Fenster wechseln (Alt + Tab)"));
            cmb.Items.Add(new ActionItem("CloseTab", "❌ Tab schließen (Strg + W)"));
            cmb.Items.Add(new ActionItem("CloseWindow", "🛑 Fenster schließen (Alt + F4)"));
            cmb.Items.Add(new ActionItem("NewTab", "➕ Neuer Tab (Strg + T)"));
            cmb.Items.Add(new ActionItem("Refresh", "🔄 Seite neu laden (F5)"));
            cmb.Items.Add(new ActionItem("LockPC", "🔒 PC sperren (Win + L)"));
            cmb.Items.Add(new ActionItem("Explorer", "📁 Windows Explorer öffnen"));
            cmb.Items.Add(new ActionItem("Settings", "⚙️ Windows Einstellungen"));

            // Start-App (aus Screenshot 1)
            cmb.Items.Add(new ActionItem("StartApp", "🚀 Start-App (Eigene Anwendung starten)"));
        }

        private Panel CreateCardPanel(int x, int y, int width, int height, Color bg)
        {
            Panel p = new Panel()
            {
                Location = new Point(x, y),
                Size = new Size(width, height),
                BackColor = bg
            };
            p.Paint += (s, e) => {
                using (Pen pen = new Pen(Color.FromArgb(48, 48, 70), 1))
                {
                    e.Graphics.DrawRectangle(pen, 0, 0, width - 1, height - 1);
                }
            };
            return p;
        }

        private CheckBox CreateStyledCheckBox(string text, int x, int y, bool isChecked)
        {
            return new CheckBox()
            {
                Text = text,
                Location = new Point(x, y),
                AutoSize = true,
                Checked = isChecked,
                ForeColor = Color.FromArgb(220, 220, 240),
                Cursor = Cursors.Hand
            };
        }

        private void OnSaveClick(object sender, EventArgs e)
        {
            SaveCurrentUiToWorkingProfile();

            workingSettings.Autostart = chkAutostart.Checked;
            workingSettings.ShowOsd = chkOsd.Checked;

            onSaveCallback(workingSettings.Clone());

            // Visual feedback on save button
            btnSave.Text = "✅ Alle Hotkeys erfolgreich gespeichert!";
            btnSave.BackColor = Color.FromArgb(16, 185, 129);
            saveFeedbackTimer.Stop();
            saveFeedbackTimer.Start();

            UpdateOverviewSummary();
            OsdManager.ShowOsd("✅ " + workingSettings.GetActiveProfilesCount() + " Hotkeys aktiv");
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing)
            {
                e.Cancel = true;
                this.Hide();
            }
            base.OnFormClosing(e);
        }
    }

    public static class OsdManager
    {
        private static OsdForm activeOsd = null;

        public static void ShowOsd(string text)
        {
            try
            {
                if (activeOsd == null || activeOsd.IsDisposed)
                {
                    activeOsd = new OsdForm();
                }
                activeOsd.Display(text);
            }
            catch { }
        }
    }

    public class OsdForm : Form
    {
        private System.Windows.Forms.Timer fadeTimer;
        private int lifeTicks = 0;
        private Label lblOsd;

        public OsdForm()
        {
            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.Manual;
            this.ShowInTaskbar = false;
            this.TopMost = true;
            this.BackColor = Color.FromArgb(20, 20, 30);
            this.Size = new Size(340, 60);
            this.Opacity = 0;

            // Position bottom center above taskbar
            Rectangle screen = Screen.PrimaryScreen.WorkingArea;
            this.Location = new Point(screen.Left + (screen.Width - this.Width) / 2, screen.Bottom - 100);

            lblOsd = new Label()
            {
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = Color.FromArgb(147, 197, 253),
                BackColor = Color.Transparent
            };
            this.Controls.Add(lblOsd);

            this.Paint += (s, e) => {
                using (Pen borderPen = new Pen(Color.FromArgb(59, 130, 246), 2))
                {
                    e.Graphics.DrawRectangle(borderPen, 1, 1, this.Width - 2, this.Height - 2);
                }
            };

            fadeTimer = new System.Windows.Forms.Timer();
            fadeTimer.Interval = 30;
            fadeTimer.Tick += OnFadeTick;
        }

        protected override bool ShowWithoutActivation
        {
            get { return true; }
        }

        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ExStyle |= 0x00000080; // WS_EX_TOOLWINDOW
                cp.ExStyle |= 0x08000000; // WS_EX_NOACTIVATE
                return cp;
            }
        }

        public void Display(string text)
        {
            lblOsd.Text = text;
            lifeTicks = 0;
            this.Opacity = 0.95;
            this.Show();
            fadeTimer.Stop();
            fadeTimer.Start();
        }

        private void OnFadeTick(object sender, EventArgs e)
        {
            lifeTicks++;
            if (lifeTicks > 30) // ~900ms visible
            {
                this.Opacity -= 0.08;
                if (this.Opacity <= 0)
                {
                    fadeTimer.Stop();
                    this.Hide();
                }
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && fadeTimer != null)
            {
                fadeTimer.Dispose();
            }
            base.Dispose(disposing);
        }
    }

    internal static class WinApi
    {
        public const int WH_MOUSE_LL = 14;
        public const int WM_LBUTTONDOWN = 0x0201;
        public const int WM_LBUTTONUP = 0x0202;
        public const int WM_RBUTTONDOWN = 0x0204;
        public const int WM_RBUTTONUP = 0x0205;
        public const int WM_MBUTTONDOWN = 0x0207;
        public const int WM_MBUTTONUP = 0x0208;
        public const int WM_XBUTTONDOWN = 0x020B;
        public const int WM_XBUTTONUP = 0x020C;

        public const ushort VK_SHIFT = 0x10;
        public const ushort VK_LSHIFT = 0xA0;
        public const ushort VK_RSHIFT = 0xA1;

        public const ushort VK_CONTROL = 0x11;
        public const ushort VK_LCONTROL = 0xA2;
        public const ushort VK_RCONTROL = 0xA3;

        public const ushort VK_MENU = 0x12; // Alt
        public const ushort VK_LMENU = 0xA4;
        public const ushort VK_RMENU = 0xA5;

        public const ushort VK_LWIN = 0x5B;
        public const ushort VK_RWIN = 0x5C;
        public const ushort VK_TAB = 0x09;
        public const ushort VK_F4 = 0x73;
        public const ushort VK_F5 = 0x74;

        public const ushort VK_VOLUME_MUTE = 0xAD;
        public const ushort VK_VOLUME_DOWN = 0xAE;
        public const ushort VK_VOLUME_UP = 0xAF;
        public const ushort VK_MEDIA_NEXT_TRACK = 0xB0;
        public const ushort VK_MEDIA_PREV_TRACK = 0xB1;
        public const ushort VK_MEDIA_STOP = 0xB2;
        public const ushort VK_MEDIA_PLAY_PAUSE = 0xB3;
        public const ushort VK_BROWSER_BACK = 0xA6;
        public const ushort VK_BROWSER_FORWARD = 0xA7;

        public const uint INPUT_MOUSE = 0;
        public const uint INPUT_KEYBOARD = 1;

        public const uint KEYEVENTF_EXTENDEDKEY = 0x0001;
        public const uint KEYEVENTF_KEYUP = 0x0002;
        public const uint KEYEVENTF_SCANCODE = 0x0008;

        public const uint MOUSEEVENTF_LEFTDOWN = 0x0002;
        public const uint MOUSEEVENTF_LEFTUP = 0x0004;
        public const uint MOUSEEVENTF_RIGHTDOWN = 0x0008;
        public const uint MOUSEEVENTF_RIGHTUP = 0x0010;
        public const uint MOUSEEVENTF_MIDDLEDOWN = 0x0020;
        public const uint MOUSEEVENTF_MIDDLEUP = 0x0040;
        public const uint MOUSEEVENTF_WHEEL = 0x0800;
        public const uint MOUSEEVENTF_HWHEEL = 0x1000;

        [StructLayout(LayoutKind.Sequential)]
        public struct POINT
        {
            public int x;
            public int y;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct MSLLHOOKSTRUCT
        {
            public POINT pt;
            public uint mouseData;
            public uint flags;
            public uint time;
            public IntPtr dwExtraInfo;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct INPUT
        {
            public uint type;
            public InputUnion U;
        }

        [StructLayout(LayoutKind.Explicit)]
        public struct InputUnion
        {
            [FieldOffset(0)]
            public MOUSEINPUT mi;
            [FieldOffset(0)]
            public KEYBDINPUT ki;
            [FieldOffset(0)]
            public HARDWAREINPUT hi;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct MOUSEINPUT
        {
            public int dx;
            public int dy;
            public int mouseData;
            public uint dwFlags;
            public uint time;
            public IntPtr dwExtraInfo;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct KEYBDINPUT
        {
            public ushort wVk;
            public ushort wScan;
            public uint dwFlags;
            public uint time;
            public IntPtr dwExtraInfo;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct HARDWAREINPUT
        {
            public uint uMsg;
            public ushort wParamL;
            public ushort wParamH;
        }

        public delegate IntPtr LowLevelMouseProc(int nCode, IntPtr wParam, IntPtr lParam);

        [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        public static extern IntPtr SetWindowsHookEx(int idHook, LowLevelMouseProc lpfn, IntPtr hMod, uint dwThreadId);

        [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool UnhookWindowsHookEx(IntPtr hhk);

        [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        public static extern IntPtr CallNextHookEx(IntPtr hhk, int nCode, IntPtr wParam, IntPtr lParam);

        [DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        public static extern IntPtr GetModuleHandle(string lpModuleName);

        [DllImport("user32.dll")]
        public static extern short GetAsyncKeyState(int vKey);

        [DllImport("user32.dll")]
        public static extern void keybd_event(byte bVk, byte bScan, uint dwFlags, UIntPtr dwExtraInfo);

        [DllImport("user32.dll")]
        public static extern uint MapVirtualKey(uint uCode, uint uMapType);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern uint SendInput(uint nInputs, [In] INPUT[] pInputs, int cbSize);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern bool LockWorkStation();
    }
}
