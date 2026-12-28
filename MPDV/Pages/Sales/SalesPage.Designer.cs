namespace MPDV.Pages.Sales
{
    partial class SalesPage
    {
        private System.ComponentModel.IContainer components = null;
        private DevExpress.XtraEditors.PanelControl panelHeader;
        private DevExpress.XtraEditors.LabelControl lblHeading;
        private DevExpress.XtraEditors.LabelControl lblHint;
        private DevExpress.XtraEditors.PanelControl panelActions;
        private DevExpress.XtraEditors.SimpleButton btnAdd;
        private DevExpress.XtraEditors.SimpleButton btnRemove;
        private DevExpress.XtraEditors.PanelControl panelSummary;
        private DevExpress.XtraEditors.LabelControl lblItemsCaption;
        private DevExpress.XtraEditors.LabelControl lblItemCount;
        private DevExpress.XtraEditors.LabelControl lblTotalCaption;
        private DevExpress.XtraEditors.LabelControl lblTotalValue;
        private DevExpress.XtraEditors.SimpleButton btnPay;
        private DevExpress.XtraGrid.GridControl gridTicket;
        private DevExpress.XtraGrid.Views.Grid.GridView viewTicket;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.panelHeader = new DevExpress.XtraEditors.PanelControl();
            this.lblHeading = new DevExpress.XtraEditors.LabelControl();
            this.lblHint = new DevExpress.XtraEditors.LabelControl();
            this.panelActions = new DevExpress.XtraEditors.PanelControl();
            this.btnAdd = new DevExpress.XtraEditors.SimpleButton();
            this.btnRemove = new DevExpress.XtraEditors.SimpleButton();
            this.panelSummary = new DevExpress.XtraEditors.PanelControl();
            this.lblItemsCaption = new DevExpress.XtraEditors.LabelControl();
            this.lblItemCount = new DevExpress.XtraEditors.LabelControl();
            this.lblTotalCaption = new DevExpress.XtraEditors.LabelControl();
            this.lblTotalValue = new DevExpress.XtraEditors.LabelControl();
            this.btnPay = new DevExpress.XtraEditors.SimpleButton();
            this.gridTicket = new DevExpress.XtraGrid.GridControl();
            this.viewTicket = new DevExpress.XtraGrid.Views.Grid.GridView();
            ((System.ComponentModel.ISupportInitialize)(this.panelHeader)).BeginInit();
            this.panelHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.panelActions)).BeginInit();
            this.panelActions.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.panelSummary)).BeginInit();
            this.panelSummary.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridTicket)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.viewTicket)).BeginInit();
            this.SuspendLayout();
            // 
            // SalesPage
            // 
            this.Controls.Add(this.gridTicket);
            this.Controls.Add(this.panelSummary);
            this.Controls.Add(this.panelActions);
            this.Controls.Add(this.panelHeader);
            this.Name = "SalesPage";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.Size = new System.Drawing.Size(1200, 760);
            // 
            // panelHeader
            // 
            this.panelHeader.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.panelHeader.Controls.Add(this.lblHint);
            this.panelHeader.Controls.Add(this.lblHeading);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Padding = new System.Windows.Forms.Padding(22, 14, 22, 8);
            this.panelHeader.Size = new System.Drawing.Size(1200, 92);
            this.panelHeader.TabIndex = 0;
            // 
            // lblHeading
            // 
            this.lblHeading.Appearance.Font = new System.Drawing.Font("Segoe UI", 19F, System.Drawing.FontStyle.Bold);
            this.lblHeading.Appearance.Options.UseFont = true;
            this.lblHeading.Location = new System.Drawing.Point(24, 12);
            this.lblHeading.Size = new System.Drawing.Size(110, 35);
            this.lblHeading.Text = "نقطة البيع";
            // 
            // lblHint
            // 
            this.lblHint.Location = new System.Drawing.Point(26, 55);
            this.lblHint.Size = new System.Drawing.Size(290, 18);
            this.lblHint.Text = "أنشئ فاتورة جديدة وأضف المنتجات إلى سلة البيع.";
            // 
            // panelActions
            // 
            this.panelActions.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.panelActions.Controls.Add(this.btnRemove);
            this.panelActions.Controls.Add(this.btnAdd);
            this.panelActions.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelActions.Padding = new System.Windows.Forms.Padding(18, 8, 18, 8);
            this.panelActions.Size = new System.Drawing.Size(1200, 58);
            // 
            // btnAdd
            // 
            this.btnAdd.Location = new System.Drawing.Point(24, 9);
            this.btnAdd.Size = new System.Drawing.Size(145, 38);
            this.btnAdd.Text = "إضافة سطر";
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnRemove
            // 
            this.btnRemove.Location = new System.Drawing.Point(180, 9);
            this.btnRemove.Size = new System.Drawing.Size(145, 38);
            this.btnRemove.Text = "حذف السطر المحدد";
            this.btnRemove.Click += new System.EventHandler(this.btnRemove_Click);
            // 
            // panelSummary
            // 
            this.panelSummary.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Default;
            this.panelSummary.Controls.Add(this.btnPay);
            this.panelSummary.Controls.Add(this.lblTotalValue);
            this.panelSummary.Controls.Add(this.lblTotalCaption);
            this.panelSummary.Controls.Add(this.lblItemCount);
            this.panelSummary.Controls.Add(this.lblItemsCaption);
            this.panelSummary.Dock = System.Windows.Forms.DockStyle.Right;
            this.panelSummary.Padding = new System.Windows.Forms.Padding(18);
            this.panelSummary.Size = new System.Drawing.Size(310, 610);
            this.panelSummary.TabIndex = 2;
            // 
            // lblItemsCaption
            // 
            this.lblItemsCaption.Location = new System.Drawing.Point(24, 28);
            this.lblItemsCaption.Text = "عدد الأصناف";
            // 
            // lblItemCount
            // 
            this.lblItemCount.Appearance.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Bold);
            this.lblItemCount.Appearance.Options.UseFont = true;
            this.lblItemCount.Location = new System.Drawing.Point(24, 55);
            this.lblItemCount.Text = "0";
            // 
            // lblTotalCaption
            // 
            this.lblTotalCaption.Location = new System.Drawing.Point(24, 112);
            this.lblTotalCaption.Text = "المبلغ الإجمالي";
            // 
            // lblTotalValue
            // 
            this.lblTotalValue.Appearance.Font = new System.Drawing.Font("Segoe UI", 21F, System.Drawing.FontStyle.Bold);
            this.lblTotalValue.Appearance.Options.UseFont = true;
            this.lblTotalValue.Location = new System.Drawing.Point(24, 142);
            this.lblTotalValue.Size = new System.Drawing.Size(120, 38);
            this.lblTotalValue.Text = "0.000 د.ت";
            // 
            // btnPay
            // 
            this.btnPay.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.btnPay.Appearance.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnPay.Appearance.Options.UseFont = true;
            this.btnPay.Location = new System.Drawing.Point(22, 535);
            this.btnPay.Size = new System.Drawing.Size(264, 52);
            this.btnPay.Text = "إتمام البيع";
            this.btnPay.Click += new System.EventHandler(this.btnPay_Click);
            // 
            // gridTicket
            // 
            this.gridTicket.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridTicket.MainView = this.viewTicket;
            this.gridTicket.Name = "gridTicket";
            this.gridTicket.TabIndex = 3;
            this.gridTicket.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { this.viewTicket });
            // 
            // viewTicket
            // 
            this.viewTicket.GridControl = this.gridTicket;
            this.viewTicket.Name = "viewTicket";
            this.viewTicket.OptionsView.ShowGroupPanel = false;
            // 
            // finish
            // 
            ((System.ComponentModel.ISupportInitialize)(this.panelHeader)).EndInit();
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.panelActions)).EndInit();
            this.panelActions.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.panelSummary)).EndInit();
            this.panelSummary.ResumeLayout(false);
            this.panelSummary.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridTicket)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.viewTicket)).EndInit();
            this.ResumeLayout(false);
        }
    }
}