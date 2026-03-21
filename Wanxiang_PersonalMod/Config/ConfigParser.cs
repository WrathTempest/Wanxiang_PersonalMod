using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Wanxiang_PersonalMod.Config;


namespace Wanxiang_PersonalMod.Config
{
    public static class ConfigParser
    {
        private static readonly string path = Path.Combine(Mod.pluginDir, "config.txt");
        public static ModConfig Load()
        {
            var config = new ModConfig();

            var lines = File.Exists(path)
                ? new List<string>(File.ReadAllLines(path))
                : new List<string>();

            var parsed = ParseExisting(lines);

            var groupedFields = typeof(ModConfig)
            .GetFields()
            .Select(f => new
            {
                Field = f,
                Attr = (ConfigEntryAttribute)Attribute.GetCustomAttribute(f, typeof(ConfigEntryAttribute))
            })
            .Where(x => x.Attr != null)
            .GroupBy(x => x.Attr.Section);

            var output = new List<string>();

            foreach (var group in groupedFields)
            {
                output.Add($"[{group.Key}]");

                foreach (var entry in group)
                {
                    string key = entry.Field.Name;

                    object defaultValue = entry.Field.GetValue(config);

                    string valueStr = FormatValue(defaultValue);

                    // If exists, use existing value
                    if (parsed.TryGetValue(key, out string existing))
                        valueStr = existing;

                    // Add comment
                    if (!string.IsNullOrEmpty(entry.Attr.Comment))
                        output.Add($"# {entry.Attr.Comment}");

                    output.Add($"{key} = {valueStr}");
                    output.Add("");
                }
            }

            File.WriteAllLines(path, output);
            ApplyValues(config, parsed);
            return config;
        }

        private static void ApplyValues(ModConfig config, Dictionary<string, string> parsed)
        {
            var fields = typeof(ModConfig).GetFields();

            foreach (var field in fields)
            {
                if (!parsed.TryGetValue(field.Name, out string value))
                    continue;

                try
                {
                    if (field.FieldType == typeof(bool))
                    {
                        if (bool.TryParse(value, out bool b))
                            field.SetValue(config, b);
                    }
                    else if (field.FieldType == typeof(int))
                    {
                        if (int.TryParse(value, out int i))
                            field.SetValue(config, i);
                    }
                    else if (field.FieldType == typeof(List<string>))
                    {
                        var list = value.Trim('"')
                                        .Split(',')
                                        .Select(x => x.Trim())
                                        .Where(x => !string.IsNullOrEmpty(x))
                                        .ToList();

                        field.SetValue(config, list);
                    }
                }
                catch
                {
                    // ignore bad values, keep defaults
                }
            }
        }
        private static Dictionary<string, string> ParseExisting(List<string> lines)
        {
            var dict = new Dictionary<string, string>();

            foreach (var line in lines)
            {
                string trimmed = line.Trim();

                if (trimmed.StartsWith("#") || !trimmed.Contains("="))
                    continue;

                var parts = trimmed.Split('=');
                string key = parts[0].Trim();
                string val = parts[1].Trim();

                dict[key] = val;
            }

            return dict;
        }

        private static string FormatValue(object val)
        {
            if (val is bool b)
                return b.ToString().ToLower();

            if (val is List<string> list)
                return $"\"{string.Join(", ", list)}\"";

            if (val is int i)
                return i.ToString();

            return val.ToString();
        }

        private static List<string> ParseList(string value)
        {
            var list = new List<string>();

            if (string.IsNullOrWhiteSpace(value))
                return list;

            string[] parts = value.Split(',');

            foreach (var p in parts)
            {
                string item = p.Trim();
                if (!string.IsNullOrEmpty(item))
                    list.Add(item);
            }

            return list;
        }
    }
}