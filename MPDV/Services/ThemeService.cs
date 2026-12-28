using DevExpress.LookAndFeel;

namespace MPDV.Services
{
    /// <summary>
    /// المصدر المركزي لإعداد مظهر DevExpress في كامل التطبيق.
    /// يجب ألا تفرض الصفحات ألواناً ثابتة على عناصرها.
    /// </summary>
    public static class ThemeService
    {
        public const string DefaultSkin = "Office 2013";

        public static readonly string[] AvailableSkins =
        {
            "Office 2013",
            "Office 2010 Blue",
            "DevExpress Style",
            "Visual Studio 2013 Blue"
        };

        /// <summary>
        /// يغير مظهر عناصر DevExpress على مستوى التطبيق.
        /// </summary>
        public static void Apply(string skinName)
        {
            if (string.IsNullOrEmpty(skinName))
                skinName = DefaultSkin;

            UserLookAndFeel.Default.SetSkinStyle(skinName);
        }
    }
}