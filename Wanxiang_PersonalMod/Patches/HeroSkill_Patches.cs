using HarmonyLib;
using System;

namespace Wanxiang_PersonalMod.Patches
{
    [HarmonyPatch]
    internal class HeroSkill_Patches
    {
        [HarmonyPatch(typeof(HeroSkillUnit), "GetApCost")]
        [HarmonyPostfix]
        public static void ApCost(HeroSkillUnit __instance, ref int __result)
        {
            Player player = GameManager.Instance.Player;
            if (__instance.HeroId != player.GetHeroId())
            {
                return;
            }
            if (!Utils.Helpers.IsHeavenlyDemon())
            {
                return;
            }
            if (!Mod.config.LimitAPCost)
            {
                return;
            }
            //All skills cost 1 AP or Less
            __result = Math.Min(__result, 1);
        }
    }
}