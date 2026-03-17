using HarmonyLib;
using System;

namespace Wanxiang_PersonalMod.Patches
{
    [HarmonyPatch]
    internal class HeroUnit_Patches
    {
        [HarmonyPatch(typeof(HeroUnit), "OnNewTurn")]
        [HarmonyPostfix]
        public static void NewTurn(HeroUnit __instance)
        {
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
            int times = UnityEngine.Random.Range(1, 4);
            Utils.Helpers.SetRandomFlags(__instance, times);
        }
    }
}