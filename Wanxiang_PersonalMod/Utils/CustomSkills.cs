using HarmonyLib;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using UnityEngine;
using UnityEngine.Windows;
using static Wanxiang_PersonalMod.Utils.Helpers;

namespace Wanxiang_PersonalMod.Utils
{
    /// <summary>
    /// Static utilities class for common functions and properties to be used within your mod code
    /// </summary>
    internal static class CustomSkills
    {

        public static List<string> SkillSet = new List<string>()
        {
            "170",
            "180",
            "1000320",
            "1820"
        };

        public static List<string> PassiveSkills = new List<string>()
        {
            "101610",
            "1570",
            "3260",
            "69420"
        };
        public static bool Switch;


        public static void UpdatePlayerSkills(HeroUnit __instance)
        {
            if (Switch)
            {
                ChangePlayerSkills(__instance);
            }
            else
            {
                RestorePlayerSkills(__instance);
            }
        }

        public static List<string> AddPassiveSkills(List<string> skillset)
        {
            foreach (string skill in PassiveSkills)
            {
                skillset.Add(skill);
            }
            return skillset;
        } 
        public static void RestorePlayerSkills(HeroUnit __instance)
        {
            Player player = GameManager.Instance.Player;
            List<string> equipped = player.EquipSkillKeys;
            List<string> playerSkills = new List<string>();
            if (player == null) return;
            __instance.skills.Clear();
            for (int i = 0; i < equipped.Count; i++)
            {
                int skillCap = 2 + player.BaseAttribute.GetValue(27.ToString());
                skillCap = Math.Min(skillCap, 4);
                if (i < skillCap)
                {
                    playerSkills.Add(equipped[i]);
                }
            }
            equipped = AddPassiveSkills(playerSkills);
            foreach (string text in equipped)
            {
                if (GameTools.IsValidId(text))
                {
                    __instance.skills.Add(new HeroSkillUnit(__instance.heroId, text));
                }
            }
        }

        public static void ChangePlayerSkills(HeroUnit __instance)
        {
            Player player = GameManager.Instance.Player;
            if (player == null) return;
            List<string> playerSkills = new List<string>();
            __instance.skills.Clear();
            for (int i = 0; i < SkillSet.Count; i++)
            {
                int skillCap = 2 + player.BaseAttribute.GetValue(27.ToString());
                skillCap = Math.Max(skillCap, 4);
                if (i < skillCap)
                {
                    playerSkills.Add(SkillSet[i]);
                }
            }
            playerSkills = AddPassiveSkills(playerSkills);
            foreach (string text in playerSkills)
            {
                if (GameTools.IsValidId(text))
                {
                    __instance.skills.Add(new HeroSkillUnit(__instance.heroId, text));
                }
            }
        }

    }
}
