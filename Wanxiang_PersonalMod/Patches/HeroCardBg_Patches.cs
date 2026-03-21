using HarmonyLib;
using System;
using UnityEngine;
using UnityEngine.UI;

namespace Wanxiang_PersonalMod.Patches
{
    [HarmonyPatch]
    internal class HeroCardBg_Patches
    {
        [HarmonyPatch(typeof(HeroCardItem), "Init")]
        [HarmonyPostfix]
        public static void InBattleBackgroung(HeroCardItem __instance, string id)
        {
            ExHero data = ExDataFactory<ExHero>.Instance.GetDataById(id);
            if (data == null)
            {
                return;
            }
            if (!data.IsPlayer)
            {
                return;
            }
            if (!Utils.Helpers.IsHeavenlyDemon())
            {
                return;
            }
            ReplaceBg(__instance.BgImg);
        }

        [HarmonyPatch(typeof(HeroItem), "UpdateHero")]
        [HarmonyPostfix]
        public static void InBattleBackgroung(HeroItem __instance)
        {
            ExHero data = ExDataFactory<ExHero>.Instance.GetDataById(__instance.GetSkinId());
            if (data == null)
            {
                return;
            }
            if (!data.IsPlayer)
            {
                return;
            }
            if (!Utils.Helpers.IsHeavenlyDemon())
            {
                return;
            }
            ReplaceBg(__instance.BgImg);
        }

        [HarmonyPatch(typeof(HeroCard), "InitHeroInfo")]
        [HarmonyPostfix]
        public static void InBattleBackgroung(HeroCard __instance, ExHero exHero)
        {
            ExHero data = ExDataFactory<ExHero>.Instance.GetDataById(__instance.Id);
            if (data == null)
            {
                return;
            }
            if (!data.IsPlayer)
            {
                return;
            }
            if (!Utils.Helpers.IsHeavenlyDemon())
            {
                return;
            }
            ReplaceBg(__instance.BgImg);
            if (!Mod.config.ChangeTitle)
            {
                return;
            }
            exHero.CardName = Utils.Helpers.Title;
            exHero.Title = Utils.Helpers.Title;
            exHero.CardNameFinal = Utils.Helpers.Title;
            exHero.TitleFinal = Utils.Helpers.Title;
        }

        public static void ReplaceBg(Image image)
        {
            if (Utils.Helpers.CustomSprites.TryGetValue("hero_rarity", out Sprite sprite))
            {
                image.sprite = sprite;
            }
        }
    }
}