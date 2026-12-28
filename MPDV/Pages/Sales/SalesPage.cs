using System;
using System.ComponentModel;
using DevExpress.XtraEditors;

namespace MPDV.Pages.Sales
{
    /// <summary>
    /// صفحة نقطة البيع. جميع عناصر العرض من DevExpress.
    /// </summary>
    public partial class SalesPage : XtraUserControl
    {
        private readonly BindingList<SaleLine> _lines = new BindingList<SaleLine>();

        public SalesPage()
        {
            InitializeComponent();
            ConfigureTicketGrid();
            LoadSampleTicket();
            RefreshTotals();
        }

        /// <summary>
        /// إعداد شبكة تفاصيل الفاتورة.
        /// </summary>
        private void ConfigureTicketGrid()
        {
            gridTicket.DataSource = _lines;
            viewTicket.OptionsBehavior.Editable = false;
            viewTicket.OptionsView.ShowGroupPanel = false;
            viewTicket.OptionsView.ShowIndicator = false;
            viewTicket.OptionsView.ShowFooter = true;
            viewTicket.Columns["Product"].Caption = "المنتج";
            viewTicket.Columns["Quantity"].Caption = "الكمية";
            viewTicket.Columns["UnitPrice"].Caption = "سعر الوحدة";
            viewTicket.Columns["LineTotal"].Caption = "الإجمالي";
            viewTicket.Columns["UnitPrice"].DisplayFormat.FormatString = "n3";
            viewTicket.Columns["LineTotal"].DisplayFormat.FormatString = "n3";
            viewTicket.Columns["LineTotal"].Summary.Add(
                DevExpress.Data.SummaryItemType.Sum, "LineTotal", "{0:n3}");
        }

        /// <summary>
        /// بيانات مؤقتة لعرض الواجهة فقط.
        /// </summary>
        private void LoadSampleTicket()
        {
            _lines.Add(new SaleLine { Product = "منتج تجريبي أول", Quantity = 2, UnitPrice = 12.500m });
            _lines.Add(new SaleLine { Product = "منتج تجريبي ثان", Quantity = 1, UnitPrice = 8.000m });
        }

        /// <summary>
        /// تحديث المجموع والعدد بعد تعديل تفاصيل التذكرة.
        /// </summary>
        private void RefreshTotals()
        {
            decimal total = 0m;
            foreach (SaleLine line in _lines)
                total += line.LineTotal;

            lblItemCount.Text = _lines.Count.ToString();
            lblTotalValue.Text = total.ToString("N3") + " د.ت";
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            _lines.Add(new SaleLine
            {
                Product = "عنصر جديد",
                Quantity = 1,
                UnitPrice = 1.000m
            });
            RefreshTotals();
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            int rowHandle = viewTicket.FocusedRowHandle;
            if (rowHandle >= 0 && rowHandle < _lines.Count)
            {
                _lines.RemoveAt(rowHandle);
                RefreshTotals();
            }
        }

        private void btnPay_Click(object sender, EventArgs e)
        {
            XtraMessageBox.Show(
                "واجهة الدفع ستُربط لاحقاً بخدمة المبيعات وقاعدة البيانات.",
                "إتمام البيع",
                System.Windows.Forms.MessageBoxButtons.OK,
                System.Windows.Forms.MessageBoxIcon.Information);
        }
    }

    /// <summary>
    /// نموذج عرض سطر البيع؛ لا يمثل تخزيناً دائماً.
    /// </summary>
    public class SaleLine
    {
        public string Product { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal LineTotal { get { return Quantity * UnitPrice; } }
    }
}