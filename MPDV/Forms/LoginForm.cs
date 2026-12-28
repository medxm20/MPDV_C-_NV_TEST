using System;
using DevExpress.XtraEditors;

namespace MPDV.Forms
{
    /// <summary>
    /// شاشة الدخول المبنية بعناصر DevExpress.
    /// </summary>
    public partial class LoginForm : XtraForm
    {
        public LoginForm()
        {
            InitializeComponent();
            txtUserName.Text = "admin";
            txtPassword.Properties.UseSystemPasswordChar = true;
            AcceptButton = btnLogin;
        }

        /// <summary>
        /// تحقق تجريبي مؤقت؛ سيتم استبداله بخدمة المصادقة وقاعدة البيانات.
        /// </summary>
        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (string.Equals(txtUserName.Text.Trim(), "admin", StringComparison.OrdinalIgnoreCase)
                && txtPassword.Text == "admin123")
            {
                DialogResult = System.Windows.Forms.DialogResult.OK;
                Close();
                return;
            }

            lblMessage.Text = "اسم المستخدم أو كلمة المرور غير صحيح.";
            txtPassword.SelectAll();
            txtPassword.Focus();
        }
    }
}