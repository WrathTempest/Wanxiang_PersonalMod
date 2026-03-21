using HarmonyLib;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using TMPro;
using UnityEngine;
using UnityEngine.TextCore;
using UnityEngine.Windows;

namespace Wanxiang_PersonalMod.Utils
{
    /// <summary>
    /// Static utilities class for common functions and properties to be used within your mod code
    /// </summary>
    internal static class Helpers
    {
        
        private static readonly List<string> _talents = new List<string>()
        {
            "69420"
        };
        public static readonly string Title = "<color=#ff5a00>Heavenly Demon</color>";
        public static Dictionary<string, Sprite> CustomSprites = new Dictionary<string, Sprite>();
        private static readonly System.Random _rng = new System.Random();

        public static int GetValidStringCount (List<string> list)
        {
            int count = 0;
            foreach (string s in list)
            {
                if (GameTools.CheckExStringValid(s))
                {
                    count++;
                }
            }
            return count;
        }
        public enum BaseAttributes 
        {
            Constitution = 2,
            Physique = 1,
            Internal = 3,
            Flexibility = 4,
            Comprehension = 5,
            Fortune = 6
        }

        public enum PercentAttributes
        {
            HP = 22,
            Damage = 23
        }

        public enum Skills
        {
            Entertainment = 1010,
            Taming = 1016,
            Buddhism = 1005,
            Taoism = 1006,
            Cooking = 1011,
            Divination = 1003,
            Confucianism = 1004,
            Medical = 1001,
            Poison = 1002,
            Calligraphy = 1014,
            Gambling = 1019,
            Drinking = 1007,
            Tea = 1008,
            Firearms = 1009,
            Music = 1012,
            Strategy = 1013,
            Painting = 1015,
            Apppraisal = 1017,
            Alchemy = 1020
        }

        public enum ExtraStats
        {
            SkillCapBonus = 27,
            ActionPointsBonus = 18,
            CardNumber = 15,
            ActionNumber = 0
        }

        public static List<string> NormalizeList(List<string> list, int targetCount, string fillValue = "0")
        {
            if (list == null)
                list = new List<string>();

            // Trim if too large
            if (list.Count > targetCount)
            {
                list.RemoveRange(targetCount, list.Count - targetCount);
            }
            // Add if too small
            else if (list.Count < targetCount)
            {
                int toAdd = targetCount - list.Count;
                for (int i = 0; i < toAdd; i++)
                {
                    list.Add(fillValue);
                }
            }

            return list;
        }

        public static List<string> GetCustomSkills()
        {
            List<string> skills = new List<string>();
            Dictionary<string, ExSkill> skillDict = ExDataFactory<ExSkill>.Instance.GetData();
            foreach (var data in skillDict)
            {
                ExSkill skill = data.Value;
                if (skill.Class != 4)
                {
                    continue;
                }
                if (skill.Type == 4)
                {
                    continue;
                }
                skills.Add(data.Key);
            }
            return skills;
        }

        public static void SetRandomFlags(HeroUnit __instance, int count)
        {
            // Clamp input just in case
            count = Math.Min(Math.Max(count, 0), 3);

            // Reset all first
            __instance.IsCombo = false;
            __instance.IsStrength = false;
            __instance.IsCritical = false;

            // Put setters into an array
            Action[] setters = new Action[]
            {
                () => __instance.IsCombo = true,
                () => __instance.IsStrength = true,
                () => __instance.IsCritical = true
            };

            // Shuffle (Fisher-Yates)
            for (int i = setters.Length - 1; i > 0; i--)
            {
                int j = _rng.Next(i + 1);
                (setters[i], setters[j]) = (setters[j], setters[i]);
            }

            // Activate first N
            for (int i = 0; i < count; i++)
            {
                setters[i]();
            }

            __instance.SetCombo(__instance.IsCombo);
            __instance.SetStrength(__instance.IsStrength);
            __instance.SetCritical(__instance.IsCritical);
        }

