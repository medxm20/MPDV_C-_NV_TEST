using System;
using System.ComponentModel;
using System.Windows.Forms;

namespace MPDV.Pages.Products
{
    public partial class ProductsPage : UserControl
    {
        private readonly BindingList<ProductRow> _products = new BindingList<ProductRow>();

        public ProductsPage()
        {
            InitializeComponent();
            LoadDemoProducts();
            gridProducts.DataSource = _products;
            ConfigureGrid();
        }

        private void LoadDemoProducts()
        {
            _products.Add(new ProductRow { Reference = "PRD-0001", Name = "Produit exemple A", Category = "Boissons", PurchasePrice = 2.500m, SalePrice = 3.800m, Stock = 42 });
            _products.Add(new ProductRow { Reference = "PRD-0002", Name = "Produit exemple B", Category = "Épicerie", PurchasePrice = 4.000m, SalePrice = 5.500m, Stock = 18 });
            _products.Add(new ProductRow { Reference = "PRD-0003", Name = "Produit exemple C", Category = "Hygiène", PurchasePrice = 6.200m, SalePrice = 8.000m, Stock = 7 });
            _products.Add(new ProductRow { Reference = "PRD-0004", Name = "Produit exemple D", Category = "Boissons", PurchasePrice = 1.100m, SalePrice = 1.800m, Stock = 95 });
        }

        /// <summary>
        /// Présentation et formatage de la grille DevExpress.
        /// </summary>
        private void ConfigureGrid()
        {
            viewProducts.OptionsBehavior.Editable = false;
            viewProducts.OptionsView.ShowGroupPanel = false;
            viewProducts.OptionsView.ShowIndicator = false;
            viewProducts.OptionsView.EnableAppearanceEvenRow = true;
            viewProducts.Columns["Reference"].Caption = "Référence";
            viewProducts.Columns["Name"].Caption = "Désignation";
            viewProducts.Columns["Category"].Caption = "Groupe";
            viewProducts.Columns["PurchasePrice"].Caption = "Prix achat";
            viewProducts.Columns["SalePrice"].Caption = "Prix vente";
            viewProducts.Columns["Stock"].Caption = "Stock";
            viewProducts.Columns["PurchasePrice"].DisplayFormat.FormatString = "n3";
            viewProducts.Columns["SalePrice"].DisplayFormat.FormatString = "n3";
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            DevExpress.XtraEditors.XtraMessageBox.Show("Le formulaire de création sera ajouté dans la prochaine étape.", "Produits");
        }
    }

    public class ProductRow
    {
        public string Reference { get; set; }
        public string Name { get; set; }
        public string Category { get; set; }
        public decimal PurchasePrice { get; set; }
        public decimal SalePrice { get; set; }
        public int Stock { get; set; }
    }
}
