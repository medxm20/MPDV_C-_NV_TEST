using System;
using System.ComponentModel;
using System.Windows.Forms;

namespace MPDV.Pages.Categories
{
    public partial class CategoriesPage : UserControl
    {
        private readonly BindingList<CategoryRow> _categories = new BindingList<CategoryRow>();

        public CategoriesPage()
        {
            InitializeComponent();
            LoadDemoCategories();
            gridCategories.DataSource = _categories;
            viewCategories.OptionsBehavior.Editable = false;
            viewCategories.OptionsView.ShowGroupPanel = false;
            viewCategories.OptionsView.ShowIndicator = false;
            viewCategories.Columns["Code"].Caption = "Code";
            viewCategories.Columns["Name"].Caption = "Nom du groupe";
            viewCategories.Columns["Description"].Caption = "Description";
            viewCategories.Columns["ProductCount"].Caption = "Produits";
        }

        private void LoadDemoCategories()
        {
            _categories.Add(new CategoryRow { Code = "CAT-01", Name = "Boissons", Description = "Eaux, jus et boissons diverses", ProductCount = 24 });
            _categories.Add(new CategoryRow { Code = "CAT-02", Name = "Épicerie", Description = "Produits alimentaires", ProductCount = 86 });
            _categories.Add(new CategoryRow { Code = "CAT-03", Name = "Hygiène", Description = "Hygiène et soin personnel", ProductCount = 31 });
            _categories.Add(new CategoryRow { Code = "CAT-04", Name = "Entretien", Description = "Produits d'entretien", ProductCount = 19 });
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            DevExpress.XtraEditors.XtraMessageBox.Show("La création des groupes sera activée dans la prochaine étape.", "Groupes");
        }
    }

    public class CategoryRow
    {
        public string Code { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public int ProductCount { get; set; }
    }
}
