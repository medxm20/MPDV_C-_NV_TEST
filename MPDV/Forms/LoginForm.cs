using System;
using System.Windows.Forms;

namespace MPDV.Forms
{
    public partial class LoginForm : DevExpress.XtraEditors.XtraForm
    {
        public LoginForm()
        {
            InitializeComponent();
            txtUserName.Text = "admin";
            txtPassword.Properties.UseSystemPasswordChar = true;
            AcceptButton = btnLogin;
        }

        /// <summary>
        /// Connexion de démonstration temporaire.
        /// Elle sera remplacée par l'authentification SQL dans l'étape suivante.
        /// </summary>
        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (txtUserName.Text.Trim().Equals("admin", StringComparison.OrdinalIgnoreCase)
                && txtPassword.Text == "admin123")
            {
                DialogResult = DialogResult.OK;
                Close();
                return;
            }

            lblMessage.Text = "Identifiant ou mot de passe incorrect.";
            txtPassword.SelectAll();
            txtPassword.Focus();
        }
    }
}
