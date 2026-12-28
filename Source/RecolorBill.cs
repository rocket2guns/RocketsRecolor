using RimWorld;
using UnityEngine;
using Verse;

namespace RecolorClothing
{
    public class RecolorBill : Bill_Production
    {
        public Color chosenColor = Color.white;
        public bool isRandomColor;

        public RecolorBill() { }

        public RecolorBill(RecipeDef recipe) : base(recipe, null) { }

        public static Color RandomColor() => Random.ColorHSV(0f, 1f, 0.3f, 1f, 0.3f, 1f);

        /// <summary>A random bill rolls a new colour for every item it completes.</summary>
        public Color GetColorForIteration()
        {
            if (isRandomColor) chosenColor = RandomColor();
            return chosenColor;
        }

        public override bool IsFixedOrAllowedIngredient(Thing thing)
        {
            if (!base.IsFixedOrAllowedIngredient(thing)) return false;
            if (isRandomColor || thing is not Apparel) return true;

            var comp = thing.TryGetComp<CompColorable>();
            return comp is not { Active: true } || !comp.Color.IndistinguishableFrom(chosenColor);
        }

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref chosenColor, "chosenColor", Color.white);
            Scribe_Values.Look(ref isRandomColor, "isRandomColor", false);
        }

        public override Bill Clone()
        {
            var clone = (RecolorBill)base.Clone();
            clone.chosenColor = chosenColor;
            clone.isRandomColor = isRandomColor;
            return clone;
        }
    }
}
