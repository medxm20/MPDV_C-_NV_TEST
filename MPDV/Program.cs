using System;
using System.Windows.Forms;
using DevExpress.LookAndFeel;
using MPDV.Forms;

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

            // Thème global DevExpress : identité visuelle claire et professionnelle.
            UserLookAndFeel.Default.SetSkinStyle("Office 2016 Colorful");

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
