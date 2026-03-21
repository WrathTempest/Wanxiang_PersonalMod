using HarmonyLib;
using System;
using System.Management.Instrumentation;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Wanxiang_PersonalMod.Patches
{
    [HarmonyPatch]
    internal class GameTools_Patches
    {
        [HarmonyPatch(typeof(GameTools), "LoadCardImage")]
        [HarmonyPostfix]
        public static void LoadCard_Patch(GameTools __instance, ExHero exHero, Sprite __result)
        {
            //Player player = GameManager.Instance.Player;
            if (!Utils.Helpers.IsHeavenlyDemon())
            {
                return;
            }
            if (!exHero.IsPlayer)
            {
                return;
            }
            //Utils.Helpers.DumpSprite(__result, exHero.Name);

        }
    }
}