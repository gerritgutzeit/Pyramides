using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Windows.Forms;

struct Reading
{
    public int Needle, Center, Width, EdgeRed;
}

// Coordinates in the capture are relative to the game's client area.
static class Workout
{
    public static Rectangle Region(int w, int h)
    {
        return Rectangle.FromLTRB(w / 5, h * 72 / 100, w * 4 / 5, h * 96 / 100);
    }

    static unsafe bool Bright(byte* p)
    {
        return p[2] >= 110 && p[1] >= 72 && p[2] - p[0] >= 25;
    }

    static unsafe bool White(byte* p)
    {
        return p[2] >= 228 && p[1] >= 217 && p[0] >= 185 && p[2] - p[1] < 30;
    }

    static unsafe bool Band(byte* p, int kind)
    {
        int r = p[2], g = p[1], b = p[0];
        if (kind == 0) return r - g > 28 && g - b > 24 && g < 170;
        if (kind == 1) return r - g >= 12 && r - g < 65 && g - b > 47;
        return r >= 155 && r - g < 26 && g - b >= 20;
    }

    static unsafe bool Match(byte* data, int stride, int w, int h, int y,
                             int start, int end, double scale, out Reading result)
    {
        result = new Reading();
        int width = end - start;
        byte* row = data + y * stride;
        int[] positions = { 9, 26, 50, 74, 91 };
        int[] kinds = { 0, 1, 2, 1, 0 };
        int matches = 0;
        for (int i = 0; i < positions.Length; i++)
        {
            byte* color = row + 4 * (start + width * positions[i] / 100);
            if (Band(color, kinds[i])) matches++;
            else if (!White(color)) return false;
        }
        if (matches < 4) return false;

        int sample = start + width / 4;
        if (White(row + sample * 4)) sample = end - width / 4;
        int top = y, bottom = y;
        int maxHeight = Math.Max(10, (int)(72 * scale));
        while (top > 0 && y - top <= maxHeight && Bright(data + (top - 1) * stride + sample * 4)) top--;
        while (bottom + 1 < h && bottom - y <= maxHeight && Bright(data + (bottom + 1) * stride + sample * 4)) bottom++;
        if (bottom - top < Math.Max(3, 10 * scale) || bottom - top > maxHeight) return false;
        int gap = Math.Max(1, (int)Math.Round((bottom - top + 1) * 0.11));
        if (top < gap || bottom + gap >= h) return false;
        byte* above = data + (top - gap) * stride;
        byte* below = data + (bottom + gap) * stride;
        int needle = -1;
        int minWidth = Math.Max(1, (int)(1.5 * scale));
        for (int x = 1; x < w - 1; x++)
        {
            if (!White(above + x * 4) || !White(below + x * 4)) continue;
            int left = x;
            while (x < w && White(above + x * 4) && White(below + x * 4)) x++;
            if (x - left < minWidth || x - left > Math.Max(4, 14 * scale)) continue;
            int margin = Math.Max(2, (int)(4 * scale));
            int a = Math.Max(0, left - margin), b = Math.Min(w - 1, x + margin);
            if (above[a * 4 + 1] > 94 || above[b * 4 + 1] > 94 ||
                below[a * 4 + 1] > 94 || below[b * 4 + 1] > 94) continue;
            if (needle >= 0) return false;
            needle = (left + x - 1) / 2;
        }
        if (needle < 0) return false;
        // The needle can cover one edge of a narrow zone. Sample the other edge.
        int edge = needle < start + width / 2 ? end - 1 - width / 12 : start + width / 12;
        result = new Reading { Needle = needle, Center = start + width / 2, Width = width,
                               EdgeRed = row[edge * 4 + 2] };
        return true;
    }

    public static unsafe bool Read(Bitmap image, int clientHeight, ref int hint, out Reading result)
    {
        result = new Reading();
        var rect = new Rectangle(Point.Empty, image.Size);
        BitmapData bits = image.LockBits(rect, ImageLockMode.ReadOnly, PixelFormat.Format32bppRgb);
        try
        {
            byte* data = (byte*)bits.Scan0;
            double scale = clientHeight / 1440.0;
            int step = Math.Max(2, (int)(8 * scale));
            for (int probe = -1; probe * step < image.Height; probe++)
            {
                int y = probe < 0 ? hint : probe * step;
                if (y < 0 || y >= image.Height) continue;
                byte* row = data + y * bits.Stride;
                for (int x = 0; x < image.Width; x++)
                {
                    if (!Bright(row + x * 4)) continue;
                    int start = x;
                    while (x < image.Width && Bright(row + x * 4)) x++;
                    if (x - start < Math.Max(12, 19 * scale) || x - start > 440 * scale) continue;
                    if (Match(data, bits.Stride, image.Width, image.Height, y, start, x, scale, out result))
                    {
                        hint = y;
                        return true;
                    }
                }
            }
            return false;
        }
        finally { image.UnlockBits(bits); }
    }
}

