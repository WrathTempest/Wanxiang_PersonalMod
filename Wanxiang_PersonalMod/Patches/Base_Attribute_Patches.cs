using HarmonyLib;
using System;

namespace Wanxiang_PersonalMod.Patches
{
    [HarmonyPatch]
    internal class Base_Attribute_Patches
    {
        [HarmonyPatch(typeof(BaseAttribute), "AddValue")]
        [HarmonyPrefix]
        public static void AddAttributes(BaseAttribute __instance, string id, ref int value)
        {
            Player player = GameManager.Instance.Player;
            if (GameManager.Instance.Player == null)
            {
                return;
            }
            if (!Utils.Helpers.IsHeavenlyDemon())
            {
                return;
            }
            if (!Mod.config.GainMultiply)
            {
                return;
            }
            if (Utils.Helpers.IsBaseAttribute(id))
            {
                value *= 2; //double base attribute stat gain
            }
            if (Utils.Helpers.IsSkillAttribute(id))
            {
                value *= 2; //double skill attribute stat gain
            }

            /*
            Main.Log.LogError("Printing All Attributes and their Keys");
            foreach (var kv in __instance.AttributesById)
            {
                ExProperty dataById = ExDataFactory<ExProperty>.Instance.GetDataById(kv.Key);
                Main.Log.LogInfo($"Attribute Key: {kv.Key}, Value: {kv.Value}, Name: {dataById.NameFinal}");
            }
            */
            
            
        }
    }
}