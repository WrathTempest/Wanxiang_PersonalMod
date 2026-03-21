using HarmonyLib;
using System.Reflection;
using UnityEngine;
using UnityEngine.Windows;
using Wanxiang_PersonalMod.Config;

namespace Wanxiang_PersonalMod
{

    public class Mod : ModBehaviour
    {
        private const string PluginName = "Wanxiang_PersonalMod";
        private const string VersionString = "1.0.0";
        public static readonly string pluginDir = System.IO.Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
        public static ModConfig config;
        private void Awake()
        {
            Debug.LogWarning($"PluginName: {PluginName}, VersionString: {VersionString} is loading...");
            Utils.Helpers.CustomSprites = Utils.Helpers.LoadReplacementSprites();
            config = ConfigParser.Load();
            Debug.LogWarning($"PluginName: {PluginName}, VersionString: {VersionString} is loaded.");
        }

        private void Update()
        {
            if (UnityEngine.Input.GetKeyDown(KeyCode.LeftShift))
            {
                Utils.CustomSkills.Switch = !Utils.CustomSkills.Switch;
                Debug.LogWarning($"Custom Skill Switch Toggled!: {Utils.CustomSkills.Switch}");
            }
        }

       
    }
}
