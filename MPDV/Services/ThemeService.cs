using DevExpress.LookAndFeel;

namespace MPDV.Services
{
    /// <summary>
    /// Centralise l'apparence globale des contrôles DevExpress.
    /// Les pages ne doivent pas imposer leurs propres couleurs de fond.
    /// </summary>
    public static class ThemeService
    {
        public static readonly string[] AvailableSkins =
        {
            "DevExpress Style",
            "Office 2010 Blue",
            "Office 2013",
            "Visual Studio 2013 Blue"
        };

        public static void Apply(string skinName)
        {
            if (string.IsNullOrWhiteSpace(skinName))
                return;

            UserLookAndFeel.Default.SetSkinStyle(skinName);
        }
    }
}