        public static bool IsHeavenlyDemonInit()
        {
            List<string> talents = GameManager.Instance.TalentsInit;
            if (talents == null)
            {
                return false;
            }
            foreach (string talent in talents)
            {
                if (_talents.Contains(talent))
                {
                    return true;
                }
            }

            return false;
        }

        public static bool IsHeavenlyDemon()
        {
            Player player = GameManager.Instance.Player;
            if (player == null)
            {
                return false;
            }
            foreach(string talent in player.TalentKeys)
            {
                if (_talents.Contains(talent))
                {
                    return true;
                }
            }

            return false;
        }

        public static bool IsSkillAttribute(string id)
        {
            if (int.TryParse(id, out int value) && Enum.IsDefined(typeof(Skills), value))
            {
                return true;
            }
            return false;
        }
        public static bool IsBaseAttribute(string id)
        {
            if (int.TryParse(id, out int value) && Enum.IsDefined(typeof(BaseAttributes), value))
            {
                return true;
            }
            return false;
        }

        public static void AddBaseAttributes(BaseAttribute __instance, int value)
        {
            foreach (BaseAttributes attribute in Enum.GetValues(typeof(BaseAttributes)))
            {
                string id = ((int)attribute).ToString();
                int num = __instance.GetValue(id);
                if (num == -65535)
                {
                    num = 0;
                }
                ExProperty dataById = ExDataFactory<ExProperty>.Instance.GetDataById(id);
                if (dataById != null)
                {
                    int num2 = num + value;
                    if (num2 > 250)
                    {
                        num2 = 250;
                    }
                    if (num2 < dataById.Min)
                    {
                        num2 = dataById.Min;
                    }
                    __instance.SetValue(id, num2);
                    if (dataById != null && dataById.IsNotify)
                    {
                        string dictionaryString = dataById.NameFinal;
                        MenuEventSystem.Instance.Invoke<string>(MenuEvent.MainMenu_AddResultMsg, dictionaryString);
                    }
                }
            }
        }
        public static void AddSkillAttributes(BaseAttribute __instance, int value)
        {
            foreach (Skills skill in Enum.GetValues(typeof(Skills)))
            {
                string id = ((int)skill).ToString();
                int num = __instance.GetValue(id);
                if (num == -65535)
                {
                    num = 0;
                }
                ExProperty dataById = ExDataFactory<ExProperty>.Instance.GetDataById(id);
                if (dataById != null)
                {
                    int num2 = num + value;
                    if (num2 > dataById.Max)
                    {
                        num2 = dataById.Max;
                    }
                    if (num2 < dataById.Min)
                    {
                        num2 = dataById.Min;
                    }
                    __instance.SetValue(id, num2);
                }
            }
        }

        public static void AddBaseAttributes(BaseAttribute __instance, double percent)
        {
            foreach (BaseAttributes attribute in Enum.GetValues(typeof(BaseAttributes)))
            {
                string id = ((int)attribute).ToString();
                int num = __instance.GetValue(id);
                if (num == -65535)
                {
                    num = 0;
                }
                ExProperty dataById = ExDataFactory<ExProperty>.Instance.GetDataById(id);
                if (dataById != null)
                {
                    int num2 = (int)Math.Ceiling((double)(num * (1 + percent)));
                    if (num2 > dataById.Max)
                    {
                        num2 = dataById.Max;
                    }
                    if (num2 < dataById.Min)
                    {
                        num2 = dataById.Min;
                    }
                    __instance.SetValue(id, num2);
                }
            }
        }

        public static T GetPrivateField<T>(object instance, string fieldName)
        {
            if (instance == null) throw new ArgumentNullException(nameof(instance));
            if (string.IsNullOrEmpty(fieldName)) throw new ArgumentNullException(nameof(fieldName));

            // Use AccessTools to get the field
            return AccessTools.FieldRefAccess<T>(instance.GetType(), fieldName)(instance);
        }
        public static void SetPrivateField<T>(object instance, string fieldName, T newValue)
        {
            if (instance == null) throw new ArgumentNullException(nameof(instance));
            if (string.IsNullOrEmpty(fieldName)) throw new ArgumentNullException(nameof(fieldName));

            Type type = instance.GetType();
            FieldInfo field = null;

            while (type != null)
            {
                field = type.GetField(fieldName,
                    BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);

                if (field != null)
                    break;

                type = type.BaseType;
            }

            if (field == null)
                throw new MissingFieldException(instance.GetType().FullName, fieldName);

            field.SetValue(instance, newValue);
        }