sealed class Timing
{
    readonly double[] times = new double[8];
    readonly int[] positions = new int[8];
    int samples, direction, lastCenter, lastWidth, clickCenter, clickRed;
    double lastPush = -1000, lead = 18, frameTime = 10;
    bool fired, pendingFeedback;

    public void Sent(Reading r, double now)
    {
        lastPush = now;
        clickCenter = r.Center;
        clickRed = r.EdgeRed;
        fired = pendingFeedback = true;
    }

    // Return a deadline on the same monotonic clock as the captured frame.
    // Duplicate screen reads carry no new velocity information.
    public double Deadline(Reading r, double seen, double now)
    {
        bool newZone = Math.Abs(lastCenter - r.Center) > Math.Max(4, r.Width / 8) ||
                       Math.Abs(lastWidth - r.Width) > Math.Max(4, r.Width / 8);
        lastCenter = r.Center;
        lastWidth = r.Width;
        if (pendingFeedback)
        {
            double elapsed = seen - lastPush;
            if (r.EdgeRed < clickRed - 18 || Math.Abs(r.Center - clickCenter) > r.Width / 5)
            {
                if (elapsed >= 4 && elapsed <= 52)
                    lead = 0.75 * lead + 0.25 * Math.Max(5, Math.Min(42, elapsed - frameTime / 2));
                pendingFeedback = false;
            }
            if (elapsed > 65) pendingFeedback = false;
        }
        if (newZone || (samples > 0 && seen - times[samples - 1] > 65))
        {
            fired = false;
            samples = direction = 0;
        }
        if (samples > 0)
        {
            int delta = r.Needle - positions[samples - 1];
            if (delta == 0) return double.PositiveInfinity;
            int sign = Math.Sign(delta);
            if (sign != direction && direction != 0)
            {
                times[0] = times[samples - 1];
                positions[0] = positions[samples - 1];
                samples = 1;
                fired = false;
            }
            direction = sign;
            double interval = seen - times[samples - 1];
            if (interval > 2 && interval < 42) frameTime = 0.8 * frameTime + 0.2 * interval;
        }
        while (samples > 2 && (samples == times.Length || seen - times[0] > 48))
        {
            Array.Copy(times, 1, times, 0, --samples);
            Array.Copy(positions, 1, positions, 0, samples);
        }
        times[samples] = seen;
        positions[samples++] = r.Needle;
        // The game darkens the zone during the recovery animation after a rep.
        if (samples < 3 || fired || r.EdgeRed < 165 || now - lastPush < 85)
            return double.PositiveInfinity;
        double span = seen - times[0];
        if (span < 3) return double.PositiveInfinity;
        double speed = (r.Needle - positions[0]) / span;
        if (Math.Abs(speed) < 0.02) return double.PositiveInfinity;
        double deadline = seen + (r.Center - r.Needle) / speed - lead;
        // Schedule between screen refreshes. Discard a pass if it is already too late.
        double lateTolerance = 0.32 * r.Width / Math.Abs(speed);
        if (deadline < now - lateTolerance || deadline > now + Math.Min(26, frameTime * 1.5 + 6))
            return double.PositiveInfinity;
        return Math.Max(now, deadline);
    }
}

static class Treadmill
{
    public static Rectangle Region(int w, int h)
    {
        return Rectangle.FromLTRB(Math.Max(0, w / 2 - h / 4), h * 73 / 100,
                                  Math.Min(w, w / 2 + h * 2 / 5), h * 94 / 100);
    }

    static unsafe bool Red(byte* p)
    {
        return p[2] > 115 && p[2] - p[1] > 77 && p[1] < 105 && p[0] < 95;
    }
    static unsafe bool Dark(byte* p)
    {
        return p[2] < 102 && p[1] < 84 && p[0] < 78 && p[2] + 8 >= p[0];
    }
    static unsafe bool Panel(byte* p)
    {
        return p[2] > 150 && p[1] > 123 && p[2] - p[0] > 32 && p[1] - p[0] > 12;
    }

