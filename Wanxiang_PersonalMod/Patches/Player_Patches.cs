using HarmonyLib;
using System;

namespace Wanxiang_PersonalMod.Patches
{
    [HarmonyPatch]
    internal class Player_Patches
    {
        [HarmonyPatch(typeof(Player), "ResetActionCount")]
        [HarmonyPostfix]
        public static void NewTurn(Player __instance)
        {
            if (!Utils.Helpers.IsHeavenlyDemon())
            {
                return;
            }
            BaseAttribute attribute = __instance.BaseAttribute;
            //increase base attributes by 1% each month
            Utils.Helpers.AddBaseAttributes(attribute, 0.01);
            //increase skill value by 10 each month
            Utils.Helpers.AddSkillAttributes(attribute, 10);

        }

        [HarmonyPatch(typeof(Player), "InitDifficulty")]
        [HarmonyPostfix]
        public static void NewGame(Player __instance)
        {
            if (!Utils.Helpers.IsHeavenlyDemonInit())
            {
                return;
            }
            BaseAttribute attribute = __instance.BaseAttribute;
            ExHero hero = ExDataFactory<ExHero>.Instance.GetDataById(__instance.GetHeroId());
            hero.CardName = Utils.Helpers.Title;
            hero.CardNameFinal = Utils.Helpers.Title;
            //Add percent increases
            attribute.AddValue(((int)Utils.Helpers.PercentAttributes.HP).ToString(), 200);
            attribute.AddValue(((int)Utils.Helpers.PercentAttributes.Damage).ToString(), 100);
            foreach (string id in Utils.Helpers.GetCustomSkills())
            {
                __instance.AddSkill(id, 1);
            }
            

        }
    }
}