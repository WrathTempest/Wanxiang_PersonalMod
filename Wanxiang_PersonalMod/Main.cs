//using BepInEx;
//using BepInEx.Configuration;
//using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;
using UnityEngine.Windows;

namespace Wanxiang_PersonalMod
{
    // TODO Review this file and update to your own requirements.

    //[BepInPlugin(MyGUID, PluginName, VersionString)]
    public class Main : HarmonyPatchBase
    {
        private const string MyGUID = "com.Taba.Wanxiang_PersonalMod";

        //private static readonly Harmony Harmony = new Harmony(MyGUID);
        protected override string HarmonyId => MyGUID;
    }
}