    // Both edges of the belt track are dark and crossed by the thin red speed
    // marker. The centre of the track changes as the player taps W.
    public static unsafe bool Visible(Bitmap image, int clientHeight)
    {
        var rect = new Rectangle(Point.Empty, image.Size);
        var bits = image.LockBits(rect, ImageLockMode.ReadOnly, PixelFormat.Format32bppRgb);
        try
        {
            byte* pixels = (byte*)bits.Scan0;
            int step = Math.Max(1, clientHeight / 500);
            for (int y = step; y < image.Height - step; y += step)
            {
                byte* row = pixels + y * bits.Stride;
                for (int x = 0; x < image.Width; x++)
                {
                    if (!Dark(row + x * 4) && !Red(row + x * 4)) continue;
                    int left = x, firstRed = -1, lastRed = -1;
                    while (x < image.Width)
                    {
                        byte* p = row + x * 4;
                        if (Red(p)) { if (firstRed < 0) firstRed = x; lastRed = x; }
                        else if (!Dark(p)) break;
                        x++;
                    }
                    int width = x - left;
                    if (firstRed < 0 || width < clientHeight / 5 || width > clientHeight / 2 ||
                        lastRed - firstRed > width / 32) continue;
                    int margin = Math.Max(2, width / 55);
                    if (left < margin || x + margin >= image.Width ||
                        !Panel(row + (left - margin) * 4) || !Panel(row + (x + margin) * 4)) continue;
                    int needle = (firstRed + lastRed) / 2;
                    int reach = Math.Max(2, width / 28);
                    if ((y >= reach && Red(pixels + (y - reach) * bits.Stride + needle * 4)) ||
                        (y + reach < image.Height && Red(pixels + (y + reach) * bits.Stride + needle * 4)))
                        return true;
                }
            }
            return false;
        }
        finally { image.UnlockBits(bits); }
    }
}

static class Native
{
    [StructLayout(LayoutKind.Sequential)] public struct Rect { public int Left, Top, Right, Bottom; }
    [StructLayout(LayoutKind.Sequential)] struct Mouse { public int X, Y; public uint Data, Flags, Time; public UIntPtr Extra; }
    [StructLayout(LayoutKind.Sequential)] struct Keyboard { public ushort Key, Scan; public uint Flags, Time; public UIntPtr Extra; }
    [StructLayout(LayoutKind.Explicit)] struct Payload
    {
        [FieldOffset(0)] public Mouse Mouse;
        [FieldOffset(0)] public Keyboard Keyboard;
    }
    [StructLayout(LayoutKind.Sequential)] struct Input { public uint Type; public Payload Data; }
    [DllImport("user32")] public static extern IntPtr GetForegroundWindow();
    [DllImport("user32", CharSet = CharSet.Unicode)] public static extern int GetWindowText(IntPtr hwnd, StringBuilder title, int size);
    [DllImport("user32")] public static extern bool GetClientRect(IntPtr hwnd, out Rect rect);
    [DllImport("user32")] public static extern bool ClientToScreen(IntPtr hwnd, ref Point p);
    [DllImport("user32")] public static extern bool GetCursorPos(out Point p);
    [DllImport("user32")] public static extern IntPtr WindowFromPoint(Point p);
    [DllImport("user32")] public static extern IntPtr GetAncestor(IntPtr hwnd, uint flag);
    [DllImport("user32")] public static extern bool RegisterHotKey(IntPtr hwnd, int id, uint modifiers, uint key);
    [DllImport("user32")] public static extern bool UnregisterHotKey(IntPtr hwnd, int id);
    [DllImport("user32")] public static extern short GetAsyncKeyState(int key);
    [DllImport("user32")] static extern uint SendInput(uint count, Input[] input, int size);
    [DllImport("user32")] public static extern bool SetProcessDPIAware();
    [DllImport("user32")] public static extern bool SetProcessDpiAwarenessContext(IntPtr context);

    public static bool Game(IntPtr hwnd)
    {
        var name = new StringBuilder(160);
        return hwnd != IntPtr.Zero && GetWindowText(hwnd, name, name.Capacity) > 0 &&
               name.ToString() == "How They Built the Pyramids";
    }

