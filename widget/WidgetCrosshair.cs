using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using Windows.Foundation;
using Windows.Storage;
using Windows.UI;
using Windows.UI.Xaml.Controls;
using Windows.UI.Xaml.Media;
using Windows.UI.Xaml.Shapes;

namespace FreeCrosshairWidget
{
    public enum CrosshairStyle { Cross, TShape, XShape, Dot, Circle, CircleCross, Image }

    /// <summary>
    /// Same settings as the desktop app's CrosshairSettings, so desktop "crosshair codes" (FC1:...) paste straight in.
    /// </summary>
    public class WidgetCrosshair
    {
        public CrosshairStyle Style = CrosshairStyle.Cross;
        public Color Color = Color.FromArgb(255, 0, 255, 0);
        public int Length = 6, Thickness = 2, Gap = 3;
        public bool CenterDot = false; public int DotSize = 2; public bool RoundDot = false;
        public int CircleRadius = 10;
        public bool Outline = true; public int OutlineThickness = 1; public Color OutlineColor = Color.FromArgb(255, 0, 0, 0);
        public int Opacity = 100, OffsetX = 0, OffsetY = 0;

        const string Prefix = "FC1:";
        const string SettingKey = "CrosshairCode";

        // ---------- presets (same as the desktop app's starter profiles) ----------

        public static readonly KeyValuePair<string, WidgetCrosshair>[] Presets =
        {
            new KeyValuePair<string, WidgetCrosshair>("Green cross", new WidgetCrosshair()),
            new KeyValuePair<string, WidgetCrosshair>("Cyan dot", new WidgetCrosshair { Style = CrosshairStyle.Dot, Color = Color.FromArgb(255, 0, 255, 255), DotSize = 4, RoundDot = true }),
            new KeyValuePair<string, WidgetCrosshair>("Red circle", new WidgetCrosshair { Style = CrosshairStyle.Circle, Color = Color.FromArgb(255, 255, 40, 40), CircleRadius = 12, Thickness = 2, CenterDot = true, DotSize = 2 }),
            new KeyValuePair<string, WidgetCrosshair>("White cross", new WidgetCrosshair { Color = Color.FromArgb(255, 255, 255, 255), Length = 10, Thickness = 2, Gap = 5, CenterDot = true, DotSize = 2 }),
        };

        // ---------- storage ----------

        public static WidgetCrosshair Load()
        {
            try
            {
                var code = ApplicationData.Current.LocalSettings.Values[SettingKey] as string;
                if (TryParse(code, out var c)) return c;
            }
            catch { }
            return new WidgetCrosshair();
        }

        public void Save()
        {
            ApplicationData.Current.LocalSettings.Values[SettingKey] = ToCode();
        }

        // ---------- share codes ----------

        public string ToCode()
        {
            var sb = new StringBuilder();
            void Add(string k, string v) { sb.Append(k).Append('=').Append(v).Append(';'); }
            Add("Style", Style.ToString());
            Add("Color", Hex(Color));
            Add("Length", I(Length)); Add("Thickness", I(Thickness)); Add("Gap", I(Gap));
            Add("CenterDot", B(CenterDot)); Add("DotSize", I(DotSize)); Add("RoundDot", B(RoundDot));
            Add("CircleRadius", I(CircleRadius));
            Add("Outline", B(Outline)); Add("OutlineThickness", I(OutlineThickness)); Add("OutlineColor", Hex(OutlineColor));
            Add("ImageScale", "100");
            Add("Opacity", I(Opacity)); Add("OffsetX", I(OffsetX)); Add("OffsetY", I(OffsetY));
            return Prefix + Convert.ToBase64String(Encoding.UTF8.GetBytes(sb.ToString()));
        }

        public static bool TryParse(string code, out WidgetCrosshair result)
        {
            result = null;
            if (string.IsNullOrWhiteSpace(code)) return false;
            code = code.Trim();
            int at = code.IndexOf(Prefix, StringComparison.Ordinal);
            if (at < 0) return false;
            code = code.Substring(at + Prefix.Length).Trim();
            int end = 0;
            while (end < code.Length && (char.IsLetterOrDigit(code[end]) || code[end] == '+' || code[end] == '/' || code[end] == '=')) end++;
            code = code.Substring(0, end);
            try
            {
                string text = Encoding.UTF8.GetString(Convert.FromBase64String(code));
                var c = new WidgetCrosshair();
                foreach (var part in text.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries))
                {
                    int eq = part.IndexOf('=');
                    if (eq > 0) c.Set(part.Substring(0, eq).Trim(), part.Substring(eq + 1).Trim());
                }
                c.Clamp();
                result = c;
                return true;
            }
            catch { return false; }
        }

