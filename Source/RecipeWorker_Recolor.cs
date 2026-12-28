using System.Collections.Generic;
using RimWorld;
using Verse;
using Verse.AI;

namespace RecolorClothing
{
    public class RecipeWorker_Recolor : RecipeWorker
    {
        public override void ConsumeIngredient(Thing ingredient, RecipeDef recipe, Map map)
        {
            if (ingredient.def != ThingDefOf.Dye) return;
            ingredient.Destroy();
        }

        public override void Notify_IterationCompleted(Pawn billDoer, List<Thing> ingredients)
        {
            var recolorBill = FindRecolorBill(billDoer);
            if (recolorBill is null)
            {
                Log.Error("[RecolorClothing] Could not find RecolorBill. Color not applied.");
                return;
            }

            var color = recolorBill.GetColorForIteration();
            for (var i = 0; i < ingredients.Count; i++)
            {
                var item = ingredients[i];
                if (item == null || item.Destroyed || item.def == ThingDefOf.Dye) continue;

                var comp = item.TryGetComp<CompColorable>();
                if (comp != null)
                {
                    comp.SetColor(color);
                    continue;
                }

                WarnNotColorable(item.def.defName);
            }
        }

        private static void WarnNotColorable(string defName)
        {
            var sb = new SpanBuilder(stackalloc char[CharBuffer._256]);
            sb.Append("[RecolorClothing] ");
            sb.Append(defName);
            sb.Append(" has no CompColorable.");
            Log.Warning(sb.ToString());
        }

        private static RecolorBill FindRecolorBill(Pawn billDoer)
        {
            var job = billDoer?.CurJob;
            if (job is null) return null;

            var jobBill = job.bill;
            if (jobBill is RecolorBill direct) return direct;

            return FirstRecolorBill(jobBill?.billStack)
                ?? FirstRecolorBill((job.GetTarget(TargetIndex.A).Thing as IBillGiver)?.BillStack);
        }

        private static RecolorBill FirstRecolorBill(BillStack stack)
        {
            if (stack == null) return null;
            var bills = stack.Bills;
            for (var i = 0; i < bills.Count; i++)
                if (bills[i] is RecolorBill bill) return bill;
            return null;
        }
    }
}
