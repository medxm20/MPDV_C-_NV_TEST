namespace MPDV.Pages.Categories
{
    partial class CategoriesPage
    {
        private System.ComponentModel.IContainer components = null;
        private DevExpress.XtraEditors.PanelControl panelHeader;
        private DevExpress.XtraEditors.LabelControl lblTitle;
        private DevExpress.XtraEditors.LabelControl lblDescription;
        private DevExpress.XtraEditors.TextEdit txtSearch;
        private DevExpress.XtraEditors.SimpleButton btnNew;
        private DevExpress.XtraGrid.GridControl gridCategories;
        private DevExpress.XtraGrid.Views.Grid.GridView viewCategories;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.panelHeader = new DevExpress.XtraEditors.PanelControl();
            this.lblTitle = new DevExpress.XtraEditors.LabelControl();
            this.lblDescription = new DevExpress.XtraEditors.LabelControl();
            this.txtSearch = new DevExpress.XtraEditors.TextEdit();
            this.btnNew = new DevExpress.XtraEditors.SimpleButton();
            this.gridCategories = new DevExpress.XtraGrid.GridControl();
            this.viewCategories = new DevExpress.XtraGrid.Views.Grid.GridView();
            ((System.ComponentModel.ISupportInitialize)(this.panelHeader)).BeginInit();
            this.panelHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtSearch.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridCategories)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.viewCategories)).BeginInit();
            this.SuspendLayout();
            // 
            // CategoriesPage
            // 
            this.Controls.Add(this.gridCategories);
            this.Controls.Add(this.panelHeader);
            this.Name = "CategoriesPage";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.Size = new System.Drawing.Size(1200, 760);
            // 
            // panelHeader
            // 
            this.panelHeader.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.panelHeader.Controls.Add(this.btnNew);
            this.panelHeader.Controls.Add(this.txtSearch);
            this.panelHeader.Controls.Add(this.lblDescription);
            this.panelHeader.Controls.Add(this.lblTitle);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Size = new System.Drawing.Size(1200, 126);
            this.panelHeader.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.Appearance.Font = new System.Drawing.Font("Segoe UI", 19F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Appearance.Options.UseFont = true;
            this.lblTitle.Location = new System.Drawing.Point(24, 15);
            this.lblTitle.Size = new System.Drawing.Size(180, 35);
            this.lblTitle.Text = "المجموعات والتصنيفات";
            // 
            // lblDescription
            // 
            this.lblDescription.Location = new System.Drawing.Point(26, 57);
            this.lblDescription.Size = new System.Drawing.Size(320, 18);
            this.lblDescription.Text = "تنظيم المنتجات ضمن مجموعات واضحة وسهلة الإدارة.";
            // 
            // txtSearch
            // 
            this.txtSearch.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.txtSearch.Location = new System.Drawing.Point(650, 35);
            this.txtSearch.Properties.NullValuePrompt = "ابحث عن مجموعة...";
            this.txtSearch.Properties.NullValuePromptShowForEmptyValue = true;
            this.txtSearch.Size = new System.Drawing.Size(260, 30);
            this.txtSearch.TabIndex = 2;
            this.txtSearch.EditValueChanged += new System.EventHandler(this.txtSearch_EditValueChanged);
            // 
            // btnNew
            // 
            this.btnNew.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnNew.Location = new System.Drawing.Point(930, 31);
            this.btnNew.Size = new System.Drawing.Size(180, 40);
            this.btnNew.Text = "إضافة مجموعة";
            this.btnNew.Click += new System.EventHandler(this.btnNew_Click);
            // 
            // gridCategories
            // 
            this.gridCategories.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridCategories.MainView = this.viewCategories;
            this.gridCategories.Name = "gridCategories";
            this.gridCategories.TabIndex = 1;
            this.gridCategories.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { this.viewCategories });
            // 
            // viewCategories
            // 
            this.viewCategories.GridControl = this.gridCategories;
            this.viewCategories.Name = "viewCategories";
            this.viewCategories.OptionsView.ShowGroupPanel = false;
            // 
            // finish
            // 
            ((System.ComponentModel.ISupportInitialize)(this.panelHeader)).EndInit();
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtSearch.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridCategories)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.viewCategories)).EndInit();
            this.ResumeLayout(false);
        }
    }
}