        void Set(string k, string v)
        {
            try
            {
                switch (k.ToLowerInvariant())
                {
                    case "style": Style = (CrosshairStyle)Enum.Parse(typeof(CrosshairStyle), v, true); break;
                    case "color": Color = ParseColor(v); break;
                    case "length": Length = P(v); break;
                    case "thickness": Thickness = P(v); break;
                    case "gap": Gap = P(v); break;
                    case "centerdot": CenterDot = PB(v); break;
                    case "dotsize": DotSize = P(v); break;
                    case "rounddot": RoundDot = PB(v); break;
                    case "circleradius": CircleRadius = P(v); break;
                    case "outline": Outline = PB(v); break;
                    case "outlinethickness": OutlineThickness = P(v); break;
                    case "outlinecolor": OutlineColor = ParseColor(v); break;
                    case "opacity": Opacity = P(v); break;
                    case "offsetx": OffsetX = P(v); break;
                    case "offsety": OffsetY = P(v); break;
                }
            }
            catch { }
        }

        public void Clamp()
        {
            Length = Clamp(Length, 0, 200); Thickness = Clamp(Thickness, 1, 50); Gap = Clamp(Gap, -20, 200);
            DotSize = Clamp(DotSize, 1, 50); CircleRadius = Clamp(CircleRadius, 1, 300);
            OutlineThickness = Clamp(OutlineThickness, 1, 10); Opacity = Clamp(Opacity, 5, 100);
            OffsetX = Clamp(OffsetX, -2000, 2000); OffsetY = Clamp(OffsetY, -2000, 2000);
        }

        static int Clamp(int v, int lo, int hi) { return Math.Max(lo, Math.Min(hi, v)); }
        static string I(int v) { return v.ToString(CultureInfo.InvariantCulture); }
        static string B(bool v) { return v ? "true" : "false"; }
        static int P(string v) { return int.Parse(v, CultureInfo.InvariantCulture); }
        static bool PB(string v) { return v.Equals("true", StringComparison.OrdinalIgnoreCase) || v == "1"; }
        static string Hex(Color c) { return "#" + (c.A == 255 ? "" : c.A.ToString("X2")) + c.R.ToString("X2") + c.G.ToString("X2") + c.B.ToString("X2"); }
        static Color ParseColor(string s)
        {
            string h = s.Trim().TrimStart('#');
            if (h.Length == 6) h = "FF" + h;
            uint v = uint.Parse(h, NumberStyles.HexNumber, CultureInfo.InvariantCulture);
            return Color.FromArgb((byte)(v >> 24), (byte)(v >> 16), (byte)(v >> 8), (byte)v);
        }

        // ---------- drawing ----------

        /// <summary>Half-size in physical pixels of the area the crosshair needs (same rule as the desktop app).</summary>
        public int Extent()
        {
            int o = Outline ? OutlineThickness : 0;
            int lines = Thickness + Math.Max(0, Gap) + Length;
            int circle = CircleRadius + Thickness;
            int e;
            switch (Style)
            {
                case CrosshairStyle.Dot: e = DotSize; break;
                case CrosshairStyle.Circle: e = Math.Max(circle, DotSize); break;
                case CrosshairStyle.CircleCross: e = Math.Max(circle, lines); break;
                default: e = lines; break;
            }
            return e + o + 4;
        }

        /// <summary>
        /// Rebuilds the canvas with XAML shapes. Sizes are in physical pixels; <paramref name="scale"/> is
        /// raw pixels per view pixel (Windows display scaling), so lines stay the intended pixel width.
        /// </summary>
        public void Draw(Canvas canvas, double scale)
        {
            canvas.Children.Clear();
            int half = Extent();
            canvas.Width = canvas.Height = 2 * half / scale;
            canvas.Opacity = Opacity / 100.0;
            canvas.RenderTransform = new TranslateTransform { X = OffsetX / scale, Y = OffsetY / scale };
            var d = new Drawer(canvas, scale, this);
            int c = half, o = Outline ? OutlineThickness : 0;

            switch (Style)
            {
                case CrosshairStyle.Cross: d.Arms(c, o, true, this); break;
                case CrosshairStyle.TShape: d.Arms(c, o, false, this); break;
                case CrosshairStyle.XShape: d.XLines(c, o); break;
                case CrosshairStyle.Dot: d.Dot(c, DotSize, o); return;
                case CrosshairStyle.Circle: d.Circle(c, o); break;
                case CrosshairStyle.CircleCross: d.Circle(c, o); d.Arms(c, o, true, this); break;
                case CrosshairStyle.Image:
                    // Custom images can't travel in a crosshair code; show a small cross instead.
                    var f = (WidgetCrosshair)MemberwiseClone();
                    f.Length = 5; f.Gap = 2; f.Thickness = 1;
                    d.Arms(c, Outline ? 1 : 0, true, f);
                    break;
            }
            if (CenterDot) d.Dot(c, DotSize, o);
        }

