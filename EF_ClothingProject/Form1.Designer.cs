namespace EF_ClothingProject
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private DevExpress.XtraGrid.GridControl gridControl1;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView1;
        private DevExpress.XtraEditors.SimpleButton btnAddProduct;
        private DevExpress.XtraEditors.SimpleButton btnAddCustomer;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private DevExpress.XtraNavBar.NavBarControl navBarControl1;
        private DevExpress.XtraNavBar.NavBarGroup navBarGroup1;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            gridControl1 = new DevExpress.XtraGrid.GridControl();
            gridView1 = new DevExpress.XtraGrid.Views.Grid.GridView();
            btnAddProduct = new DevExpress.XtraEditors.SimpleButton();
            btnAddCustomer = new DevExpress.XtraEditors.SimpleButton();
            contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(components);
            backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            navBarControl1 = new DevExpress.XtraNavBar.NavBarControl();
            navBarGroup1 = new DevExpress.XtraNavBar.NavBarGroup();

            ((System.ComponentModel.ISupportInitialize)gridControl1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridView1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)navBarControl1).BeginInit();
            SuspendLayout();

            navBarControl1.ActiveGroup = navBarGroup1;
            navBarControl1.Groups.AddRange(new DevExpress.XtraNavBar.NavBarGroup[] { navBarGroup1 });
            navBarControl1.Dock = System.Windows.Forms.DockStyle.Left;
            navBarControl1.Width = 200;
            navBarControl1.TabIndex = 20;
            navBarControl1.Text = "navBarControl1";

            gridControl1.MainView = gridView1;
            gridControl1.Name = "gridControl1";
            gridControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            gridControl1.TabIndex = 0;
            gridControl1.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { gridView1 });

            gridView1.GridControl = gridControl1;
            gridView1.Name = "gridView1";

            btnAddProduct.Cursor = System.Windows.Forms.Cursors.Hand;
            btnAddProduct.Size = new System.Drawing.Size(118, 44);
            btnAddProduct.TabIndex = 18;
            btnAddProduct.Text = "Add Product";
            btnAddProduct.Click += btnAddProduct_Click;

            btnAddCustomer.Cursor = System.Windows.Forms.Cursors.Hand;
            btnAddCustomer.Size = new System.Drawing.Size(111, 47);
            btnAddCustomer.TabIndex = 19;
            btnAddCustomer.Text = "Add Customer";
            btnAddCustomer.Click += btnAddCustomer_Click;

            AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(1195, 734);

            Controls.Add(gridControl1);
            Controls.Add(navBarControl1);

            Margin = new System.Windows.Forms.Padding(4);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;

            ((System.ComponentModel.ISupportInitialize)gridControl1).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridView1).EndInit();
            ((System.ComponentModel.ISupportInitialize)navBarControl1).EndInit();
            ResumeLayout(false);
        }
    }
}