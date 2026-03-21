using HarmonyLib;
using System;
using UnityEngine;

namespace Wanxiang_PersonalMod.Patches
{
    [HarmonyPatch]
    internal class HeroCard_Patches
    {
        [HarmonyPatch(typeof(HeroCard), "SwitchSkillPage")]
        [HarmonyPostfix]
        public static void SkillSwitch(HeroCard __instance)
        {
            if(__instance.Id == null) return;
            ExHero data = ExDataFactory<ExHero>.Instance.GetDataById(__instance.Id);
            if (data == null)
            {
                return;
            }
            if (!data.IsPlayer)
            {
                return;
            }
            if (!Utils.Helpers.IsHeavenlyDemon())
            {
                return;
            }
            HeroUnit heroUnit = BattleManager.Instance.GetHeroUnit(__instance.Id);
            if (heroUnit == null)
            {
                return;
            }

            Utils.CustomSkills.UpdatePlayerSkills(heroUnit);
            Utils.Helpers.Call(__instance, "UpdateSkillPage");
            __instance.UpdateAllSkillEnable();

        }
    }
}