        class Drawer
        {
            readonly Canvas canvas; readonly double k; readonly WidgetCrosshair s;
            readonly SolidColorBrush fill, outline;
            public Drawer(Canvas canvas, double scale, WidgetCrosshair s)
            {
                this.canvas = canvas; k = scale; this.s = s;
                fill = new SolidColorBrush(s.Color);
                outline = new SolidColorBrush(s.OutlineColor);
            }

            void Box(double x, double y, double w, double h, Brush b)
            {
                if (w <= 0 || h <= 0) return;
                var r = new Rectangle { Width = w / k, Height = h / k, Fill = b };
                Canvas.SetLeft(r, x / k); Canvas.SetTop(r, y / k);
                canvas.Children.Add(r);
            }

            public void Arms(int c, int o, bool top, WidgetCrosshair p)
            {
                int t = p.Thickness, gap = p.Gap, len = p.Length;
                if (len <= 0) return;
                int c0 = c - t / 2, c1 = c0 + t;
                var arms = new List<Windows.Foundation.Rect>
                {
                    new Windows.Foundation.Rect(c1 + gap, c0, len, t),
                    new Windows.Foundation.Rect(c0 - gap - len, c0, len, t),
                    new Windows.Foundation.Rect(c0, c1 + gap, t, len),
                };
                if (top) arms.Add(new Windows.Foundation.Rect(c0, c0 - gap - len, t, len));
                if (o > 0) foreach (var a in arms) Box(a.X - o, a.Y - o, a.Width + 2 * o, a.Height + 2 * o, outline);
                foreach (var a in arms) Box(a.X, a.Y, a.Width, a.Height, fill);
            }

            public void Dot(int c, int size, int o)
            {
                int x = c - size / 2;
                if (!s.RoundDot || size < 3)
                {
                    if (o > 0) Box(x - o, x - o, size + 2 * o, size + 2 * o, outline);
                    Box(x, x, size, size, fill);
                    return;
                }
                if (o > 0) Ell(x - o, x - o, size + 2 * o, outline, null, 0);
                Ell(x, x, size, fill, null, 0);
            }

            public void Circle(int c, int o)
            {
                // XAML draws an ellipse's stroke inside its box; grow the box so the ring sits on the radius.
                double mid = c + 0.5, r = s.CircleRadius, t = s.Thickness;
                if (o > 0) { double w = t + 2 * o; Ell(mid - r - w / 2, mid - r - w / 2, 2 * r + w, null, outline, w); }
                Ell(mid - r - t / 2, mid - r - t / 2, 2 * r + t, null, fill, t);
            }

            void Ell(double x, double y, double size, Brush fillBrush, Brush stroke, double strokeW)
            {
                var e = new Ellipse { Width = size / k, Height = size / k, Fill = fillBrush, Stroke = stroke, StrokeThickness = strokeW / k };
                Canvas.SetLeft(e, x / k); Canvas.SetTop(e, y / k);
                canvas.Children.Add(e);
            }

            public void XLines(int c, int o)
            {
                double m = c + 0.5, t = s.Thickness;
                double d0 = (s.Gap + t / 2) * 0.7071, d1 = (s.Gap + t / 2 + s.Length) * 0.7071;
                var segs = new[]
                {
                    new[] { m + d0, m + d0, m + d1, m + d1 }, new[] { m - d0, m + d0, m - d1, m + d1 },
                    new[] { m + d0, m - d0, m + d1, m - d1 }, new[] { m - d0, m - d0, m - d1, m - d1 },
                };
                if (o > 0) foreach (var g in segs) Line(g, t + 2 * o, outline, PenLineCap.Square);
                foreach (var g in segs) Line(g, t, fill, PenLineCap.Flat);
            }

            void Line(double[] g, double w, Brush b, PenLineCap cap)
            {
                canvas.Children.Add(new Line
                {
                    X1 = g[0] / k, Y1 = g[1] / k, X2 = g[2] / k, Y2 = g[3] / k,
                    Stroke = b, StrokeThickness = w / k, StrokeStartLineCap = cap, StrokeEndLineCap = cap
                });
            }
        }
    }
}
