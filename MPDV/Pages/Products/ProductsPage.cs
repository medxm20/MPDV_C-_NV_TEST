using System;
using System.ComponentModel;
using DevExpress.XtraEditors;

namespace MPDV.Pages.Products
{
    /// <summary>
    /// صفحة إدارة المنتجات باستخدام عناصر DevExpress فقط.
    /// </summary>
    public partial class ProductsPage : XtraUserControl
    {
        private readonly BindingList<ProductRow> _products = new BindingList<ProductRow>();

        public ProductsPage()
        {
            InitializeComponent();
            LoadSampleProducts();
            gridProducts.DataSource = _products;
            ConfigureGrid();
        }

        /// <summary>
        /// بيانات عرض أولية قابلة للاستبدال بمصدر البيانات الفعلي.
        /// </summary>
        private void LoadSampleProducts()
        {
            _products.Add(new ProductRow { Reference = "PRD-0001", Name = "منتج تجريبي أ", Category = "مشروبات", PurchasePrice = 2.500m, SalePrice = 3.800m, Stock = 42 });
            _products.Add(new ProductRow { Reference = "PRD-0002", Name = "منتج تجريبي ب", Category = "مواد غذائية", PurchasePrice = 4.000m, SalePrice = 5.500m, Stock = 18 });
            _products.Add(new ProductRow { Reference = "PRD-0003", Name = "منتج تجريبي ج", Category = "عناية", PurchasePrice = 6.200m, SalePrice = 8.000m, Stock = 7 });
            _products.Add(new ProductRow { Reference = "PRD-0004", Name = "منتج تجريبي د", Category = "مشروبات", PurchasePrice = 1.100m, SalePrice = 1.800m, Stock = 95 });
        }

        /// <summary>
        /// تنسيق أعمدة شبكة المنتجات.
        /// </summary>
        private void ConfigureGrid()
        {
            viewProducts.OptionsBehavior.Editable = false;
            viewProducts.OptionsView.ShowGroupPanel = false;
            viewProducts.OptionsView.ShowIndicator = false;
            viewProducts.OptionsView.EnableAppearanceEvenRow = true;
            viewProducts.Columns["Reference"].Caption = "المرجع";
            viewProducts.Columns["Name"].Caption = "اسم المنتج";
            viewProducts.Columns["Category"].Caption = "المجموعة";
            viewProducts.Columns["PurchasePrice"].Caption = "سعر الشراء";
            viewProducts.Columns["SalePrice"].Caption = "سعر البيع";
            viewProducts.Columns["Stock"].Caption = "المخزون";
            viewProducts.Columns["PurchasePrice"].DisplayFormat.FormatString = "n3";
            viewProducts.Columns["SalePrice"].DisplayFormat.FormatString = "n3";
        }

        private void txtSearch_EditValueChanged(object sender, EventArgs e)
        {
            viewProducts.FindFilterText = txtSearch.Text;
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            XtraMessageBox.Show("سيتم ربط زر الإضافة بنافذة تحرير المنتج في مرحلة إدارة البيانات.", "المنتجات");
        }
    }

    /// <summary>
    /// نموذج صف المنتج.
    /// </summary>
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