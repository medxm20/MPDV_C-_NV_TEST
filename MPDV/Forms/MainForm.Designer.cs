namespace MPDV.Forms
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;
        private DevExpress.XtraEditors.PanelControl panelSidebar;
        private DevExpress.XtraEditors.PanelControl panelTop;
        private DevExpress.XtraEditors.PanelControl panelContent;
        private DevExpress.XtraEditors.LabelControl lblLogo;
        private DevExpress.XtraEditors.LabelControl lblLogoCaption;
        private DevExpress.XtraEditors.LabelControl lblPageTitle;
        private DevExpress.XtraEditors.LabelControl lblBreadcrumb;
        private DevExpress.XtraEditors.SimpleButton btnSales;
        private DevExpress.XtraEditors.SimpleButton btnProducts;
        private DevExpress.XtraEditors.SimpleButton btnCategories;
        private DevExpress.XtraEditors.SimpleButton btnExit;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.panelSidebar = new DevExpress.XtraEditors.PanelControl();
            this.panelTop = new DevExpress.XtraEditors.PanelControl();
            this.panelContent = new DevExpress.XtraEditors.PanelControl();
            this.lblLogo = new DevExpress.XtraEditors.LabelControl();
            this.lblLogoCaption = new DevExpress.XtraEditors.LabelControl();
            this.lblPageTitle = new DevExpress.XtraEditors.LabelControl();
            this.lblBreadcrumb = new DevExpress.XtraEditors.LabelControl();
            this.btnSales = new DevExpress.XtraEditors.SimpleButton();
            this.btnProducts = new DevExpress.XtraEditors.SimpleButton();
            this.btnCategories = new DevExpress.XtraEditors.SimpleButton();
            this.btnExit = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)(this.panelSidebar)).BeginInit();
            this.panelSidebar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.panelTop)).BeginInit();
            this.panelTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.panelContent)).BeginInit();
            this.SuspendLayout();
            // 
            // MainForm
            // 
            this.Appearance.BackColor = System.Drawing.Color.FromArgb(244, 247, 251);
            this.Appearance.Options.UseBackColor = true;
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1440, 900);
            this.Controls.Add(this.panelContent);
            this.Controls.Add(this.panelTop);
            this.Controls.Add(this.panelSidebar);
            this.MinimumSize = new System.Drawing.Size(1180, 720);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "MPDV | Gestion commerciale";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            // 
            // panelSidebar
            // 
            this.panelSidebar.Appearance.BackColor = System.Drawing.Color.FromArgb(25, 43, 75);
            this.panelSidebar.Appearance.Options.UseBackColor = true;
            this.panelSidebar.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.panelSidebar.Controls.Add(this.btnExit);
            this.panelSidebar.Controls.Add(this.btnCategories);
            this.panelSidebar.Controls.Add(this.btnProducts);
            this.panelSidebar.Controls.Add(this.btnSales);
            this.panelSidebar.Controls.Add(this.lblLogoCaption);
            this.panelSidebar.Controls.Add(this.lblLogo);
            this.panelSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelSidebar.Location = new System.Drawing.Point(0, 0);
            this.panelSidebar.Name = "panelSidebar";
            this.panelSidebar.Size = new System.Drawing.Size(245, 861);
            this.panelSidebar.TabIndex = 0;
            // 
            // lblLogo
            // 
            this.lblLogo.Appearance.Font = new System.Drawing.Font("Segoe UI", 25F, System.Drawing.FontStyle.Bold);
            this.lblLogo.Appearance.ForeColor = System.Drawing.Color.White;
            this.lblLogo.Appearance.Options.UseFont = true;
            this.lblLogo.Appearance.Options.UseForeColor = true;
            this.lblLogo.Location = new System.Drawing.Point(28, 34);
            this.lblLogo.Name = "lblLogo";
            this.lblLogo.Size = new System.Drawing.Size(128, 45);
            this.lblLogo.TabIndex = 0;
            this.lblLogo.Text = "MPDV";
            // 
            // lblLogoCaption
            // 
            this.lblLogoCaption.Appearance.ForeColor = System.Drawing.Color.FromArgb(177, 194, 218);
            this.lblLogoCaption.Appearance.Options.UseForeColor = true;
            this.lblLogoCaption.Location = new System.Drawing.Point(31, 81);
            this.lblLogoCaption.Name = "lblLogoCaption";
            this.lblLogoCaption.Size = new System.Drawing.Size(148, 16);
            this.lblLogoCaption.TabIndex = 1;
            this.lblLogoCaption.Text = "GESTION COMMERCIALE";
            // 
            // btnSales
            // 
            this.btnSales.Appearance.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnSales.Appearance.ForeColor = System.Drawing.Color.White;
            this.btnSales.Appearance.Options.UseFont = true;
            this.btnSales.Appearance.Options.UseForeColor = true;
            this.btnSales.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.btnSales.Location = new System.Drawing.Point(14, 155);
            this.btnSales.Name = "btnSales";
            this.btnSales.Size = new System.Drawing.Size(217, 48);
            this.btnSales.TabIndex = 2;
            this.btnSales.Text = "   ▣   Point de vente";
            this.btnSales.Click += new System.EventHandler(this.btnSales_Click);
            // 
            // btnProducts
            // 
            this.btnProducts.Appearance.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnProducts.Appearance.ForeColor = System.Drawing.Color.FromArgb(210, 220, 235);
            this.btnProducts.Appearance.Options.UseFont = true;
            this.btnProducts.Appearance.Options.UseForeColor = true;
            this.btnProducts.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.btnProducts.Location = new System.Drawing.Point(14, 210);
            this.btnProducts.Name = "btnProducts";
            this.btnProducts.Size = new System.Drawing.Size(217, 48);
            this.btnProducts.TabIndex = 3;
            this.btnProducts.Text = "   ▦   Produits";
            this.btnProducts.Click += new System.EventHandler(this.btnProducts_Click);
            // 
            // btnCategories
            // 
            this.btnCategories.Appearance.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnCategories.Appearance.ForeColor = System.Drawing.Color.FromArgb(210, 220, 235);
            this.btnCategories.Appearance.Options.UseFont = true;
            this.btnCategories.Appearance.Options.UseForeColor = true;
            this.btnCategories.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.btnCategories.Location = new System.Drawing.Point(14, 265);
            this.btnCategories.Name = "btnCategories";
            this.btnCategories.Size = new System.Drawing.Size(217, 48);
            this.btnCategories.TabIndex = 4;
            this.btnCategories.Text = "   ◈   Groupes & catégories";
            this.btnCategories.Click += new System.EventHandler(this.btnCategories_Click);
            // 
            // btnExit
            // 
            this.btnExit.Appearance.ForeColor = System.Drawing.Color.FromArgb(210, 220, 235);
            this.btnExit.Appearance.Options.UseForeColor = true;
            this.btnExit.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.btnExit.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btnExit.Location = new System.Drawing.Point(2, 812);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(241, 47);
            this.btnExit.TabIndex = 5;
            this.btnExit.Text = "   Quitter";
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // panelTop
            // 
            this.panelTop.Appearance.BackColor = System.Drawing.Color.White;
            this.panelTop.Appearance.Options.UseBackColor = true;
            this.panelTop.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.panelTop.Controls.Add(this.lblBreadcrumb);
            this.panelTop.Controls.Add(this.lblPageTitle);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Location = new System.Drawing.Point(245, 0);
            this.panelTop.Name = "panelTop";
            this.panelTop.Size = new System.Drawing.Size(1179, 105);
            this.panelTop.TabIndex = 1;
            // 
            // lblPageTitle
            // 
            this.lblPageTitle.Appearance.Font = new System.Drawing.Font("Segoe UI", 19F, System.Drawing.FontStyle.Bold);
            this.lblPageTitle.Appearance.ForeColor = System.Drawing.Color.FromArgb(35, 49, 72);
            this.lblPageTitle.Appearance.Options.UseFont = true;
            this.lblPageTitle.Appearance.Options.UseForeColor = true;
            this.lblPageTitle.Location = new System.Drawing.Point(35, 16);
            this.lblPageTitle.Name = "lblPageTitle";
            this.lblPageTitle.Size = new System.Drawing.Size(150, 34);
            this.lblPageTitle.TabIndex = 0;
            this.lblPageTitle.Text = "Point de vente";
            // 
            // lblBreadcrumb
            // 
            this.lblBreadcrumb.Appearance.ForeColor = System.Drawing.Color.Gray;
            this.lblBreadcrumb.Appearance.Options.UseForeColor = true;
            this.lblBreadcrumb.Location = new System.Drawing.Point(38, 59);
            this.lblBreadcrumb.Name = "lblBreadcrumb";
            this.lblBreadcrumb.Size = new System.Drawing.Size(120, 16);
            this.lblBreadcrumb.TabIndex = 1;
            this.lblBreadcrumb.Text = "MPDV / SALES";
            // 
            // panelContent
            // 
            this.panelContent.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.panelContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelContent.Location = new System.Drawing.Point(245, 105);
            this.panelContent.Name = "panelContent";
            this.panelContent.Padding = new System.Windows.Forms.Padding(22);
            this.panelContent.Size = new System.Drawing.Size(1179, 756);
            this.panelContent.TabIndex = 2;
            ((System.ComponentModel.ISupportInitialize)(this.panelSidebar)).EndInit();
            this.panelSidebar.ResumeLayout(false);
            this.panelSidebar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.panelTop)).EndInit();
            this.panelTop.ResumeLayout(false);
            this.panelTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.panelContent)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
