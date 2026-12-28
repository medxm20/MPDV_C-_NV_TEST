using System;
using System.ComponentModel;
using System.Windows.Forms;

namespace MPDV.Pages.Sales
{
    public partial class SalesPage : UserControl
    {
        private readonly BindingList<SaleLine> _lines = new BindingList<SaleLine>();

        public SalesPage()
        {
            InitializeComponent();
            ConfigureGrid();
            AddSampleLines();
            UpdateTotal();
        }

        /// <summary>
        /// Configure la grille du ticket et ses colonnes.
        /// </summary>
        private void ConfigureGrid()
        {
            gridTicket.DataSource = _lines;
            viewTicket.OptionsBehavior.Editable = false;
            viewTicket.OptionsView.ShowGroupPanel = false;
            viewTicket.OptionsView.ShowIndicator = false;
            viewTicket.Columns["Product"].Caption = "Produit";
            viewTicket.Columns["Quantity"].Caption = "Qté";
            viewTicket.Columns["UnitPrice"].Caption = "Prix";
            viewTicket.Columns["LineTotal"].Caption = "Total";
            viewTicket.Columns["UnitPrice"].DisplayFormat.FormatString = "n3";
            viewTicket.Columns["UnitPrice"].DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            viewTicket.Columns["LineTotal"].DisplayFormat.FormatString = "n3";
            viewTicket.Columns["LineTotal"].DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
        }

        private void AddSampleLines()
        {
            _lines.Add(new SaleLine { Product = "Produit de démonstration A", Quantity = 2, UnitPrice = 12.500m });
            _lines.Add(new SaleLine { Product = "Produit de démonstration B", Quantity = 1, UnitPrice = 8.000m });
        }

        private void UpdateTotal()
        {
            decimal total = 0;
            foreach (SaleLine line in _lines) total += line.LineTotal;
            lblTotalValue.Text = total.ToString("N3") + " TND";
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            _lines.Add(new SaleLine
            {
                Product = "Nouvel article",
                Quantity = 1,
                UnitPrice = 1.000m
            });
            UpdateTotal();
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            int rowHandle = viewTicket.FocusedRowHandle;
            if (rowHandle >= 0 && rowHandle < _lines.Count)
            {
                _lines.RemoveAt(rowHandle);
                UpdateTotal();
            }
        }

        private void btnPay_Click(object sender, EventArgs e)
        {
            DevExpress.XtraEditors.XtraMessageBox.Show(
                "L'écran de paiement sera connecté au module de vente dans la prochaine étape.",
                "Encaissement",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
    }

    public class SaleLine
    {
        public string Product { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal LineTotal { get { return Quantity * UnitPrice; } }
    }
}