    [DllImport("user32")] public static extern bool IsIconic(IntPtr hwnd);
    [DllImport("user32")] static extern bool PrintWindow(IntPtr hwnd, IntPtr dc, uint flags);
    [DllImport("user32", CharSet = CharSet.Unicode)]
    static extern bool PostMessage(IntPtr hwnd, uint message, IntPtr key, IntPtr data);

    public static bool CaptureClient(IntPtr hwnd, Graphics target)
    {
        target.Clear(Color.Black);
        IntPtr dc = target.GetHdc();
        try { return PrintWindow(hwnd, dc, 3); } // PW_CLIENTONLY | PW_RENDERFULLCONTENT
        finally { target.ReleaseHdc(dc); }
    }

    public static bool WindowInput(IntPtr hwnd, bool treadmill, bool down, Point point)
    {
        if (!Game(hwnd) || (down && IsIconic(hwnd))) return false;
        if (treadmill)
            return PostMessage(hwnd, down ? 0x100u : 0x101u, (IntPtr)0x57,
                (IntPtr)(down ? 0x00110001 : unchecked((int)0xc0110001)));
        return PostMessage(hwnd, down ? 0x201u : 0x202u, down ? (IntPtr)1 : IntPtr.Zero,
            (IntPtr)((point.Y << 16) | (point.X & 0xffff)));
    }

    static bool MouseEvent(uint flags)
    {
        var input = new Input { Data = new Payload { Mouse = new Mouse { Flags = flags } } };
        return SendInput(1, new[] { input }, Marshal.SizeOf(typeof(Input))) == 1;
    }

    public static bool Press(IntPtr hwnd)
    {
        Point cursor;
        if (!GetCursorPos(out cursor) || GetAncestor(WindowFromPoint(cursor), 2) != hwnd ||
            GetAsyncKeyState(1) < 0 || GetForegroundWindow() != hwnd) return false;
        return MouseEvent(2);
    }

    public static void Release() { if (!MouseEvent(4)) MouseEvent(4); }

    static bool WEvent(bool down)
    {
        // Physical W on the game's WASD layout. Send distinct down/up edges.
        var key = new Keyboard { Scan = 0x11, Flags = down ? 8u : 10u };
        var input = new Input { Type = 1, Data = new Payload { Keyboard = key } };
        return SendInput(1, new[] { input }, Marshal.SizeOf(typeof(Input))) == 1;
    }
    public static bool PressW(IntPtr hwnd)
    {
        if (GetAsyncKeyState((int)Keys.W) < 0 || GetAsyncKeyState((int)Keys.ControlKey) < 0 ||
            GetAsyncKeyState((int)Keys.Menu) < 0 || GetAsyncKeyState((int)Keys.LWin) < 0 ||
            GetAsyncKeyState((int)Keys.RWin) < 0 || GetForegroundWindow() != hwnd) return false;
        return WEvent(true);
    }
    public static void ReleaseW() { if (!WEvent(false)) WEvent(false); }
}

// Unlike a Windows Forms timer this can wake between two presented frames,
// including while the control window is minimized.
sealed class PreciseWait : IDisposable
{
    [DllImport("kernel32", CharSet = CharSet.Unicode)]
    static extern IntPtr CreateWaitableTimerEx(IntPtr attr, string name, uint flags, uint access);
    [DllImport("kernel32")] static extern bool SetWaitableTimer(IntPtr handle, ref long time, int period, IntPtr callback, IntPtr arg, bool resume);
    [DllImport("kernel32")] static extern uint WaitForSingleObject(IntPtr handle, uint timeout);
    [DllImport("kernel32")] static extern bool CloseHandle(IntPtr handle);
    readonly IntPtr timer = CreateWaitableTimerEx(IntPtr.Zero, null, 2, 0x100002);
    public void Sleep(double ms)
    {
        if (ms <= 0) return;
        long due = -(long)Math.Max(1, ms * 10000);
        if (timer != IntPtr.Zero && SetWaitableTimer(timer, ref due, 0, IntPtr.Zero, IntPtr.Zero, false))
            WaitForSingleObject(timer, (uint)Math.Ceiling(ms) + 50);
        else Thread.Sleep((int)Math.Ceiling(ms));
    }
    public void Dispose() { if (timer != IntPtr.Zero) CloseHandle(timer); }
}

enum Training { None, Gains, Treadmill }

