using System.Collections.Generic;
using FloatSubMenus;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;

namespace RecolorClothing
{
    [StaticConstructorOnStartup]
    public static class HarmonyPatches
    {
        static HarmonyPatches()
        {
            new Harmony("rocket.recolorclothing").PatchAll(typeof(HarmonyPatches).Assembly);
            Log.Message("[RecolorClothing] Harmony patches applied.");
        }
    }

    [HarmonyPatch(typeof(BillStack), nameof(BillStack.AddBill))]
    public static class Patch_BillStack_AddBill
    {
        public static void Prefix(ref Bill bill)
        {
            if (bill is Bill_Production and not RecolorBill && bill.recipe == RecolorDefOf.RecolorClothing)
                bill = new RecolorBill(bill.recipe);
        }
    }

    /// <summary>Dye is a fixed cost of the recipe, so it is hidden from the ingredient filter of recolor bills.</summary>
    [HarmonyPatch(typeof(ThingFilterUI), nameof(ThingFilterUI.DoThingFilterConfigWindow))]
    public static class Patch_ThingFilterUI_HideDye
    {
        internal static bool IsRecolorBillFilter;

        private static readonly List<ThingDef> Hidden = new();

        public static void Prefix(ref IEnumerable<ThingDef> forceHiddenDefs)
        {
            if (!IsRecolorBillFilter || ReferenceEquals(forceHiddenDefs, Hidden)) return;

            Hidden.Clear();
            if (forceHiddenDefs != null) Hidden.AddRange(forceHiddenDefs);
            Hidden.Add(ThingDefOf.Dye);
            forceHiddenDefs = Hidden;
        }
    }

    [HarmonyPatch(typeof(Dialog_BillConfig), nameof(Dialog_BillConfig.DoWindowContents))]
    public static class Patch_BillConfig_UI
    {
        private static readonly AccessTools.FieldRef<Dialog_BillConfig, Bill_Production> BillRef =
            AccessTools.FieldRefAccess<Dialog_BillConfig, Bill_Production>("bill");

        private const float IconSize = 28f;
        private const float CheckSize = 24f;
        private const float BottomOffset = 62f;

        private static readonly Color RandomMarkColor = new(1f, 1f, 1f, 0.8f);
        private static readonly Color SwatchBorderColor = new(0.4f, 0.4f, 0.4f);
        private static readonly Color HexColor = new(0.6f, 0.6f, 0.6f);

        public static void Prefix(Dialog_BillConfig __instance, out RecolorBill __state)
        {
            __state = BillRef(__instance) as RecolorBill;
            Patch_ThingFilterUI_HideDye.IsRecolorBillFilter = __state != null;
        }

        public static void Postfix(Rect inRect, RecolorBill __state)
        {
            Patch_ThingFilterUI_HideDye.IsRecolorBillFilter = false;
            if (__state != null) DrawColorControls(inRect, __state);
        }

        private static void DrawColorControls(Rect inRect, RecolorBill bill)
        {
            var columnWidth = Mathf.Floor((inRect.width - 34f) / 3f);
            var y = inRect.yMax - BottomOffset - IconSize;
            var x = inRect.x;

            Text.Font = GameFont.Small;
            var oldColor = GUI.color;

            var labelRect = new Rect(x, y + (IconSize - CheckSize) / 2f, columnWidth - IconSize - 10f, CheckSize);
            Widgets.Label(labelRect, "Recolor");

            var swatchRect = new Rect(x + columnWidth - IconSize, y, IconSize, IconSize);
            Widgets.DrawBoxSolid(swatchRect, bill.chosenColor);

            if (bill.isRandomColor)
            {
                GUI.color = RandomMarkColor;
                Widgets.Label(new Rect(swatchRect.x + 4f, swatchRect.y + 2f, swatchRect.width, swatchRect.height), "?");
                GUI.color = oldColor;
                TooltipHandler.TipRegion(swatchRect, "Random color");
            }

            GUI.color = SwatchBorderColor;
            Widgets.DrawBox(swatchRect);
            GUI.color = oldColor;

            if (Widgets.ButtonInvisible(swatchRect))
                OpenColorMenu(bill);

            Text.Font = GameFont.Tiny;
            var hexRect = new Rect(x, y + IconSize + 2f, columnWidth, 16f);
            GUI.color = HexColor;
            Widgets.Label(hexRect, ColorText.HashHex(bill.chosenColor));
            GUI.color = oldColor;
            Text.Font = GameFont.Small;
        }

        private static void OpenColorMenu(RecolorBill bill)
        {
            var options = new List<FloatMenuOption>
            {
                new("Select...", () =>
                {
                    bill.isRandomColor = false;
                    Find.WindowStack.Add(new Dialog_ChooseRecolorColor(bill));
                }),
                new("Random", () =>
                {
                    bill.isRandomColor = true;
                    bill.chosenColor = RecolorBill.RandomColor();
                })
            };

            var favorites = BuildFavoriteOptions(bill);
            if (favorites.Count > 0)
                options.Add(new FloatSubMenu("Favorite", favorites));

            if (!Find.IdeoManager.classicMode)
            {
                var ideoOptions = BuildIdeoOptions(bill);
                if (ideoOptions.Count > 0)
                    options.Add(new FloatSubMenu("Ideoligion", ideoOptions));
            }

            var savedColors = CraftWithColorCompat.GetSavedColors();
            if (savedColors is { Count: > 0 })
                options.Add(new FloatSubMenu("Saved Colors", BuildSavedColorOptions(bill, savedColors)));

            Find.WindowStack.Add(new FloatMenu(options));
        }

        private static FloatMenuOption ColorOption(RecolorBill bill, string label, Color color) =>
            new(label, () =>
            {
                bill.isRandomColor = false;
                bill.chosenColor = color;
            }, BaseContent.WhiteTex, color);

        private static List<FloatMenuOption> BuildFavoriteOptions(RecolorBill bill)
        {
            var list = new List<FloatMenuOption>();
            var map = Find.CurrentMap;
            if (map == null) return list;

            foreach (var pawn in map.mapPawns.FreeColonists)
            {
                var favorite = pawn.story?.favoriteColor;
                if (favorite != null) list.Add(ColorOption(bill, pawn.LabelShort, favorite.color));
            }
            return list;
        }

        private static List<FloatMenuOption> BuildIdeoOptions(RecolorBill bill)
        {
            var list = new List<FloatMenuOption>();
            foreach (var ideo in Find.IdeoManager.IdeosInViewOrder)
                list.Add(ColorOption(bill, ideo.name, ideo.ApparelColor));
            return list;
        }

        private static List<FloatMenuOption> BuildSavedColorOptions(RecolorBill bill, List<Color> savedColors)
        {
            var list = new List<FloatMenuOption>(savedColors.Count);
            for (var i = 0; i < savedColors.Count; i++)
                list.Add(ColorOption(bill, " ", savedColors[i]));
            return list;
        }
    }
}
