using System;
using System.ComponentModel;
using DevExpress.XtraEditors;

namespace MPDV.Pages.Categories
{
    /// <summary>
    /// صفحة المجموعات والتصنيفات.
    /// </summary>
    public partial class CategoriesPage : XtraUserControl
    {
        private readonly BindingList<CategoryRow> _categories = new BindingList<CategoryRow>();

        public CategoriesPage()
        {
            InitializeComponent();
            LoadSampleCategories();
            gridCategories.DataSource = _categories;
            ConfigureGrid();
        }

        /// <summary>
        /// بيانات توضيحية مؤقتة.
        /// </summary>
        private void LoadSampleCategories()
        {
            _categories.Add(new CategoryRow { Code = "GR-01", Name = "مشروبات", Description = "مياه وعصائر ومشروبات", ProductCount = 24 });
            _categories.Add(new CategoryRow { Code = "GR-02", Name = "مواد غذائية", Description = "منتجات غذائية متنوعة", ProductCount = 86 });
            _categories.Add(new CategoryRow { Code = "GR-03", Name = "عناية شخصية", Description = "منتجات النظافة والعناية", ProductCount = 31 });
            _categories.Add(new CategoryRow { Code = "GR-04", Name = "منظفات", Description = "مواد التنظيف المنزلية", ProductCount = 19 });
        }

        /// <summary>
        /// إعداد عرض شبكة المجموعات.
        /// </summary>
        private void ConfigureGrid()
        {
            viewCategories.OptionsBehavior.Editable = false;
            viewCategories.OptionsView.ShowGroupPanel = false;
            viewCategories.OptionsView.ShowIndicator = false;
            viewCategories.Columns["Code"].Caption = "الرمز";
            viewCategories.Columns["Name"].Caption = "اسم المجموعة";
            viewCategories.Columns["Description"].Caption = "الوصف";
            viewCategories.Columns["ProductCount"].Caption = "عدد المنتجات";
        }

        private void txtSearch_EditValueChanged(object sender, EventArgs e)
        {
            viewCategories.FindFilterText = txtSearch.Text;
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            XtraMessageBox.Show("سيتم ربط الإضافة بشاشة تحرير المجموعة في مرحلة إدارة البيانات.", "المجموعات");
        }
    }

    /// <summary>
    /// نموذج صف المجموعة.
    /// </summary>
    public class CategoryRow
    {
        public string Code { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public int ProductCount { get; set; }
    }
}