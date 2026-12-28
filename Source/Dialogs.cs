using System;
using System.Collections.Generic;
using System.Globalization;
using RimWorld;
using UnityEngine;
using Verse;

namespace RecolorClothing
{
    /// <summary>Mirrors Craft With Color's colour dialog layout: preview, sliders and hex on the left, colour grids on the right.</summary>
    public class Dialog_ChooseRecolorColor : Window
    {
        private readonly RecolorBill bill;
        private readonly Color originalColor;
        private Color color;

        private readonly List<Color> standardColors;
        private readonly List<Color> savedColors;

        private static Rect lastWindowRect;

        private const float DIALOG_MARGIN = 24f;
        private const float DIALOG_LABEL_HEIGHT = 32f;
        private const float DIALOG_LABEL_MARGIN_TOP = 16f;
        private const float COLOR_WIDTH = 164f;
        private const float GAP = 16f;
        private const float SMALL_GAP = 8f;
        private const float SLIDERS_HEIGHT = 50f;
        private const float SLIDER_LABEL = 15f;
        private const float TEXT_BOX_HEIGHT = 18f;
        private const float TEXT_BOX_MARGIN = 6f;
        private const float COLOR_LIST_LABEL_HEIGHT = 20f;
        private const float COLOR_LIST_COLORS_ADJUST = -2f;
        private const float COLOR_LIST_SQUARE_SIZE = 28f;
        private const float COLOR_LIST_MARGIN = 2f;
        private const int COLOR_LIST_COLUMNS = 10;
        private const int COLOR_LIST_STANDARD_ROWS = 4;
        private const int COLOR_LIST_SAVED_ROWS = 2;
        private const float BUTTONS_HEIGHT = 30f;
        private const float BUTTONS_GAP = 24f;

        private const int COLOR_LIST_ROWS = COLOR_LIST_STANDARD_ROWS + COLOR_LIST_SAVED_ROWS;
        private const float COLOR_LIST_HEIGHT = COLOR_LIST_COLORS_ADJUST + 2 * COLOR_LIST_MARGIN + COLOR_LIST_LABEL_HEIGHT;
        private const float COLOR_LIST_WIDTH = COLOR_LIST_COLUMNS * COLOR_LIST_SQUARE_SIZE + 2 * COLOR_LIST_MARGIN;
        private const float DIALOG_MARGIN_ADJUST = DIALOG_MARGIN - DIALOG_LABEL_MARGIN_TOP;
        private const float LIST_SIDE_HEIGHT = 2 * COLOR_LIST_HEIGHT + COLOR_LIST_ROWS * COLOR_LIST_SQUARE_SIZE + GAP;
        private const float COLOR_HEIGHT = LIST_SIDE_HEIGHT - 2 * SMALL_GAP - SLIDERS_HEIGHT - TEXT_BOX_HEIGHT;
        private const float CONTENT_WIDTH = COLOR_WIDTH + GAP + COLOR_LIST_WIDTH;
        private const float CONTENT_HEIGHT = LIST_SIDE_HEIGHT + BUTTONS_GAP + BUTTONS_HEIGHT;
        private const float WIDTH = 2 * DIALOG_MARGIN + CONTENT_WIDTH;
        private const float HEIGHT = 2 * DIALOG_MARGIN + DIALOG_LABEL_HEIGHT + CONTENT_HEIGHT;

        private static readonly Color dimmedMult = new(0.4f, 0.4f, 0.4f);
        private static Color normalColor;
        private static Color dimmedColor;
        private static GUIStyle textBoxRightAlign;
        private static bool setupDone;

        public override Vector2 InitialSize => new(WIDTH, HEIGHT);
        protected override float Margin => DIALOG_LABEL_MARGIN_TOP;

        public Dialog_ChooseRecolorColor(RecolorBill bill)
        {
            this.bill = bill;
            originalColor = bill.chosenColor;
            color = bill.chosenColor;

            standardColors = GetStandardColors();
            savedColors = CraftWithColorCompat.GetSavedColors();

            doCloseX = true;
            closeOnClickedOutside = true;
            draggable = true;
        }

        private static List<Color> GetStandardColors()
        {
            var defs = DefDatabase<ColorDef>.AllDefsListForReading;
            var colors = new List<Color>(defs.Count);
            for (var i = 0; i < defs.Count; i++)
                if (defs[i].colorType is ColorType.Ideo or ColorType.Misc)
                    colors.Add(defs[i].color);
            colors.SortByColor(static c => c);
            return colors;
        }

