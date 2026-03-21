using HarmonyLib;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Assertions;

namespace Wanxiang_PersonalMod.Patches
{
    [HarmonyPatch]
    internal class Battle_Patches
    {
        private static readonly float centerX = 7.0f;
        private static readonly float spacing = 2.5f;
        public static void LoadPlayerImage(BattleManager __instance)
        {
            UnityEngine.Object @object = GameTools.LoadMonster("Roles/MonsterAnimObj");
            GameObject gameObject = UnityEngine.Object.Instantiate(@object) as GameObject;
            gameObject.transform.SetParent(__instance.MonsterRoot);
            gameObject.transform.localPosition = new Vector3(centerX, 1.5f, 0f);
            gameObject.transform.localScale = new Vector3(1f, 1f, 1f);
            SpriteRenderer componentInChildren = gameObject.GetComponentInChildren<SpriteRenderer>();
            Player player = GameManager.Instance.Player;
            String portrait = player.GetHeroId();
            //Main.Log.LogInfo($"In InitBattle Patch!");
            if (componentInChildren != null)
            {
                //Main.Log.LogInfo($"Loading Player Image...");
                componentInChildren.sprite = GameTools.LoadMonsterImg(portrait);
            }
        }

        [HarmonyPatch(typeof(BattleManager), "InitBattle")]
        [HarmonyPrefix]
        public static bool Init_Battle(BattleManager __instance, string battleId)
        {
            if (!Mod.config.BattlePortrait) return true;
            if (!Utils.Helpers.IsHeavenlyDemon()) return true;
            GameDataMananger.Instance.ClearBattleMsg();
            __instance.battleId = battleId;
            ExBattle dataById = ExDataFactory<ExBattle>.Instance.GetDataById(battleId);
            if (dataById != null)
            {
                string monsterId = dataById.MonsterId;
                ExMonster dataById2 = ExDataFactory<ExMonster>.Instance.GetDataById(monsterId);
                if (dataById2 != null)
                {
                    int count = Utils.Helpers.GetValidStringCount(dataById2.ImageIdList);
                    for (int i = 0; i < dataById2.ImageIdList.Count; i++)
                    {
                        string text = dataById2.ImageIdList[i];
                        if (GameTools.CheckExStringValid(text))
                        {
                            
                            float x = -centerX + (i - (count - 1) / 2f) * spacing;

                            float y = dataById2.PosYList[i];
                            float x2 = dataById2.ScaleXList[i];
                            float y2 = dataById2.ScaleXList[i];
                            x2 = x2 * (1 - 0.08f * (count - 1));
                            y2 = x2;
                            UnityEngine.Object @object = GameTools.LoadMonster("Roles/MonsterAnimObj");
                            if (@object != null)
                            {
                                GameObject gameObject = UnityEngine.Object.Instantiate(@object) as GameObject;
                                if (gameObject != null)
                                {
                                    gameObject.transform.SetParent(__instance.MonsterRoot);
                                    gameObject.transform.localPosition = new Vector3(x, y, 0f);
                                    gameObject.transform.localScale = new Vector3(x2, y2, 1f);
                                    SpriteRenderer componentInChildren = gameObject.GetComponentInChildren<SpriteRenderer>();
                                    if (componentInChildren != null)
                                    {
                                        componentInChildren.sprite = GameTools.LoadMonsterImg(text);
                                    }
                                }
                            }
                        }
                    }
                    LoadPlayerImage(__instance);
                }
                __instance.MonsterObj.Init(monsterId);
                __instance.HeroObj.Init(battleId);
                __instance.Background.sprite = GameTools.LoadSceneImg(dataById.SceneImg);
                __instance.Background.transform.localScale = Vector3.one * 1.875f;
                AudioManager.Instance.PlayMusic(dataById.BgmId);
            }
            else
            {
                Debug.LogError("empty battle id" + battleId);
            }
            int apMax = Utils.Helpers.GetPrivateProperty<Player>(__instance, "Player").ApMax;
            Utils.Helpers.SetPrivateField<int>(__instance, "apMax", apMax);
            MenuManager.Instance.ShowMenu("BattleMenu", MenuManager.MenuType.MainMenu, false, null, Array.Empty<object>());
            __instance.CurrentAp = 0;
            return false;
                
        }

        [HarmonyPatch(typeof(CharacterObj), "UseAssistSkill")]
        [HarmonyPrefix]
        public static bool AssistSkill_Patch(CharacterObj __instance, string characterId, CharacterObj target, float rate, List<string> effectIdList, List<string> logicValueList, string assists, Action onSkillFinish)
        {
            Player player = GameManager.Instance.Player;
            if (characterId != player.GetHeroId()) return true;
            if (!Utils.Helpers.IsHeavenlyDemon()) return true;
            int currentTurn = Utils.Helpers.GetPrivateField<int>(__instance, "currentTurn");
            foreach (string effectId in effectIdList)
            {
                if (!target.isDead)
                {
                    EffectManager.Instance.AddEffect(effectId, target.gameObject, __instance.gameObject, null);
                }
            }
            if (GameTools.IsHit(rate))
            {
                string id = logicValueList[0];        
                if (id == "69420")
                {
                    List<string> stringArrayFromString = GameTools.GetStringArrayFromString(assists);
                    foreach (string assist in stringArrayFromString)
                    {
                        target.AddAssist(assist, characterId, currentTurn);
                    }
                    __instance.ExecuteWithDelay(onSkillFinish, (float)(GameTools.IsHit(rate) ? 1 : 0));
                    return false;
                }
            }
            return true;
        }

        [HarmonyPatch(typeof(SkillButton), "OnClick")]
        [HarmonyPrefix]
        public static bool OnClick_Patch(SkillButton __instance)
        {
            if (!Mod.config.RemoveCastLimit)
            {
                return true;
            }
            Player player = GameManager.Instance.Player;
            string heroId = Utils.Helpers.GetPrivateField<string>(__instance, "heroId");
            if (heroId == null) return true;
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
            /*
            Player player = GameManager.Instance.Player;
            string heroId = Utils.Helpers.GetPrivateField<string>(__instance, "heroId");
            if (heroId == null) return;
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
            */
            //Main.Log.LogInfo($"Successfully set Can Use to True!");
        }
    }
}