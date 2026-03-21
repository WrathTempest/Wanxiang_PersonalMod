using System;

namespace Wanxiang_PersonalMod.Config
{
    [AttributeUsage(AttributeTargets.Field)]
    public class ConfigEntryAttribute : Attribute
    {
        public string Section;
        public string Comment;

        public ConfigEntryAttribute(string section, string comment = "")
        {
            Section = section;
            Comment = comment;
        }
    }
}