        protected override void SetInitialSizeAndPosition()
        {
            base.SetInitialSizeAndPosition();
            if (lastWindowRect.width > 0)
                windowRect = lastWindowRect;
            else
                windowRect.x += 200f;
        }

        public override void PostClose()
        {
            lastWindowRect = windowRect;
            base.PostClose();
        }

        public override void OnCancelKeyPressed()
        {
            bill.chosenColor = originalColor;
            base.OnCancelKeyPressed();
        }

        public override void OnAcceptKeyPressed()
        {
            Accept();
            base.OnAcceptKeyPressed();
        }

        private void Accept()
        {
            bill.chosenColor = color;
            bill.isRandomColor = false;
        }

        private static void Setup()
        {
            if (setupDone) return;
            normalColor = GUI.color;
            dimmedColor = normalColor * dimmedMult;
            textBoxRightAlign = new GUIStyle(Text.CurTextFieldStyle) { alignment = TextAnchor.MiddleRight };
            setupDone = true;
        }

        public override void DoWindowContents(Rect inRect)
        {
            Setup();

            var hasSaved = savedColors is { Count: > 0 };

            var labelRect = inRect.TopPartPixels(DIALOG_LABEL_HEIGHT).ContractedBy(DIALOG_MARGIN_ADJUST, 0f);
            inRect = inRect.BottomPartPixels(inRect.height - DIALOG_LABEL_HEIGHT).ContractedBy(DIALOG_MARGIN_ADJUST);

            var anchor = Text.Anchor;

            Text.Font = GameFont.Medium;
            Widgets.Label(labelRect, "Select Color");
            Text.Font = GameFont.Small;

            var colorRect = new Rect(inRect.x, inRect.y, COLOR_WIDTH, COLOR_HEIGHT);
            Span<Rect> sliderRect = stackalloc Rect[3];
            SliceHorizontal(new Rect(inRect.x, colorRect.yMax + SMALL_GAP, COLOR_WIDTH, SLIDERS_HEIGHT), sliderRect);
            var hexRect = new Rect(inRect.x, sliderRect[2].yMax + SMALL_GAP, COLOR_WIDTH, TEXT_BOX_HEIGHT);

            Widgets.DrawBoxSolid(colorRect, color);

            Text.Anchor = TextAnchor.MiddleLeft;
            ColorSlider(sliderRect[0], "R", ref color.r);
            ColorSlider(sliderRect[1], "G", ref color.g);
            ColorSlider(sliderRect[2], "B", ref color.b);

            ColorBoxes(hexRect, ref color);

            Text.Anchor = TextAnchor.UpperLeft;
            var colorList = new Rect(colorRect.xMax + GAP, inRect.y, COLOR_LIST_WIDTH, 0f);

            DrawColorGrid(ref colorList, ref color, "Standard", standardColors, COLOR_LIST_STANDARD_ROWS);
            if (hasSaved)
                DrawColorGrid(ref colorList, ref color, "Saved", savedColors, COLOR_LIST_SAVED_ROWS);

            Span<Rect> buttonRect = stackalloc Rect[4];
            buttonRect = buttonRect[..(hasSaved ? 4 : 2)];
            SliceVertical(new Rect(inRect.x, inRect.yMax - BUTTONS_HEIGHT, inRect.width, BUTTONS_HEIGHT), buttonRect, BUTTONS_GAP);

            Text.Anchor = anchor;

            var next = 0;
            if (hasSaved)
            {
                var isSaved = IndexOfSaved(color) > -1;
                if (DrawButton(buttonRect[next++], "Delete", isSaved))
                    savedColors.Remove(color);
                if (DrawButton(buttonRect[next++], "Save", !isSaved && savedColors.Count < COLOR_LIST_SAVED_ROWS * COLOR_LIST_COLUMNS))
                    savedColors.Add(color);
            }

            if (DrawButton(buttonRect[next++], "Cancel"))
            {
                bill.chosenColor = originalColor;
                Close();
            }

            if (DrawButton(buttonRect[next], "Accept"))
            {
                Accept();
                Close();
            }
        }

        private int IndexOfSaved(Color target)
        {
            for (var i = 0; i < savedColors.Count; i++)
                if (savedColors[i].IndistinguishableFrom(target)) return i;
            return -1;
        }

        private static void ColorSlider(Rect rect, string label, ref float value)
        {
            rect.y -= 1.6f;
            Widgets.Label(rect, label);
            rect.y += 1.6f;
            rect.xMin += SLIDER_LABEL;
            value = Widgets.HorizontalSlider(rect, value, 0f, 1f);
        }

