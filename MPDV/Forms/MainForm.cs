using System;
using DevExpress.XtraBars.Navigation;
using DevExpress.XtraEditors;
using MPDV.Pages.Sales;
using MPDV.Pages.Products;
using MPDV.Pages.Categories;
using MPDV.Services;

namespace MPDV.Forms
{
    /// <summary>
    /// النافذة الرئيسية وحاوية جميع صفحات النظام.
    /// </summary>
    public partial class MainForm : XtraForm
    {
        public MainForm()
        {
            InitializeComponent();
            InitializeThemeSelector();
            ShowPage(new SalesPage(), "نقطة البيع", "المبيعات");
        }

        /// <summary>
        /// تحميل الثيمات من خدمة مركزية حتى تتبعها كل عناصر DevExpress.
        /// </summary>
        private void InitializeThemeSelector()
        {
            cmbTheme.Properties.Items.AddRange(ThemeService.AvailableSkins);
            cmbTheme.EditValue = ThemeService.AvailableSkins[0];
            cmbTheme.EditValueChanged += cmbTheme_EditValueChanged;
        }

        /// <summary>
        /// استبدال محتوى الحاوية دون فتح نافذة مستقلة.
        /// </summary>
        private void ShowPage(XtraUserControl page, string title, string section)
        {
            if (page == null)
                return;

            page.Dock = System.Windows.Forms.DockStyle.Fill;
            panelContent.SuspendLayout();
            panelContent.Controls.Clear();
            panelContent.Controls.Add(page);
            panelContent.ResumeLayout();

            lblPageTitle.Text = title;
            lblBreadcrumb.Text = "MPDV  /  " + section;
        }

        /// <summary>
        /// توجيه عناصر القائمة إلى الصفحات المضمنة.
        /// </summary>
        private void accordionNavigation_ElementClick(object sender, ElementClickEventArgs e)
        {
            if (e.Element == null)
                return;

            switch (e.Element.Name)
            {
                case "navSales":
                    ShowPage(new SalesPage(), "نقطة البيع", "المبيعات");
                    break;
                case "navProducts":
                    ShowPage(new ProductsPage(), "المنتجات", "إدارة المخزون");
                    break;
                case "navCategories":
                    ShowPage(new CategoriesPage(), "المجموعات والتصنيفات", "إدارة المخزون");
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