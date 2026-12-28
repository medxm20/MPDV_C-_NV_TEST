namespace MPDV.Pages.Sales
{
    partial class SalesPage
    {
        private System.ComponentModel.IContainer components = null;
        private DevExpress.XtraEditors.PanelControl panelHeader;
        private DevExpress.XtraEditors.LabelControl lblHeading;
        private DevExpress.XtraEditors.LabelControl lblHint;
        private DevExpress.XtraEditors.PanelControl panelTicket;
        private DevExpress.XtraEditors.LabelControl lblTicketTitle;
        private DevExpress.XtraGrid.GridControl gridTicket;
        private DevExpress.XtraGrid.Views.Grid.GridView viewTicket;
        private DevExpress.XtraEditors.SimpleButton btnAdd;
        private DevExpress.XtraEditors.SimpleButton btnRemove;
        private DevExpress.XtraEditors.PanelControl panelSummary;
        private DevExpress.XtraEditors.LabelControl lblTotalCaption;
        private DevExpress.XtraEditors.LabelControl lblTotalValue;
        private DevExpress.XtraEditors.SimpleButton btnPay;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.panelHeader = new DevExpress.XtraEditors.PanelControl();
            this.lblHeading = new DevExpress.XtraEditors.LabelControl();
            this.lblHint = new DevExpress.XtraEditors.LabelControl();
            this.panelTicket = new DevExpress.XtraEditors.PanelControl();
            this.lblTicketTitle = new DevExpress.XtraEditors.LabelControl();
            this.gridTicket = new DevExpress.XtraGrid.GridControl();
            this.viewTicket = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.btnAdd = new DevExpress.XtraEditors.SimpleButton();
            this.btnRemove = new DevExpress.XtraEditors.SimpleButton();
            this.panelSummary = new DevExpress.XtraEditors.PanelControl();
            this.lblTotalCaption = new DevExpress.XtraEditors.LabelControl();
            this.lblTotalValue = new DevExpress.XtraEditors.LabelControl();
            this.btnPay = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)(this.panelHeader)).BeginInit();
            this.panelHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.panelTicket)).BeginInit();
            this.panelTicket.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridTicket)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.viewTicket)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelSummary)).BeginInit();
            this.panelSummary.SuspendLayout();
            this.SuspendLayout();
            // 
            // SalesPage
            // 
            this.BackColor = System.Drawing.Color.FromArgb(244, 247, 251);
            this.Controls.Add(this.panelTicket);
            this.Controls.Add(this.panelHeader);
            this.Name = "SalesPage";
            this.Size = new System.Drawing.Size(1100, 700);
            // 
            // panelHeader
            // 
            this.panelHeader.Appearance.BackColor = System.Drawing.Color.White;
            this.panelHeader.Appearance.Options.UseBackColor = true;
            this.panelHeader.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.panelHeader.Controls.Add(this.lblHint);
            this.panelHeader.Controls.Add(this.lblHeading);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Location = new System.Drawing.Point(0, 0);
            this.panelHeader.Padding = new System.Windows.Forms.Padding(18);
            this.panelHeader.Size = new System.Drawing.Size(1100, 88);
            this.panelHeader.TabIndex = 0;
            // 
            // lblHeading
            // 
            this.lblHeading.Appearance.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblHeading.Appearance.Options.UseFont = true;
            this.lblHeading.Location = new System.Drawing.Point(24, 13);
            this.lblHeading.Size = new System.Drawing.Size(165, 30);
            this.lblHeading.Text = "Nouvelle vente";
            // 
            // lblHint
            // 
            this.lblHint.Appearance.ForeColor = System.Drawing.Color.Gray;
            this.lblHint.Appearance.Options.UseForeColor = true;
            this.lblHint.Location = new System.Drawing.Point(26, 49);
            this.lblHint.Size = new System.Drawing.Size(245, 16);
            this.lblHint.Text = "Scannez un article ou ajoutez une ligne au ticket.";
            // 
            // panelTicket
            // 
            this.panelTicket.Appearance.BackColor = System.Drawing.Color.White;
            this.panelTicket.Appearance.Options.UseBackColor = true;
            this.panelTicket.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.panelTicket.Controls.Add(this.panelSummary);
            this.panelTicket.Controls.Add(this.btnRemove);
            this.panelTicket.Controls.Add(this.btnAdd);
            this.panelTicket.Controls.Add(this.gridTicket);
            this.panelTicket.Controls.Add(this.lblTicketTitle);
            this.panelTicket.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelTicket.Location = new System.Drawing.Point(0, 88);
            this.panelTicket.Padding = new System.Windows.Forms.Padding(18);
            this.panelTicket.TabIndex = 1;
            // 
            // lblTicketTitle
            // 
            this.lblTicketTitle.Appearance.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTicketTitle.Appearance.Options.UseFont = true;
            this.lblTicketTitle.Location = new System.Drawing.Point(24, 18);
            this.lblTicketTitle.Size = new System.Drawing.Size(118, 22);
            this.lblTicketTitle.Text = "Ticket en cours";
            // 
            // gridTicket
            // 
            this.gridTicket.Location = new System.Drawing.Point(24, 55);
            this.gridTicket.MainView = this.viewTicket;
            this.gridTicket.Size = new System.Drawing.Size(1000, 390);
            this.gridTicket.TabIndex = 2;
            this.gridTicket.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { this.viewTicket });
            // 
            // viewTicket
            // 
            this.viewTicket.GridControl = this.gridTicket;
            this.viewTicket.Name = "viewTicket";
            this.viewTicket.OptionsView.ShowGroupPanel = false;
            // 
            // btnAdd
            // 
            this.btnAdd.Location = new System.Drawing.Point(24, 465);
            this.btnAdd.Size = new System.Drawing.Size(145, 38);
            this.btnAdd.Text = "Ajouter article";
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnRemove
            // 
            this.btnRemove.Location = new System.Drawing.Point(180, 465);
            this.btnRemove.Size = new System.Drawing.Size(145, 38);
            this.btnRemove.Text = "Retirer ligne";
            this.btnRemove.Click += new System.EventHandler(this.btnRemove_Click);
            // 
            // panelSummary
            // 
            this.panelSummary.Appearance.BackColor = System.Drawing.Color.FromArgb(247, 249, 252);
            this.panelSummary.Appearance.Options.UseBackColor = true;
            this.panelSummary.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.panelSummary.Controls.Add(this.btnPay);
            this.panelSummary.Controls.Add(this.lblTotalValue);
            this.panelSummary.Controls.Add(this.lblTotalCaption);
            this.panelSummary.Location = new System.Drawing.Point(650, 455);
            this.panelSummary.Size = new System.Drawing.Size(375, 105);
            // 
            // lblTotalCaption
            // 
            this.lblTotalCaption.Location = new System.Drawing.Point(18, 16);
            this.lblTotalCaption.Text = "TOTAL À PAYER";
            // 
            // lblTotalValue
            // 
            this.lblTotalValue.Appearance.Font = new System.Drawing.Font("Segoe UI", 19F, System.Drawing.FontStyle.Bold);
            this.lblTotalValue.Appearance.ForeColor = System.Drawing.Color.FromArgb(25, 95, 170);
            this.lblTotalValue.Appearance.Options.UseFont = true;
            this.lblTotalValue.Appearance.Options.UseForeColor = true;
            this.lblTotalValue.Location = new System.Drawing.Point(18, 40);
            this.lblTotalValue.Size = new System.Drawing.Size(110, 34);
            this.lblTotalValue.Text = "0.000 TND";
            // 
            // btnPay
            // 
            this.btnPay.Appearance.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnPay.Appearance.Options.UseFont = true;
            this.btnPay.Location = new System.Drawing.Point(205, 28);
            this.btnPay.Size = new System.Drawing.Size(150, 50);
            this.btnPay.Text = "ENCAISSER";
            this.btnPay.Click += new System.EventHandler(this.btnPay_Click);
            ((System.ComponentModel.ISupportInitialize)(this.panelHeader)).EndInit();
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.panelTicket)).EndInit();
            this.panelTicket.ResumeLayout(false);
            this.panelTicket.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridTicket)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.viewTicket)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelSummary)).EndInit();
            this.panelSummary.ResumeLayout(false);
            this.panelSummary.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}
