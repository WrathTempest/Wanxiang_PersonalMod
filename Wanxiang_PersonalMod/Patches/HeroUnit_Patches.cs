using HarmonyLib;
using System;

namespace Wanxiang_PersonalMod.Patches
{
    [HarmonyPatch]
    internal class HeroUnit_Patches
    {
        [HarmonyPatch(typeof(HeroUnit), MethodType.Constructor, new Type[] {typeof(string), typeof(int)})]
        [HarmonyPostfix]
        public static void NewHeroUnit(HeroUnit __instance, string heroId)
        {
            if (heroId == null) return;
            ExHero dataById = ExDataFactory<ExHero>.Instance.GetDataById(heroId);

            if (dataById == null) return;
            if (!dataById.IsPlayer) return;
            if (!Utils.Helpers.IsHeavenlyDemon()) return;
            Utils.CustomSkills.UpdatePlayerSkills(__instance);
        }

        [HarmonyPatch(typeof(HeroUnit), "OnNewTurn")]
        [HarmonyPostfix]
        public static void NewTurn(HeroUnit __instance)
        {
            if (__instance.heroId == null) return;
            ExHero data = ExDataFactory<ExHero>.Instance.GetDataById(__instance.heroId);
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
            if (!Mod.config.SetFlags)
            {
                return;
            }
            int roll = UnityEngine.Random.Range(0, 100);
            int times;
            if (roll < 60)        
                times = 1;
            else if (roll < 90)   
                times = 2;
            else                 
                times = 3;
            Utils.Helpers.SetRandomFlags(__instance, times);
            //Main.Log.LogInfo($"New Turn! Random Number: {times}, Current Flags:" +
                //$"IsCrit: {__instance.IsCritical}, IsCombo: {__instance.IsCombo}, IsStrength: {__instance.IsStrength}");

        }
    }
}