using HarmonyLib;
using System;
using System.Management.Instrumentation;
using TMPro;
using UnityEngine.UI;

namespace Wanxiang_PersonalMod.Patches
{
    [HarmonyPatch]
    internal class Puzzle_Patches
    {
        [HarmonyPatch(typeof(ReadPuzzlesManager), "IsPuzzleRead")]
        [HarmonyPostfix]
        public static void ReadPuzzle(ReadPuzzlesManager __instance, ref bool __result)
        {
            if (!Mod.config.RevealPuzzle)
            {
                return;
            }
            __result = true;
        }
    }
}