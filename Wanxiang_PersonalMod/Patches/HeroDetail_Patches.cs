using HarmonyLib;
using System;
using System.Management.Instrumentation;
using TMPro;
using UnityEngine.UI;

namespace Wanxiang_PersonalMod.Patches
{
    [HarmonyPatch]
    internal class HeroDetail_Patches
    {
        [HarmonyPatch(typeof(HeroDetail), "Init")]
        [HarmonyPostfix]
        public static void DetailPatch(HeroDetail __instance, string heroId)
        {
            if (!Utils.Helpers.IsHeavenlyDemon())
            {
                return;
            }
            ExHero dataById = ExDataFactory<ExHero>.Instance.GetDataById(heroId);
            if (dataById == null)
            {
                return;
            }
            if (!dataById.IsPlayer)
            {
                return;
            }
            if (!Mod.config.ChangeTitle)
            {
                return;
            }
            dataById.CardName = Utils.Helpers.Title;
            dataById.Title = Utils.Helpers.Title;
            dataById.CardNameFinal = Utils.Helpers.Title;
            dataById.TitleFinal = Utils.Helpers.Title;
            __instance.Title.text = Utils.Helpers.Title;
            __instance.CardName.text = Utils.Helpers.Title;
        }

        [HarmonyPatch(typeof(BattleMenu), "Awake")]
        [HarmonyPostfix]
        public static void BattleName(BattleMenu __instance)
        {
            if (!Utils.Helpers.IsHeavenlyDemon())
            {
                return;
            }
            if (!Mod.config.ChangeTitle)
            {
                return;
            }
            Player player = GameManager.Instance.Player;
            __instance.HeroName.text = player.Name;
        }
    }
}