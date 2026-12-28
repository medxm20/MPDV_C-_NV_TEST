using System;
using System.Windows.Forms;
using MPDV.Forms;
using MPDV.Services;

namespace MPDV
{
    internal static class Program
    {
        /// <summary>
        /// نقطة بدء تشغيل التطبيق.
        /// </summary>
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // تطبيق المظهر قبل إنشاء أي نافذة أو عنصر DevExpress.
            ThemeService.Apply(ThemeService.DefaultSkin);

            using (LoginForm login = new LoginForm())
            {
                if (login.ShowDialog() == DialogResult.OK)
                    Application.Run(new MainForm());
            }
        }
    }
}