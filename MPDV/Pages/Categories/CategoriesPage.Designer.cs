namespace MPDV.Pages.Categories
{
    partial class CategoriesPage
    {
        private System.ComponentModel.IContainer components = null;
        private DevExpress.XtraEditors.PanelControl panelHeader;
        private DevExpress.XtraEditors.LabelControl lblTitle;
        private DevExpress.XtraEditors.LabelControl lblDescription;
        private DevExpress.XtraEditors.SimpleButton btnNew;
        private DevExpress.XtraGrid.GridControl gridCategories;
        private DevExpress.XtraGrid.Views.Grid.GridView viewCategories;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.panelHeader = new DevExpress.XtraEditors.PanelControl();
            this.lblTitle = new DevExpress.XtraEditors.LabelControl();
            this.lblDescription = new DevExpress.XtraEditors.LabelControl();
            this.btnNew = new DevExpress.XtraEditors.SimpleButton();
            this.gridCategories = new DevExpress.XtraGrid.GridControl();
            this.viewCategories = new DevExpress.XtraGrid.Views.Grid.GridView();
            ((System.ComponentModel.ISupportInitialize)(this.panelHeader)).BeginInit();
            this.panelHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridCategories)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.viewCategories)).BeginInit();
            this.SuspendLayout();
            // 
            // CategoriesPage
            // 
            this.BackColor = System.Drawing.Color.FromArgb(244, 247, 251);
            this.Controls.Add(this.gridCategories);
            this.Controls.Add(this.panelHeader);
            this.Name = "CategoriesPage";
            this.Size = new System.Drawing.Size(1100, 700);
            // 
            // panelHeader
            // 
            this.panelHeader.Appearance.BackColor = System.Drawing.Color.White;
            this.panelHeader.Appearance.Options.UseBackColor = true;
            this.panelHeader.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.panelHeader.Controls.Add(this.btnNew);
            this.panelHeader.Controls.Add(this.lblDescription);
            this.panelHeader.Controls.Add(this.lblTitle);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Location = new System.Drawing.Point(0, 0);
            this.panelHeader.Size = new System.Drawing.Size(1100, 112);
            this.panelHeader.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.Appearance.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Appearance.Options.UseFont = true;
            this.lblTitle.Location = new System.Drawing.Point(24, 15);
            this.lblTitle.Size = new System.Drawing.Size(180, 31);
            this.lblTitle.Text = "Groupes & catégories";
            // 
            // lblDescription
            // 
            this.lblDescription.Appearance.ForeColor = System.Drawing.Color.Gray;
            this.lblDescription.Appearance.Options.UseForeColor = true;
            this.lblDescription.Location = new System.Drawing.Point(26, 55);
            this.lblDescription.Size = new System.Drawing.Size(300, 16);
            this.lblDescription.Text = "Organisez les produits par familles et catégories.";
            // 
            // btnNew
            // 
            this.btnNew.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnNew.Location = new System.Drawing.Point(920, 28);
            this.btnNew.Size = new System.Drawing.Size(155, 42);
            this.btnNew.Text = "+ Nouveau groupe";
            this.btnNew.Click += new System.EventHandler(this.btnNew_Click);
            // 
            // gridCategories
            // 
            this.gridCategories.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridCategories.MainView = this.viewCategories;
            this.gridCategories.Location = new System.Drawing.Point(0, 112);
            this.gridCategories.TabIndex = 1;
            this.gridCategories.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { this.viewCategories });
            // 
            // viewCategories
            // 
            this.viewCategories.GridControl = this.gridCategories;
            this.viewCategories.Name = "viewCategories";
            this.viewCategories.OptionsView.ShowGroupPanel = false;
            ((System.ComponentModel.ISupportInitialize)(this.panelHeader)).EndInit();
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridCategories)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.viewCategories)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
