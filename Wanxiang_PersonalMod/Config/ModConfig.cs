using HarmonyLib;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using UnityEngine;
using UnityEngine.Windows;
using static Wanxiang_PersonalMod.Utils.Helpers;

namespace Wanxiang_PersonalMod.Config
{
    public class ModConfig
    {
        [ConfigEntry("General", "Reveals all puzzle answers.")]
        public bool RevealPuzzle = true;

        [ConfigEntry("HD-General", "Changes the player title to Heavenly Demon.")]
        public bool ChangeTitle = false;

        [ConfigEntry("HD-General", "Adds all tier 4 skills at new game start.")]
        public bool AddSkills = false;

        [ConfigEntry("HD-Stats", "Enables passive base stat growth.")]
        public bool BaseGrowth = false;

        [ConfigEntry("HD-Stats", "Enables passive skill attribute growth (5 per month).")]
        public bool SkillGrowth = false;

        [ConfigEntry("HD-Stats", "Doubles gain of base and skill attributes.")]
        public bool GainMultiply = false;

        [ConfigEntry("HD-Battle", "Shows the player's full portrait.")]
        public bool BattlePortrait = false;

        [ConfigEntry("HD-Battle", "Removes the once per turn cast limit.")]
        public bool RemoveCastLimit = false;

        [ConfigEntry("HD-Battle", "Sets max AP cost to 1.")]
        public bool LimitAPCost = false;

        [ConfigEntry("HD-Battle", "Immune to debuffs.")]
        public bool DebuffImmunity = false;

        [ConfigEntry("HD-Battle", "Randomly sets Combo/Crit/Strength.")]
        public bool SetFlags = false;

        [ConfigEntry("HD-Skills", "Comma-separated skill IDs.")]
        public List<string> SecondSkillSet = new List<string>();

        [ConfigEntry("HD-Skills", "Passive skill IDs.")]
        public List<string> PassiveSkills = new List<string>();

    }
}
