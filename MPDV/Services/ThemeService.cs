using DevExpress.LookAndFeel;

namespace MPDV.Services
{
    /// <summary>
    /// Point unique de gestion de l'apparence DevExpress.
    /// Les pages ne doivent pas définir leurs propres couleurs de fond.
    /// </summary>
    public static class ThemeService
    {
        public static readonly string[] AvailableSkins =
        {
            "DevExpress Style",
            "Office 2013",
            "Office 2010 Blue",
            "Visual Studio 2013 Blue",
            "Visual Studio 2013 Dark"
        };

        public static void Apply(string skinName)
        {
            if (string.IsNullOrWhiteSpace(skinName))
                return;

            UserLookAndFeel.Default.SetSkinStyle(skinName);
        }
    }
}