static class Recognition
{
    public static Training Read(Bitmap image, int height, Training only, ref int hint, out Reading needle)
    {
        needle = new Reading();
        if (only != Training.Treadmill && Workout.Read(image, height, ref hint, out needle))
            return Training.Gains;
        if (only != Training.Gains && Treadmill.Visible(image, height))
            return Training.Treadmill;
        return Training.None;
    }
}

sealed class TrainingOverlay : Form
{
    readonly Font heading = new Font("Segoe UI", 13, FontStyle.Bold);
    readonly Font legend = new Font("Segoe UI", 10);
    string titleLine = "", keysLine = "";
    Color accent;

    public TrainingOverlay()
    {
        Text = "PYRAMIDES · Training overlay";
        FormBorderStyle = FormBorderStyle.None;
        StartPosition = FormStartPosition.Manual;
        ShowInTaskbar = false;
        TopMost = true;
        DoubleBuffered = true;
        BackColor = Identity.Ink;
        Opacity = 0.94;
    }

    protected override bool ShowWithoutActivation { get { return true; } }
    protected override CreateParams CreateParams
    {
        get
        {
            var cp = base.CreateParams;
            // WS_EX_NOACTIVATE | TOOLWINDOW | LAYERED | TRANSPARENT
            cp.ExStyle |= 0x080800A0;
            return cp;
        }
    }

    public void RefreshForGame(string mode, Training found, bool active, bool modeKey, bool pauseKey)
    {
        IntPtr hwnd = Native.GetForegroundWindow();
        Point origin = Point.Empty;
        if (!Native.Game(hwnd) || !Native.ClientToScreen(hwnd, ref origin))
        {
            if (Visible) Hide();
            return;
        }
        string title = mode + (!active ? "  ·  Paused" : found == Training.None ? "  ·  Waiting" : "  ·  Active");
        string keys = modeKey ? "F9 Switch" : "Switch in app";
        keys += pauseKey ? (active ? "     F8 Pause" : "     F8 Resume") : "     Pause in app";
        var color = !active || found == Training.None ? Color.Silver :
            found == Training.Treadmill ? Identity.Lilac : Identity.Lime;
        if (titleLine != title || keysLine != keys)
        {
            titleLine = title;
            keysLine = keys;
            accent = color;
            AccessibleName = title + ". " + keys;
            Invalidate();
        }
        int pad = Math.Max(8, legend.Height / 2);
        var a = TextRenderer.MeasureText(titleLine, heading);
        var b = TextRenderer.MeasureText(keysLine, legend);
        var bounds = new Rectangle(origin.X + 2 * pad, origin.Y + 2 * pad,
            Math.Max(a.Width, b.Width) + 6 * pad, a.Height + b.Height + 2 * pad);
        if (Bounds != bounds) Bounds = bounds;
        if (!Visible) Show();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        int pad = Math.Max(8, legend.Height / 2);
        using (var brush = new SolidBrush(accent))
            e.Graphics.FillRectangle(brush, 0, 0, Math.Max(3, pad / 2), Height);
        Identity.Draw(e.Graphics, Identity.Mark, accent, pad + 2, pad + 4, pad * 2.4f);
        TextRenderer.DrawText(e.Graphics, titleLine, heading, new Point(4 * pad + 2, pad - 1), accent);
        TextRenderer.DrawText(e.Graphics, keysLine, legend, new Point(4 * pad + 2, pad + heading.Height + 1), Identity.Paper);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) { heading.Dispose(); legend.Dispose(); }
        base.Dispose(disposing);
    }
}