        private static void DrawColorGrid(ref Rect rect, ref Color color, string label, List<Color> colors, int rows)
        {
            rect.height = COLOR_LIST_HEIGHT + rows * COLOR_LIST_SQUARE_SIZE;
            var colorsHeight = rows * COLOR_LIST_SQUARE_SIZE - COLOR_LIST_COLORS_ADJUST;
            var innerRect = rect.ContractedBy(COLOR_LIST_MARGIN);

            GUI.color = dimmedColor;
            Widgets.DrawBox(rect);
            GUI.color = normalColor;

            Widgets.Label(innerRect.TopPartPixels(COLOR_LIST_LABEL_HEIGHT), label);

            var colorsRect = innerRect.BottomPartPixels(colorsHeight);
            var count = Math.Min(colors.Count, rows * COLOR_LIST_COLUMNS);

            for (var i = 0; i < count; i++)
            {
                var swatch = new Rect(
                    colorsRect.x + i % COLOR_LIST_COLUMNS * COLOR_LIST_SQUARE_SIZE,
                    colorsRect.y + i / COLOR_LIST_COLUMNS * COLOR_LIST_SQUARE_SIZE,
                    COLOR_LIST_SQUARE_SIZE - 2f,
                    COLOR_LIST_SQUARE_SIZE - 2f);

                Widgets.DrawBoxSolid(swatch, colors[i]);

                if (colors[i].IndistinguishableFrom(color))
                {
                    var old = GUI.color;
                    GUI.color = Color.white;
                    Widgets.DrawBox(swatch, 2);
                    GUI.color = old;
                }

                if (Widgets.ButtonInvisible(swatch))
                    color = colors[i];
            }

            rect.y += rect.height + GAP;
        }

        private static void ColorBoxes(Rect rect, ref Color color)
        {
            var hexWidth = Text.CalcSize("FFFFFF").x + TEXT_BOX_MARGIN;
            var decWidth = Text.CalcSize("255").x + TEXT_BOX_MARGIN;
            var hexRect = rect.LeftPartPixels(hexWidth);
            Span<Rect> decRect = stackalloc Rect[3];
            SliceVertical(rect.RightPartPixels(3f * decWidth), decRect, 1f);
            var slashRect = new Rect(hexRect.xMax + 0.8f, rect.y + 1.6f, decRect[0].x - hexRect.xMax, rect.height);

            Color32 col32 = color;
            var oldHex = ColorText.Hex(col32);
            var newHex = Widgets.TextField(hexRect, oldHex).ToUpper();
            if (oldHex != newHex)
            {
                if (oldHex.Length != newHex.Length)
                    newHex = newHex.PadRight(6, '0').Substring(0, 6);
                if (!uint.TryParse(newHex, NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture, out var rgb)) return;
                col32.r = (byte)(rgb >> 16);
                col32.g = (byte)((rgb >> 8) & 0xff);
                col32.b = (byte)(rgb & 0xff);
                color = col32;
            }

            if (slashRect.width >= Text.CalcSize("/").x)
            {
                Text.Anchor = TextAnchor.MiddleCenter;
                Widgets.Label(slashRect, "/");
            }

            ColorDecBox(decRect[0], ref color.r);
            ColorDecBox(decRect[1], ref color.g);
            ColorDecBox(decRect[2], ref color.b);
        }

        private static void ColorDecBox(Rect rect, ref float value)
        {
            var oldText = ColorText.Byte(Mathf.RoundToInt(255f * value));
            var newText = GUI.TextField(rect, oldText, textBoxRightAlign);
            if (oldText == newText) return;
            if (uint.TryParse(newText, out var entered))
                value = Mathf.Clamp(entered / 255f, 0f, 1f);
        }

        private static bool DrawButton(Rect rect, string label, bool active = true)
        {
            GUI.color = active ? normalColor : dimmedColor;
            var pressed = Widgets.ButtonText(rect, label, active: active);
            GUI.color = normalColor;
            return pressed;
        }

        private static void SliceHorizontal(Rect rect, Span<Rect> rows, float gap = 0f)
        {
            var height = (rect.height - gap * (rows.Length - 1)) / rows.Length;
            for (var i = 0; i < rows.Length; i++)
            {
                rows[i] = rect;
                rows[i].height = height;
                rows[i].y = rect.y + i * (height + gap);
            }
        }

        private static void SliceVertical(Rect rect, Span<Rect> columns, float gap = 0f)
        {
            var width = (rect.width - gap * (columns.Length - 1)) / columns.Length;
            for (var i = 0; i < columns.Length; i++)
            {
                columns[i] = rect;
                columns[i].width = width;
                columns[i].x = rect.x + i * (width + gap);
            }
        }
    }
}