        public static T GetPrivateProperty<T>(object instance, string propertyName)
        {
            if (instance == null)
                throw new ArgumentNullException(nameof(instance));

            var type = instance.GetType();

            // Try property first
            var prop = type.GetProperty(
                propertyName,
                BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);

            if (prop != null)
            {
                return (T)prop.GetValue(instance, null);
            }

            // Fallback: try getter method directly (get_PropertyName)
            var getter = type.GetMethod(
                "get_" + propertyName,
                BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);

            if (getter != null)
            {
                return (T)getter.Invoke(instance, null);
            }

            throw new MissingMemberException(type.FullName, propertyName);
        }

        public static void SetPrivateProperty<T>(object instance, string propertyName, T value)
        {
            if (instance == null)
                throw new ArgumentNullException(nameof(instance));

            var type = instance.GetType();

            var prop = type.GetProperty(
                propertyName,
                BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);

            if (prop != null)
            {
                prop.SetValue(instance, value, null);
                return;
            }

            var setter = type.GetMethod(
                "set_" + propertyName,
                BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);

            if (setter != null)
            {
                setter.Invoke(instance, new object[] { value });
                return;
            }

            throw new MissingMemberException(type.FullName, propertyName);
        }

        public static string GetRealCaller(int skipFrames = 1)
        {
            var stackTrace = new StackTrace(skipFrames, true);
            foreach (var frame in stackTrace.GetFrames())
            {
                MethodBase method = frame.GetMethod();
                if (method == null) continue;

                // Skip Harmony-generated dynamic methods
                if (method.Name.Contains("DMD<")) continue;

                // Skip helper class itself
                if (method.DeclaringType == typeof(Helpers)) continue;

                return $"{method.DeclaringType.FullName}.{method.Name}";
            }

            return "UnknownCaller";
        }

        /// <summary>
        /// Logs a traced call for debugging.
        /// </summary>
        public static void LogCaller(string message = "", int skipFrames = 1)
        {
            string caller = GetRealCaller(skipFrames + 1); // +1 for hero.battleDataBehaviour.battleData method
            //Main.Log.LogInfo($"{message} Called by: {caller}");
        }

        public static object Call(
        object instance,
        string methodName,
        params object[] args)
        {
            if (instance == null)
                throw new ArgumentNullException(nameof(instance));

            Type type = instance.GetType();

            MethodInfo method = AccessTools.Method(type, methodName);

            if (method == null)
                throw new MissingMethodException(type.FullName, methodName);

            return method.Invoke(instance, args);
        }

        public static object CallStatic(
            Type type,
            string methodName,
            params object[] args)
        {
            MethodInfo method = AccessTools.Method(type, methodName);

            if (method == null)
                throw new MissingMethodException(type.FullName, methodName);

            return method.Invoke(null, args);
        }

