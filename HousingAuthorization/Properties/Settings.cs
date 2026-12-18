using System.Configuration;

namespace HousingAuthorization.Properties
{
    internal sealed class Settings : ApplicationSettingsBase
    {
        public static Settings Default { get; } = new Settings();

        [UserScopedSetting]
        [DefaultSettingValue("0")]
        public long LockoutEndTime
        {
            get { return (long)this[nameof(LockoutEndTime)]; }
            set { this[nameof(LockoutEndTime)] = value; }
        }
    }
}
