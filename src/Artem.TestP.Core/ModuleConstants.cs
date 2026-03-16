using System.Collections.Generic;
using VirtoCommerce.Platform.Core.Settings;

namespace Artem.TestP.Core;

public static class ModuleConstants
{
    public static class Security
    {
        public static class Permissions
        {
            public const string Access = "test-p:access";
            public const string Create = "test-p:create";
            public const string Read = "test-p:read";
            public const string Update = "test-p:update";
            public const string Delete = "test-p:delete";

            public static string[] AllPermissions { get; } =
            [
                Access,
                Create,
                Read,
                Update,
                Delete,
            ];
        }
    }

    public static class Settings
    {
        public static class General
        {
            public static SettingDescriptor TestPEnabled { get; } = new()
            {
                Name = "TestP.Enabled",
                GroupName = "TestP|General",
                ValueType = SettingValueType.Boolean,
                DefaultValue = false,
            };

            public static IEnumerable<SettingDescriptor> AllGeneralSettings
            {
                get
                {
                    yield return TestPEnabled;
                }
            }
        }

        public static IEnumerable<SettingDescriptor> AllSettings
        {
            get
            {
                return General.AllGeneralSettings;
            }
        }
    }
}
