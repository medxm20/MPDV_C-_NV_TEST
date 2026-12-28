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
            if (disposing && components != null) components.Dispose();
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
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "MPDV | نظام إدارة المتجر";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            // 
            // panelSidebar
            // 
            this.panelSidebar.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.panelSidebar.Controls.Add(this.accordionNavigation);
            this.panelSidebar.Controls.Add(this.btnExit);
            this.panelSidebar.Controls.Add(this.panelBrand);
            this.panelSidebar.Dock = System.Windows.Forms.DockStyle.Right;
            this.panelSidebar.Size = new System.Drawing.Size(260, 861);
            this.panelSidebar.TabIndex = 0;
            // 
            // panelBrand
            // 
            this.panelBrand.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.panelBrand.Controls.Add(this.lblLogoCaption);
            this.panelBrand.Controls.Add(this.lblLogo);
            this.panelBrand.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelBrand.Size = new System.Drawing.Size(260, 118);
            this.panelBrand.TabIndex = 0;
            // 
            // lblLogo
            // 
            this.lblLogo.Appearance.Font = new System.Drawing.Font("Segoe UI", 25F, System.Drawing.FontStyle.Bold);
            this.lblLogo.Appearance.Options.UseFont = true;
            this.lblLogo.Location = new System.Drawing.Point(25, 17);
            this.lblLogo.Size = new System.Drawing.Size(90, 45);
            this.lblLogo.Text = "MPDV";
            // 
            // lblLogoCaption
            // 
            this.lblLogoCaption.Location = new System.Drawing.Point(28, 70);
            this.lblLogoCaption.Text = "إدارة المتجر ونقاط البيع";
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
            this.navSales.Text = "نقطة البيع";
            // 
            // navProducts
            // 
            this.navProducts.Name = "navProducts";
            this.navProducts.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item;
            this.navProducts.Text = "المنتجات";
            // 
            // navCategories
            // 
            this.navCategories.Name = "navCategories";
            this.navCategories.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item;
            this.navCategories.Text = "المجموعات والتصنيفات";
            // 
            // btnExit
            // 
            this.btnExit.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(256, 48);
            this.btnExit.TabIndex = 2;
            this.btnExit.Text = "تسجيل الخروج";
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
            this.panelTop.Size = new System.Drawing.Size(1180, 112);
            this.panelTop.TabIndex = 1;
            // 
            // lblPageTitle
            // 
            this.lblPageTitle.Appearance.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblPageTitle.Appearance.Options.UseFont = true;
            this.lblPageTitle.Location = new System.Drawing.Point(30, 15);
            this.lblPageTitle.Size = new System.Drawing.Size(110, 36);
            this.lblPageTitle.Text = "نقطة البيع";
            // 
            // lblBreadcrumb
            // 
            this.lblBreadcrumb.Location = new System.Drawing.Point(33, 62);
            this.lblBreadcrumb.Text = "MPDV / المبيعات";
            // 
            // lblTheme
            // 
            this.lblTheme.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            this.lblTheme.Location = new System.Drawing.Point(700, 27);
            this.lblTheme.Text = "المظهر";
            // 
            // cmbTheme
            // 
            this.cmbTheme.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            this.cmbTheme.Location = new System.Drawing.Point(755, 22);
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
            // finish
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