sealed class Helper : Form
{
    [DllImport("dwmapi.dll")]
    static extern int DwmSetWindowAttribute(IntPtr hwnd, int attribute, ref int value, int size);

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        if (!SystemInformation.HighContrast)
        {
            int dark = 1;
            DwmSetWindowAttribute(Handle, 20, ref dark, sizeof(int)); // DWMWA_USE_IMMERSIVE_DARK_MODE
        }
    }

    readonly Button toggle = new Button();
    readonly Button switchMode = new Button();
    readonly TrainingOverlay overlay = new TrainingOverlay();
    readonly Label state = new Label();
    readonly Label count = new Label();
    readonly System.Windows.Forms.Timer display = new System.Windows.Forms.Timer();
    readonly Stopwatch clock = Stopwatch.StartNew();
    readonly object inputLock = new object();
    volatile bool active = true, closing;
    volatile int generation;
    volatile string status = "Ready. Switch to the game and start a workout.";
    bool hotkey, modeHotkey;
    volatile Training manualOverride, detected;
    int taps;
    string ModeName
    {
        get
        {
            Training mode = manualOverride == Training.None ? detected : manualOverride;
            if (mode == Training.None) return "Automatic";
            return (manualOverride == Training.None ? "Auto · " : "") + (mode == Training.Treadmill ? "Treadmill" : "Gains");
        }
    }
    Thread worker;
    Bitmap capture;
    Graphics graphics;
    Timing timing = new Timing();
    int hint = -1, clicks;
    IntPtr lastWindow, boundGame;
    bool wasBackground;
    Bitmap windowFrame;
    Graphics windowGraphics;
    void ClearWindowFrame()
    {
        if (windowGraphics != null) windowGraphics.Dispose();
        if (windowFrame != null) windowFrame.Dispose();
        windowGraphics = null;
        windowFrame = null;
    }
    Rectangle region;
    int trackedY = -1;
    Size clientSize;
    double lastMatch, lastReport;
    int reads, fresh, lastNeedle = -1;
    double Now { get { return clock.ElapsedTicks * (1000.0 / Stopwatch.Frequency); } }

    public Helper(bool startOnTreadmill = false, EventWaitHandle showRequest = null)
    {
        manualOverride = startOnTreadmill ? Training.Treadmill : Training.None;
        Text = "PYRAMIDES";
        Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
        BackColor = Identity.Ink;
        ForeColor = Identity.Paper;
        Font = new Font("Segoe UI", 12);
        AutoScaleMode = AutoScaleMode.Dpi;
        ClientSize = new Size(500, 356);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        var header = new BrandHeader { Bounds = new Rectangle(0, 0, 500, 106) };
        state.SetBounds(18, 122, 464, 52);
        state.Text = "Ready. Switch to the game and start a workout.";
        count.SetBounds(18, 181, 464, 30);
        count.ForeColor = Identity.Lilac;
        count.Text = "Automatic clicks: 0";
        switchMode.SetBounds(18, 221, 464, 48);
        switchMode.Click += delegate { Switch(); };
        toggle.SetBounds(18, 283, 264, 52);
        toggle.Click += delegate { Toggle(); };
        var close = new Button { Text = "Quit" };
        close.SetBounds(296, 283, 186, 52);
        close.Click += delegate { Close(); };
        Identity.Button(switchMode, false);
        Identity.Button(toggle, true);
        Identity.Button(close, false);
        Controls.AddRange(new Control[] { header, state, count, switchMode, toggle, close });
        Shown += delegate {
            hotkey = Native.RegisterHotKey(Handle, 1, 0x4000, (uint)Keys.F8);
            modeHotkey = Native.RegisterHotKey(Handle, 2, 0x4000, (uint)Keys.F9);
            UpdateButton();
            worker = new Thread(Run) { IsBackground = true, Name = "Training bar" };
            worker.Start();
            display.Interval = 150;
            display.Tick += delegate {
                if (showRequest != null && showRequest.WaitOne(0))
                {
                    if (WindowState == FormWindowState.Minimized) WindowState = FormWindowState.Normal;
                    Show();
                    Activate();
                }
                state.Text = active ? status : "Paused.";
                count.Text = ModeName + "  ·  Clicks: " + Volatile.Read(ref clicks) + "  ·  W: " + Volatile.Read(ref taps);
                Text = "PYRAMIDES – " + count.Text + (active ? "" : " · Paused");
                overlay.RefreshForGame(ModeName, detected, active, modeHotkey, hotkey);
            };
            display.Start();
        };
        FormClosed += delegate {
            lock (inputLock) closing = true;
            display.Dispose();
            if (hotkey) Native.UnregisterHotKey(Handle, 1);
            if (modeHotkey) Native.UnregisterHotKey(Handle, 2);
            if (worker != null) worker.Join(500);
            overlay.Dispose();
        };
    }

    void ClearCapture()
    {
        if (graphics != null) graphics.Dispose();
        if (capture != null) capture.Dispose();
        graphics = null;
        capture = null;
    }

    void UpdateButton()
    {
        toggle.Text = (active ? "Pause" : "Resume") + (hotkey ? " (F8)" : "");
        switchMode.Text = (manualOverride == Training.None ? "Gains only" :
            manualOverride == Training.Gains ? "Treadmill only" : "Enable automatic mode") + (modeHotkey ? " (F9)" : "");
        overlay.RefreshForGame(ModeName, detected, active, modeHotkey, hotkey);
    }

    void Switch()
    {
        lock (inputLock)
        {
            manualOverride = manualOverride == Training.None ? Training.Gains :
                             manualOverride == Training.Gains ? Training.Treadmill : Training.None;
            detected = Training.None;
            generation++;
        }
        status = "Waiting for a workout.";
        UpdateButton();
    }

    void Toggle()
    {
        lock (inputLock) { active = !active; generation++; }
        state.Text = active ? "Ready. Switch to the game." : "Paused.";
        UpdateButton();
    }

    protected override void WndProc(ref Message m)
    {
        if (m.Msg == 0x0312 && m.WParam.ToInt32() == 1) Toggle();
        else if (m.Msg == 0x0312 && m.WParam.ToInt32() == 2) Switch();
        else base.WndProc(ref m);
    }

    void Run()
    {
        using (var wait = new PreciseWait())
        try
        {
            int version = -1;
            while (!closing)
            {
                int current = generation;
                if (version != current) { lastWindow = IntPtr.Zero; version = current; }
                double delay = active ? Poll(wait, current) : 80;
                wait.Sleep(delay);
            }
        }
        finally { ClearCapture(); ClearWindowFrame(); }
    }

    double Poll(PreciseWait wait, int version)
    {
        IntPtr hwnd = Native.GetForegroundWindow();
        bool background = !Native.Game(hwnd);
        if (!background) boundGame = hwnd;
        else hwnd = boundGame;
        if (!Native.Game(hwnd) || Native.IsIconic(hwnd))
        {
            detected = Training.None;
            status = Native.Game(hwnd) ? "Restore the game window to continue." : "Switch to the game once to bind its window.";
            ClearWindowFrame();
            lastWindow = IntPtr.Zero;
            return 90;
        }
        Native.Rect bounds;
        Point origin = Point.Empty;
        if (!Native.GetClientRect(hwnd, out bounds) || !Native.ClientToScreen(hwnd, ref origin) ||
            bounds.Right < 240 || bounds.Bottom < 180)
        {
            detected = Training.None;
            lastWindow = IntPtr.Zero;
            return 90;
        }
        Size size = new Size(bounds.Right, bounds.Bottom);
        if (hwnd != lastWindow || size != clientSize || background != wasBackground)
        {
            lastWindow = hwnd;
            clientSize = size;
            wasBackground = background;
            ClearWindowFrame();
            detected = Training.None;
            trackedY = -1;
            timing = new Timing();
            reads = fresh = 0;
            lastReport = Now;
        }
        Training only = manualOverride == Training.None ? detected : manualOverride;
        Rectangle gainsRegion = Workout.Region(size.Width, size.Height);
        Rectangle beltRegion = Treadmill.Region(size.Width, size.Height);
        Rectangle search = only == Training.Gains ? gainsRegion : only == Training.Treadmill ? beltRegion :
                           Rectangle.Union(gainsRegion, beltRegion);
        var next = search;
        if (only == Training.Gains && trackedY >= 0)
        {
            int radius = Math.Max(12, bounds.Bottom / 24);
            next = Rectangle.FromLTRB(search.Left, Math.Max(search.Top, trackedY - radius),
                                      search.Right, Math.Min(search.Bottom, trackedY + radius + 1));
        }
        try
        {
            if (capture == null || next != region)
            {
                ClearCapture();
                region = next;
                capture = new Bitmap(region.Width, region.Height, PixelFormat.Format32bppRgb);
                graphics = Graphics.FromImage(capture);
                hint = (trackedY < 0 ? (int)(bounds.Bottom * 0.853) : trackedY) - region.Top;
            }
            if (background)
            {
                if (windowFrame == null)
                {
                    windowFrame = new Bitmap(size.Width, size.Height, PixelFormat.Format32bppRgb);
                    windowGraphics = Graphics.FromImage(windowFrame);
                }
                if (!Native.CaptureClient(hwnd, windowGraphics))
                {
                    detected = Training.None;
                    lastWindow = IntPtr.Zero;
                    status = "Background capture unavailable. Switch back to the game.";
                    return 200;
                }
                graphics.DrawImage(windowFrame, new Rectangle(Point.Empty, region.Size), region, GraphicsUnit.Pixel);
            }
            else graphics.CopyFromScreen(origin.X + region.Left, origin.Y + region.Top, 0, 0, region.Size);
            double seen = Now;
            Reading reading;
            Training found = Recognition.Read(capture, size.Height, only, ref hint, out reading);
            if (found == Training.None)
            {
                // Briefly keep the fast crop if the moving needle covers a band.
                // No input is issued for a frame with no positive match.
                if (trackedY >= 0 && seen - lastMatch < 120) return 1;
                if (detected != Training.None)
                {
                    detected = Training.None;
                    trackedY = -1;
                    timing = new Timing();
                    status = "Waiting for a workout.";
                    return 0;
                }
                status = background ? "Bound to game. Waiting for a background workout." : "Waiting for a workout.";
                return 32;
            }
            if (version != generation || !active) return 1;
            if (detected != found)
            {
                reads = fresh = 0;
                lastReport = seen;
                status = found == Training.Gains ? "Gains detected." : "Treadmill detected.";
                detected = found;
            }
            if (found == Training.Treadmill)
            {
                status = "Treadmill detected. Tapping W.";
                lock (inputLock)
                {
                    if (closing || !active || generation != version || !(background ? Native.WindowInput(hwnd, true, true, Point.Empty) : Native.PressW(hwnd))) return 16;
                }
                try { Interlocked.Increment(ref taps); wait.Sleep(24); }
                finally { if (background) Native.WindowInput(hwnd, true, false, Point.Empty); else Native.ReleaseW(); }
                return 32;
            }
            // Discovery and tracking crops can have different horizontal origins.
            reading.Needle += region.Left;
            reading.Center += region.Left;
            if (trackedY < 0) trackedY = region.Top + hint;
            lastMatch = seen;
            reads++;
            if (lastNeedle != reading.Needle) fresh++;
            lastNeedle = reading.Needle;
            if (seen - lastReport >= 1000)
            {
                double seconds = (seen - lastReport) / 1000.0;
                status = string.Format("Training active · {0:F0} checks/s\n{1:F0} new needle positions/s", reads / seconds, fresh / seconds);
                lastReport = seen;
                reads = fresh = 0;
            }
            double due = timing.Deadline(reading, seen, Now);
            if (double.IsInfinity(due)) return 1;
            Point hit = new Point(reading.Center, region.Top + hint);
            wait.Sleep(due - Now);
            lock (inputLock)
            {
                if (closing || !active || generation != version || Now - due > 7 || !(background ? Native.WindowInput(hwnd, false, true, hit) : Native.Press(hwnd))) return 1;
            }
            try
            {
                timing.Sent(reading, Now);
                Interlocked.Increment(ref clicks);
                wait.Sleep(12);
            }
            finally { if (background) Native.WindowInput(hwnd, false, false, hit); else Native.Release(); }
            return 0;
        }
        catch (System.ComponentModel.Win32Exception)
        {
            detected = Training.None;
            status = "Waiting for the game window.";
            lastWindow = IntPtr.Zero;
            return 160;
        }
    }
}