        public static void DumpSprite(Sprite sprite, string fileName)
        {
            if (sprite == null)
                return;

            Texture2D source = sprite.texture;
            Rect rect = sprite.rect;

            Texture2D readableTex;

            // If texture is readable we can use it directly
            if (source.isReadable)
            {
                readableTex = source;
            }
            else
            {
                RenderTexture rt = RenderTexture.GetTemporary(
                    source.width,
                    source.height,
                    0,
                    RenderTextureFormat.Default,
                    RenderTextureReadWrite.sRGB
                );

                Graphics.Blit(source, rt);

                RenderTexture previous = RenderTexture.active;
                RenderTexture.active = rt;

                readableTex = new Texture2D(source.width, source.height, TextureFormat.RGBA32, false);
                readableTex.ReadPixels(new Rect(0, 0, rt.width, rt.height), 0, 0);
                readableTex.Apply();

                RenderTexture.active = previous;
                RenderTexture.ReleaseTemporary(rt);
            }

            // Crop sprite from atlas
            Texture2D tex = new Texture2D((int)rect.width, (int)rect.height, TextureFormat.RGBA32, false, false);

            Color[] pixels = readableTex.GetPixels(
                (int)rect.x,
                (int)rect.y,
                (int)rect.width,
                (int)rect.height
            );

            tex.SetPixels(pixels);
            tex.Apply();

            byte[] png = tex.EncodeToPNG();

            
            string dumpDir = System.IO.Path.Combine(Mod.pluginDir, "Image", "Dump");

            Directory.CreateDirectory(dumpDir);

            string path = System.IO.Path.Combine(dumpDir, fileName + ".png");

            File.WriteAllBytes(path, png);
        }

        public static Dictionary<string, Sprite> LoadReplacementSprites()
        {
            Dictionary<string, Sprite> sprites = new Dictionary<string, Sprite>();            
            string replaceDir = Path.Combine(Mod.pluginDir, "Image", "Replace");

            if (!Directory.Exists(replaceDir))
                return sprites;

            string[] files = Directory.GetFiles(replaceDir, "*.png");

            foreach (string file in files)
            {
                byte[] data = File.ReadAllBytes(file);

                Texture2D tex = new Texture2D(2, 2, TextureFormat.RGBA32, false);
                tex.LoadImage(data);

                Sprite sprite = Sprite.Create(
                    tex,
                    new Rect(0, 0, tex.width, tex.height),
                    new Vector2(0.5f, 0.5f),
                    100f
                );

                string key = System.IO.Path.GetFileNameWithoutExtension(file);

                sprites[key] = sprite;
            }

            return sprites;
        }

        public static Dictionary<string, TMP_SpriteAsset> LoadAllSpriteAssets(string folderPath)
        {
            var dict = new Dictionary<string, TMP_SpriteAsset>();

            if (!Directory.Exists(folderPath))
                return dict;

            string[] files = Directory.GetFiles(folderPath, "*.png");

            foreach (string file in files)
            {
                string key = Path.GetFileNameWithoutExtension(file);

                var asset = CreateSpriteAsset(file, key);

                if (asset != null && !dict.ContainsKey(key))
                    dict.Add(key, asset);
            }

            return dict;
        }

        private static TMP_SpriteAsset CreateSpriteAsset(string filePath, string spriteName)
        {
            try
            {
                byte[] fileData = File.ReadAllBytes(filePath);

                Texture2D texture = new Texture2D(2, 2, TextureFormat.RGBA32, false);
                texture.LoadImage(fileData);

                // Create TMP Sprite Asset
                TMP_SpriteAsset spriteAsset = ScriptableObject.CreateInstance<TMP_SpriteAsset>();
                spriteAsset.spriteSheet = texture;

                // Create sprite
                Sprite sprite = Sprite.Create(
                    texture,
                    new Rect(0, 0, texture.width, texture.height),
                    new Vector2(0.5f, 0.5f)
                );

                // Create glyph
                TMP_SpriteGlyph glyph = new TMP_SpriteGlyph
                {
                    index = 0,
                    sprite = sprite,
                    glyphRect = new GlyphRect(0, 0, texture.width, texture.height),
                    metrics = new GlyphMetrics(
                        texture.width,
                        texture.height,
                        0,
                        texture.height,
                        texture.width
                    ),
                    scale = 1.0f
                };

                // Add glyph (IMPORTANT: use Add, not assignment)
                spriteAsset.spriteGlyphTable.Add(glyph);

                // Create character
                TMP_SpriteCharacter character = new TMP_SpriteCharacter(0, glyph)
                {
                    name = spriteName
                };

                // Add character
                spriteAsset.spriteCharacterTable.Add(character);

                // Finalize
                spriteAsset.UpdateLookupTables();

                return spriteAsset;
            }
            catch
            {
                return null;
            }
        }
    }
}
