using System;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using MPDV.Pages.Sales;
using MPDV.Pages.Products;
using MPDV.Pages.Categories;

namespace MPDV.Forms
{
    public partial class MainForm : XtraForm
    {
        public MainForm()
        {
            InitializeComponent();
            ShowPage(new SalesPage(), "Point de vente", "SALES");
        }

        /// <summary>
        /// Affiche un UserControl dans la zone centrale sans ouvrir une autre fenêtre.
        /// </summary>
        private void ShowPage(UserControl page, string title, string section)
        {
            page.Dock = DockStyle.Fill;
            panelContent.Controls.Clear();
            panelContent.Controls.Add(page);
            lblPageTitle.Text = title;
            lblBreadcrumb.Text = "MPDV  /  " + section;
        }

        private void btnSales_Click(object sender, EventArgs e)
        {
            ShowPage(new SalesPage(), "Point de vente", "SALES");
        }

        private void btnProducts_Click(object sender, EventArgs e)
        {
            ShowPage(new ProductsPage(), "Produits", "CATALOGUE");
        }

        private void btnCategories_Click(object sender, EventArgs e)
        {
            ShowPage(new CategoriesPage(), "Groupes & catégories", "CATALOGUE");
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
