using HarmonyLib;
using System;

namespace Wanxiang_PersonalMod.Patches
{
    [HarmonyPatch]
    internal class Hero_Obj_Patches
    {
        [HarmonyPatch(typeof(HeroObj), "Init")]
        [HarmonyPostfix]
        public static void ApCost(HeroObj __instance)
        {
            //Main.Log.LogInfo("Successfully Set Debuff Resistance!");
            if (!Mod.config.DebuffImmunity)
            {
                return;
            }
            if (!Utils.Helpers.IsHeavenlyDemon())
            {
                return;
            }
            __instance.DebuffResist = 1f;
        }
    }
}