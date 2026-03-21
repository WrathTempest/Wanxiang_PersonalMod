using HarmonyLib;
using System;
using System.Management.Instrumentation;
using TMPro;
using UnityEngine.UI;

namespace Wanxiang_PersonalMod.Patches
{
    [HarmonyPatch]
    internal class Dialog_Patches
    {
        [HarmonyPatch(typeof(DialogMenu), "Init", new Type[] { typeof(string), typeof(string) })]
        [HarmonyPostfix]
        public static void Dialog_Images(DialogMenu __instance, string dialogId)
        {
            //Player player = GameManager.Instance.Player;
            if (!Utils.Helpers.IsHeavenlyDemon())
            {
                return;
            }
            ExEventDialog dataById = ExDataFactory<ExEventDialog>.Instance.GetDataById(dialogId);
            if (dataById == null)
            {
                return;
            }
            if (dataById.NameFinal.Contains("主角") || dataById.NameFinal.Contains("Main") || dataById.NameFinal.Contains("Character"))
            {
                string text = string.Empty;
                string portraitId = GameManager.Instance.Player.PortraitId;
                ExPlayerPortrait dataById3 = ExDataFactory<ExPlayerPortrait>.Instance.GetDataById(portraitId);
                if (dataById3 != null)
                {
                    text = dataById3.ImagePath;
                }
                Image heroImg = Utils.Helpers.GetPrivateField<Image>(__instance, "heroImg");
                heroImg.sprite = GameTools.LoadHeroImage(text);
                if (Mod.config.ChangeTitle)
                {
                    TextMeshProUGUI titleText = Utils.Helpers.GetPrivateField<TextMeshProUGUI>(__instance, "titleText");
                    titleText.gameObject.SetActive(true);
                    titleText.text = Utils.Helpers.Title;
                }                
                TextMeshProUGUI nameText = Utils.Helpers.GetPrivateField<TextMeshProUGUI>(__instance, "nameText");            
                nameText.text = GameManager.Instance.Player.Name;
            }
        }
    }
}