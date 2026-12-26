using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace PhilsReusabilitySuite
{
    /// <summary>
    /// The suite's window styles, on KSP's own graphics (Skin.cs).
    /// </summary>
    static partial class Look
    {
        public static GUIStyle Window, Header, Title, TitleMuted, Eyebrow, EyebrowRight, H2, H2Muted, Close,
            Tab, TabOn, Card, CardReuse, CardSel, Name, Meta, MetaGood, MetaWarn, MetaBad,
            ChipNew, ChipReuse, ChipGrey, ChipWarn, Price, PriceFree, PriceSub,
            RowKey, RowVal, RowValGood, RowValAmber, RowTotalKey, RowTotal,
            Seg, SegOn, SegSub, SegSubOn, Go, GoOff, Ghost, GhostOn, Link, Hint, Notice, NoticeGood, Footer, FooterText,
            Section, Empty, Bar, PictureBox;

        static readonly Dictionary<Color, Texture2D> solids = new Dictionary<Color, Texture2D>();

        public static void Init()
        {
            if (Skin != null) return;
            InitSkin();
            Window = WindowStyle();
            Header = new GUIStyle { padding = new RectOffset(14, 8, 0, 0) };
            Title = Text(16, Accent, FontStyle.Bold, TextAnchor.MiddleCenter);
            TitleMuted = Title;
            Eyebrow = Text(12, Ink2);
            EyebrowRight = Text(12, Ink2, align: TextAnchor.MiddleRight);
            H2 = Text(17, Ink, FontStyle.Bold);
            H2Muted = Text(15, Ink);
            Close = KspButton(15);
            Close.padding = new RectOffset(0, 0, 0, 2);

            Tab = KspButton(13);
            Tab.padding = new RectOffset(12, 12, 0, 0);
            TabOn = KspButton(13, on: true);
            TabOn.padding = Tab.padding;

            Card = KspBox(new RectOffset(10, 10, 7, 7));
            CardReuse = Card;
            CardSel = new GUIStyle(Card) { border = new RectOffset(5, 5, 5, 5) };
            Color wash = Accent, edge = Accent;
            wash.a = 0.10f;
            edge.a = 0.7f;
            CardSel.normal.background = Round(wash, edge, 4);
            Name = Text(13, Ink, FontStyle.Bold);
            Meta = Text(12, Ink2, wrap: true);
            MetaGood = Text(12, Good, wrap: true);
            MetaWarn = Text(12, Warn, wrap: true);
            MetaBad = Text(12, Bad, wrap: true);

            // Short notes beside a name: colored words, no box.
            ChipNew = Text(12, Ink2);
            ChipReuse = Text(12, Good);
            ChipGrey = Text(12, Ink3);
            ChipWarn = Text(12, Warn);

            Price = Text(14, Ink, FontStyle.Bold, TextAnchor.MiddleRight);
            PriceFree = Text(14, Good, FontStyle.Bold, TextAnchor.MiddleRight);
            PriceSub = Text(12, Ink2, align: TextAnchor.MiddleRight);

            RowKey = Text(13, Ink2);
            RowVal = Text(13, Ink, FontStyle.Bold, TextAnchor.MiddleRight);
            RowValGood = Text(13, Good, FontStyle.Bold, TextAnchor.MiddleRight);
            RowValAmber = Text(13, Warn, FontStyle.Bold, TextAnchor.MiddleRight);
            RowTotalKey = Text(14, Ink, FontStyle.Bold);
            RowTotal = Text(16, Ink, FontStyle.Bold, TextAnchor.MiddleRight);

            Seg = KspButton(13);
            SegOn = KspButton(13, on: true);
            SegSub = Text(11, Ink3, align: TextAnchor.MiddleCenter);
            SegSubOn = Text(11, ButtonOnInk, align: TextAnchor.MiddleCenter);

            Go = KspButton(14);
            GoOff = KspButton(14, ink: Ink3);
            Ghost = KspButton(13);
            GhostOn = KspButton(13, on: true);
            Link = Text(12, Accent, align: TextAnchor.MiddleCenter);   // IMGUI has no underline, so links are green
            Link.hover.textColor = Ink;
            Hint = Text(12, Ink3, wrap: true);
            PictureBox = KspBox(new RectOffset(0, 0, 0, 0));
            Notice = new GUIStyle(Text(13, Ink2, wrap: true)) { border = PictureBox.border, padding = new RectOffset(10, 10, 7, 7) };
            Notice.normal.background = PictureBox.normal.background;
            NoticeGood = Notice;
            Footer = new GUIStyle { padding = new RectOffset(14, 14, 6, 10) };
            FooterText = Text(12, Ink2, wrap: true);
            Section = Text(13, Accent, FontStyle.Bold);
            Empty = Text(13, Ink3, wrap: true, align: TextAnchor.MiddleCenter);
            Bar = new GUIStyle();
        }

        public static Texture2D Solid(Color c)
        {
            if (!solids.TryGetValue(c, out Texture2D t) || t == null) solids[c] = t = Make(1, 1, (x, y) => c);
            return t;
        }

        public static void Fill(Rect r, Color c)
        {
            if (Event.current.type == EventType.Repaint) GUI.DrawTexture(r, Solid(c));
        }

        /// <summary>A progress bar drawn in the last layout rect's space.</summary>
        public static void ProgressBar(float fraction, float width, float height = 7)
        {
            Rect r = GUILayoutUtility.GetRect(width, height, GUILayout.Width(width), GUILayout.Height(height));
            r.y += 3;
            Fill(r, new Color(0, 0, 0, 0.6f));
            Fill(new Rect(r.x, r.y, r.width * Mathf.Clamp01(fraction), r.height), Accent);
        }

        public static void Chip(string text, GUIStyle style)
        {
            GUILayout.Label(text, style, GUILayout.Height(24), GUILayout.ExpandWidth(false));
        }

        /// <summary>
        /// A design's picture in a box, as Phil's Builds' library shows them, or an empty box when it has none. A copy
        /// that's missing parts gets a marker: the picture is of the whole design.
        /// </summary>
        public static void Picture(Texture2D picture, float width, float height, bool missing = false)
        {
            Rect r = GUILayoutUtility.GetRect(width, height, GUILayout.Width(width), GUILayout.Height(height));
            if (Event.current.type != EventType.Repaint) return;
            PictureBox.Draw(r, false, false, false, false);
            if (picture != null) GUI.DrawTexture(new Rect(r.x + 3, r.y + 3, r.width - 6, r.height - 6), picture, ScaleMode.ScaleToFit);
            if (!missing) return;
            // A small picture gets a yellow corner; a big one says so.
            if (r.width < 100) GUI.DrawTexture(new Rect(r.xMax - 12, r.yMax - 12, 8, 8), Solid(Warn));
            else ChipWarn.Draw(new Rect(r.x + 6, r.yMax - 24, 92, 20), "Parts missing", false, false, false, false);
        }

        static GUIStyle Text(int size, Color color, FontStyle style = FontStyle.Normal, TextAnchor align = TextAnchor.MiddleLeft, bool wrap = false)
        {
            // Room above and below each line, so GUILayout doesn't pack lines on top of each other. Not clipped:
            // letters that hang below the line (g, p, q, y, a comma) can fall outside the box GUILayout gives it.
            GUIStyle s = Words(new GUIStyle { wordWrap = wrap, clipping = TextClipping.Overflow, padding = new RectOffset(0, 0, 2, 3), margin = new RectOffset(0, 0, 1, 1) }, size, color, style, align);
            return s;
        }

        /// <summary>The old toolbar icon, a hangar outline: drawn only if Textures/toolbar.png is missing.</summary>
        public static Texture2D Icon()
        {
            return Make(38, 38, (x, y) =>
            {
                bool wall = (x >= 7 && x <= 9 || x >= 28 && x <= 30) && y >= 6 && y <= 20;
                bool floor = y >= 6 && y <= 8 && x >= 7 && x <= 30;
                int roofY = 20 + (x < 19 ? x - 7 : 30 - x) * 9 / 12;
                bool roof = x >= 7 && x <= 30 && y >= roofY - 1 && y <= roofY + 1;
                bool door = (x >= 14 && x <= 15 || x >= 22 && x <= 23) && y >= 6 && y <= 15 || y >= 14 && y <= 15 && x >= 14 && x <= 23;
                return wall || floor || roof || door ? Hex(0xffa62b) : new Color(0, 0, 0, 0);
            });
        }
    }
}
