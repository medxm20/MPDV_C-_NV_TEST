using System;
using System.Windows.Forms;
using MPDV.Forms;
using MPDV.Services;

namespace MPDV
{
    internal static class Program
    {
        /// <summary>
        /// Point d'entrée principal de l'application.
        /// </summary>
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Le thème initial et les thèmes sélectionnables utilisent le même service.
            ThemeService.Apply(ThemeService.AvailableSkins[0]);

            using (var login = new LoginForm())
            {
                if (login.ShowDialog() == DialogResult.OK)
                {
                    Application.Run(new MainForm());
                }
            }
        }
    }
}