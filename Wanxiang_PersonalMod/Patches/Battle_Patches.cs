using HarmonyLib;
using System;

namespace Wanxiang_PersonalMod.Patches
{
    [HarmonyPatch]
    internal class Battle_Patches
    {

        [HarmonyPatch(typeof(SkillButton), "OnClick")]
        [HarmonyPrefix]
        public static bool OnClick_Patch(SkillButton __instance)
        {
            Player player = GameManager.Instance.Player;
            string heroId = Utils.Helpers.GetPrivateField<string>(__instance, "heroId");
            HeroUnit heroUnit = BattleManager.Instance.GetHeroUnit(heroId);
            if (heroUnit == null)
            {
                return true;
            }
            if (player.GetHeroId() != heroId)
            {
                return true;
            }
            if (!Utils.Helpers.IsHeavenlyDemon())
            {
                return true;
            }
            bool isCanUse = Utils.Helpers.GetPrivateField<bool>(__instance, "isCanUse"); 
            if (!isCanUse)
            {
                return true;
            }
            int turnCount = BattleManager.Instance.TurnCount;        
            HeroSkillUnit heroSkillUnit = BattleManager.Instance.GetHeroSkillUnit(heroId, __instance.SkillId);
            int apCost = heroSkillUnit.GetApCost();
            if (BattleManager.Instance.HeroObj.Assists.Count >= 8)
            {
                ExSkill dataById = ExDataFactory<ExSkill>.Instance.GetDataById(heroSkillUnit.SkillId);
                if ((dataById != null && dataById.LogicType == 5) || dataById.ExtraLogicType == 5)
                {
                    MenuManager.ShowDictTips(93, Array.Empty<object>());
                    return true;
                }
            }
            if (BattleManager.Instance.CostAp(apCost))
            {
                if (heroUnit.isStun)
                {
                    return true;
                }
                //heroUnit.HasActed = true;
                //MenuEventSystem.Instance.Invoke<bool>(MenuEvent.BattleMenu_SetBlocker, true);
                BattleManager.Instance.UseSkill(heroId, __instance.SkillId);
                heroSkillUnit.Use(turnCount);
                __instance.UpdateApCost(heroSkillUnit);
                __instance.UpdateUseEnable();
            }
            return false;
        }

        [HarmonyPatch(typeof(SkillButton), "CheckCanUse")]
        [HarmonyPostfix]
        public static void CanUse_Patch(SkillButton __instance, ref bool __result)
        {
            Player player = GameManager.Instance.Player;
            string heroId = Utils.Helpers.GetPrivateField<string>(__instance, "heroId");
            HeroUnit heroUnit = BattleManager.Instance.GetHeroUnit(heroId);
            if (player == null || heroId == null)
            {
                return;
            }
            if (player.GetHeroId() != heroId)
            {
                return;
            }
            //Main.Log.LogInfo($"Current CanUse: {__result}, Unit: {heroUnit.heroId}");
            if (heroUnit.HasActed)
            {
                return;
            }
            if (__result)
            {
                return;
            }
            HeroSkillUnit heroSkillUnit = BattleManager.Instance.GetHeroSkillUnit(heroId, __instance.SkillId);
            if (heroSkillUnit == null)
            {
                return;
            }
            if (BattleManager.Instance.CurrentAp < heroSkillUnit.GetApCost())
            {
                return;
            }
            if (!Utils.Helpers.IsHeavenlyDemon())
            {
                return;
            }
            __result = true;
            //Main.Log.LogInfo($"Successfully set Can Use to True!");
        }
    }
}