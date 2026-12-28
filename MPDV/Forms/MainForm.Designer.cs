namespace MPDV.Forms
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;
        private DevExpress.XtraEditors.PanelControl panelSidebar;
        private DevExpress.XtraEditors.PanelControl panelBrand;
        private DevExpress.XtraEditors.PanelControl panelTop;
        private DevExpress.XtraEditors.PanelControl panelContent;
        private DevExpress.XtraEditors.LabelControl lblLogo;
        private DevExpress.XtraEditors.LabelControl lblLogoCaption;
        private DevExpress.XtraEditors.LabelControl lblPageTitle;
        private DevExpress.XtraEditors.LabelControl lblBreadcrumb;
        private DevExpress.XtraEditors.LabelControl lblTheme;
        private DevExpress.XtraEditors.ComboBoxEdit cmbTheme;
        private DevExpress.XtraEditors.SimpleButton btnExit;
        private DevExpress.XtraBars.Navigation.AccordionControl accordionNavigation;
        private DevExpress.XtraBars.Navigation.AccordionControlElement navSales;
        private DevExpress.XtraBars.Navigation.AccordionControlElement navProducts;
        private DevExpress.XtraBars.Navigation.AccordionControlElement navCategories;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.panelSidebar = new DevExpress.XtraEditors.PanelControl();
            this.panelBrand = new DevExpress.XtraEditors.PanelControl();
            this.lblLogo = new DevExpress.XtraEditors.LabelControl();
            this.lblLogoCaption = new DevExpress.XtraEditors.LabelControl();
            this.accordionNavigation = new DevExpress.XtraBars.Navigation.AccordionControl();
            this.navSales = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            this.navProducts = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            this.navCategories = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            this.btnExit = new DevExpress.XtraEditors.SimpleButton();
            this.panelTop = new DevExpress.XtraEditors.PanelControl();
            this.lblTheme = new DevExpress.XtraEditors.LabelControl();
            this.cmbTheme = new DevExpress.XtraEditors.ComboBoxEdit();
            this.lblBreadcrumb = new DevExpress.XtraEditors.LabelControl();
            this.lblPageTitle = new DevExpress.XtraEditors.LabelControl();
            this.panelContent = new DevExpress.XtraEditors.PanelControl();
            ((System.ComponentModel.ISupportInitialize)(this.panelSidebar)).BeginInit();
            this.panelSidebar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.panelBrand)).BeginInit();
            this.panelBrand.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.accordionNavigation)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelTop)).BeginInit();
            this.panelTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cmbTheme.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelContent)).BeginInit();
            this.SuspendLayout();
            // 
            // MainForm
            // 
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
            this.panelSidebar.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.panelSidebar.Controls.Add(this.accordionNavigation);
            this.panelSidebar.Controls.Add(this.btnExit);
            this.panelSidebar.Controls.Add(this.panelBrand);
            this.panelSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelSidebar.Name = "panelSidebar";
            this.panelSidebar.Size = new System.Drawing.Size(255, 861);
            this.panelSidebar.TabIndex = 0;
            // 
            // panelBrand
            // 
            this.panelBrand.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.panelBrand.Controls.Add(this.lblLogoCaption);
            this.panelBrand.Controls.Add(this.lblLogo);
            this.panelBrand.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelBrand.Name = "panelBrand";
            this.panelBrand.Size = new System.Drawing.Size(255, 112);
            this.panelBrand.TabIndex = 0;
            // 
            // lblLogo
            // 
            this.lblLogo.Appearance.Font = new System.Drawing.Font("Segoe UI", 25F, System.Drawing.FontStyle.Bold);
            this.lblLogo.Appearance.Options.UseFont = true;
            this.lblLogo.Location = new System.Drawing.Point(24, 18);
            this.lblLogo.Name = "lblLogo";
            this.lblLogo.Size = new System.Drawing.Size(128, 45);
            this.lblLogo.TabIndex = 0;
            this.lblLogo.Text = "MPDV";
            // 
            // lblLogoCaption
            // 
            this.lblLogoCaption.Location = new System.Drawing.Point(27, 67);
            this.lblLogoCaption.Name = "lblLogoCaption";
            this.lblLogoCaption.Size = new System.Drawing.Size(148, 16);
            this.lblLogoCaption.TabIndex = 1;
            this.lblLogoCaption.Text = "GESTION COMMERCIALE";
            // 
            // accordionNavigation
            // 
            this.accordionNavigation.Dock = System.Windows.Forms.DockStyle.Fill;
            this.accordionNavigation.Elements.AddRange(new DevExpress.XtraBars.Navigation.AccordionControlElement[] {
                this.navSales, this.navProducts, this.navCategories });
            this.accordionNavigation.Name = "accordionNavigation";
            this.accordionNavigation.ScrollBarMode = DevExpress.XtraBars.Navigation.ScrollBarMode.Auto;
            this.accordionNavigation.TabIndex = 1;
            this.accordionNavigation.ElementClick += new DevExpress.XtraBars.Navigation.ElementClickEventHandler(this.accordionNavigation_ElementClick);
            // 
            // navSales
            // 
            this.navSales.Name = "navSales";
            this.navSales.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item;
            this.navSales.Text = "Point de vente";
            // 
            // navProducts
            // 
            this.navProducts.Name = "navProducts";
            this.navProducts.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item;
            this.navProducts.Text = "Produits";
            // 
            // navCategories
            // 
            this.navCategories.Name = "navCategories";
            this.navCategories.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item;
            this.navCategories.Text = "Groupes & catégories";
            // 
            // btnExit
            // 
            this.btnExit.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(251, 48);
            this.btnExit.TabIndex = 2;
            this.btnExit.Text = "Quitter";
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // panelTop
            // 
            this.panelTop.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.panelTop.Controls.Add(this.lblTheme);
            this.panelTop.Controls.Add(this.cmbTheme);
            this.panelTop.Controls.Add(this.lblBreadcrumb);
            this.panelTop.Controls.Add(this.lblPageTitle);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Name = "panelTop";
            this.panelTop.Size = new System.Drawing.Size(1179, 105);
            this.panelTop.TabIndex = 1;
            // 
            // lblPageTitle
            // 
            this.lblPageTitle.Appearance.Font = new System.Drawing.Font("Segoe UI", 19F, System.Drawing.FontStyle.Bold);
            this.lblPageTitle.Appearance.Options.UseFont = true;
            this.lblPageTitle.Location = new System.Drawing.Point(30, 15);
            this.lblPageTitle.Name = "lblPageTitle";
            this.lblPageTitle.Size = new System.Drawing.Size(150, 34);
            this.lblPageTitle.TabIndex = 0;
            this.lblPageTitle.Text = "Point de vente";
            // 
            // lblBreadcrumb
            // 
            this.lblBreadcrumb.Location = new System.Drawing.Point(33, 58);
            this.lblBreadcrumb.Name = "lblBreadcrumb";
            this.lblBreadcrumb.Size = new System.Drawing.Size(120, 16);
            this.lblBreadcrumb.TabIndex = 1;
            this.lblBreadcrumb.Text = "MPDV / VENTES";
            // 
            // lblTheme
            // 
            this.lblTheme.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.lblTheme.Location = new System.Drawing.Point(850, 24);
            this.lblTheme.Name = "lblTheme";
            this.lblTheme.Size = new System.Drawing.Size(39, 16);
            this.lblTheme.TabIndex = 2;
            this.lblTheme.Text = "Thème";
            // 
            // cmbTheme
            // 
            this.cmbTheme.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.cmbTheme.Location = new System.Drawing.Point(900, 20);
            this.cmbTheme.Name = "cmbTheme";
            this.cmbTheme.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
                new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            this.cmbTheme.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            this.cmbTheme.Size = new System.Drawing.Size(245, 22);
            this.cmbTheme.TabIndex = 3;
            // 
            // panelContent
            // 
            this.panelContent.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.panelContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelContent.Name = "panelContent";
            this.panelContent.Padding = new System.Windows.Forms.Padding(20);
            this.panelContent.TabIndex = 2;
            // 
            // final layout
            // 
            ((System.ComponentModel.ISupportInitialize)(this.panelSidebar)).EndInit();
            this.panelSidebar.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.panelBrand)).EndInit();
            this.panelBrand.ResumeLayout(false);
            this.panelBrand.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.accordionNavigation)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelTop)).EndInit();
            this.panelTop.ResumeLayout(false);
            this.panelTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cmbTheme.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelContent)).EndInit();
            this.ResumeLayout(false);
        }
    }
}