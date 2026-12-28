using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using UnityEngine;
using Verse;

namespace RecolorClothing
{
    /// <summary>Soft dependency: when Craft With Color is active its saved palette is shared, as the live list.</summary>
    public static class CraftWithColorCompat
    {
        private const string PackageId = "kathanon.craftwithcolor";

        private static bool checkedAvailability;
        private static bool isAvailable;
        private static PropertyInfo savedColorsProp;

        public static bool IsAvailable
        {
            get
            {
                if (checkedAvailability) return isAvailable;
                checkedAvailability = true;
                return isAvailable = DetectMod();
            }
        }

        private static bool IsActive()
        {
            foreach (var mod in ModLister.AllInstalledMods)
                if (mod.Active && mod.PackageIdNonUnique == PackageId) return true;
            return false;
        }

        private static bool DetectMod()
        {
            try
            {
                if (!IsActive()) return false;

                var stateType = AccessTools.TypeByName("CraftWithColor.State");
                if (stateType == null) return false;

                savedColorsProp = AccessTools.Property(stateType, "SavedColors");
                if (savedColorsProp == null) return false;

                Log.Message("[RecolorClothing] Craft With Color detected. Shared saved colors enabled.");
                return true;
            }
            catch (Exception e)
            {
                WarnDetectFailed(e.Message);
                return false;
            }
        }

        private static void WarnDetectFailed(string reason)
        {
            var sb = new SpanBuilder(stackalloc char[CharBuffer._1024]);
            sb.Append("[RecolorClothing] Failed to detect Craft With Color: ");
            sb.Append(reason);
            Log.Warning(sb.ToString());
        }

        public static List<Color> GetSavedColors()
        {
            if (!IsAvailable) return null;
            try
            {
                return savedColorsProp.GetValue(null) as List<Color>;
            }
            catch
            {
                return null;
            }
        }
    }
}
