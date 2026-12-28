using System;
using System.Windows.Forms;
using DevExpress.XtraBars.Navigation;
using DevExpress.XtraEditors;
using MPDV.Pages.Sales;
using MPDV.Pages.Products;
using MPDV.Pages.Categories;
using MPDV.Services;

namespace MPDV.Forms
{
    public partial class MainForm : XtraForm
    {
        public MainForm()
        {
            InitializeComponent();

            // La liste est centralisée pour faciliter l'ajout de nouveaux thèmes.
            cmbTheme.Properties.Items.AddRange(ThemeService.AvailableSkins);
            cmbTheme.SelectedIndex = 0;
            cmbTheme.EditValueChanged += cmbTheme_EditValueChanged;

            ShowPage(new SalesPage(), "Point de vente", "VENTES");
        }

        /// <summary>
        /// Affiche une page dans la zone centrale de la fenêtre principale.
        /// Aucun formulaire secondaire n'est ouvert pour la navigation.
        /// </summary>
        private void ShowPage(UserControl page, string title, string section)
        {
            if (page == null)
                return;

            page.Dock = DockStyle.Fill;
            panelContent.SuspendLayout();
            panelContent.Controls.Clear();
            panelContent.Controls.Add(page);
            panelContent.ResumeLayout();

            lblPageTitle.Text = title;
            lblBreadcrumb.Text = "MPDV  /  " + section;
        }

        private void accordionNavigation_ElementClick(
            object sender, AccordionControlElementClickEventArgs e)
        {
            switch (e.Element.Name)
            {
                case "navSales":
                    ShowPage(new SalesPage(), "Point de vente", "VENTES");
                    break;

                case "navProducts":
                    ShowPage(new ProductsPage(), "Produits", "CATALOGUE");
                    break;

                case "navCategories":
                    ShowPage(new CategoriesPage(), "Groupes & catégories", "CATALOGUE");
                    break;
            }
        }

        private void cmbTheme_EditValueChanged(object sender, EventArgs e)
        {
            ThemeService.Apply(Convert.ToString(cmbTheme.EditValue));
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}