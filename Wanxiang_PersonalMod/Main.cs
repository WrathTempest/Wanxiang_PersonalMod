using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;
using UnityEngine.Windows;

namespace Wanxiang_PersonalMod
{
    // TODO Review this file and update to your own requirements.

    [BepInPlugin(MyGUID, PluginName, VersionString)]
    public class Main : BaseUnityPlugin
    {
        private const string MyGUID = "com.Taba.Wanxiang_PersonalMod";
        private const string PluginName = "Wanxiang_PersonalMod";
        private const string VersionString = "1.0.0";

        private static readonly Harmony Harmony = new Harmony(MyGUID);
        public static ManualLogSource Log = new ManualLogSource(PluginName);

        /// <summary>
        /// Initialise the configuration settings and patch methods
        /// </summary>
        private void Awake()
        {
           
            Logger.LogInfo($"PluginName: {PluginName}, VersionString: {VersionString} is loading...");
            Harmony.PatchAll();
            Utils.Helpers.CustomSprites = Utils.Helpers.LoadReplacementSprites();
            Logger.LogInfo($"PluginName: {PluginName}, VersionString: {VersionString} is loaded.");
            Log = Logger;
        }

        private void Update()
        {
            if (UnityEngine.Input.GetKeyDown(KeyCode.LeftShift))
            {
                Utils.CustomSkills.Switch = !Utils.CustomSkills.Switch;
                Logger.LogInfo($"Custom Skill Switch Toggled!: {Utils.CustomSkills.Switch}");
            }
        }

       
    }
}