static class Program
{
    static bool HasOption(string[] args, string name, string legacyName)
    {
        return Array.IndexOf(args, name) >= 0 || Array.IndexOf(args, legacyName) >= 0;
    }

    [STAThread] static void Main(string[] args)
    {
        try { Native.SetProcessDpiAwarenessContext(new IntPtr(-4)); }
        catch (EntryPointNotFoundException) { Native.SetProcessDPIAware(); }
        using (var mutex = new Mutex(false, "Local\\PyramidenTrainingsKlickhilfe"))
        using (var show = new EventWaitHandle(false, EventResetMode.AutoReset, "Local\\PyramidesShowTraining"))
        {
            bool primary;
            try { primary = mutex.WaitOne(0); }
            catch (AbandonedMutexException) { primary = true; }
            bool minimized = HasOption(args, "--in-game", "--im-spiel");
            if (!primary && minimized) return;
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            if (!minimized && !HasOption(args, "--skip-intro", "--ohne-intro") && Intro.MotionAllowed())
                using (var intro = new Intro()) intro.ShowDialog();
            if (!primary) { show.Set(); return; }
            using (var helper = new Helper(HasOption(args, "--treadmill", "--laufband"), show))
            {
                if (minimized)
                    helper.WindowState = FormWindowState.Minimized;
                Application.Run(helper);
            }
        }
    }
}
