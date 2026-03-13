using System.Windows.Forms;
using DevExpress.XtraEditors;
using System.Drawing;

namespace EF_ClothingProject
{
    partial class ProductForm
    {
        private System.ComponentModel.IContainer components = null;

        private LabelControl lblTitle, lblId, lblName, lblVendor, lblDescription, lblScale, lblStock, lblBuyPrice, lblMSRP;
        private TextEdit txtId, txtName, txtVendor, txtDescription, txtScale, txtQtyInStock, txtBuyPrice, txtMSRP;
        private SimpleButton btnSave, btnDelete;
        private Panel panelButtons;

        private int startY = 60;
        private int spacing = 35;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();

            SuspendLayout();

            // Title
            lblTitle = new LabelControl();
            lblTitle.Appearance.Font = new Font("Tahoma", 16F, FontStyle.Bold);
            lblTitle.Location = new Point(160, 15);
            lblTitle.Text = "Product Form";
            Controls.Add(lblTitle);

            // Labels
            lblId = new LabelControl();
            lblName = new LabelControl();
            lblVendor = new LabelControl();
            lblDescription = new LabelControl();
            lblScale = new LabelControl();
            lblStock = new LabelControl();
            lblBuyPrice = new LabelControl();
            lblMSRP = new LabelControl();

            // Textboxes
            txtId = new TextEdit();
            txtName = new TextEdit();
            txtVendor = new TextEdit();
            txtDescription = new TextEdit();
            txtScale = new TextEdit();
            txtQtyInStock = new TextEdit();
            txtBuyPrice = new TextEdit();
            txtMSRP = new TextEdit();

            SetupField(lblId, txtId, "ID");
            txtId.Enabled = false;

            SetupField(lblName, txtName, "Name");
            SetupField(lblVendor, txtVendor, "Vendor");
            SetupField(lblDescription, txtDescription, "Description");
            SetupField(lblScale, txtScale, "Size");
            SetupField(lblStock, txtQtyInStock, "Qty in Stock");
            SetupField(lblBuyPrice, txtBuyPrice, "Buy Price");
            SetupField(lblMSRP, txtMSRP, "Selling Price");

            // Buttons Panel
            panelButtons = new Panel();
            panelButtons.Location = new Point(150, startY + 10);
            panelButtons.Size = new Size(260, 40);

            btnSave = new SimpleButton();
            btnSave.Text = "Save";
            btnSave.Size = new Size(120, 30);
            btnSave.Appearance.BackColor = Color.LightGreen;
            btnSave.Appearance.Options.UseBackColor = true;
            btnSave.Click += btnSave_Click;

            btnDelete = new SimpleButton();
            btnDelete.Text = "Delete";
            btnDelete.Size = new Size(120, 30);
            btnDelete.Location = new Point(130, 0);
            btnDelete.Appearance.BackColor = Color.IndianRed;
            btnDelete.Appearance.Options.UseBackColor = true;
            btnDelete.Click += btnDelete_Click;

            panelButtons.Controls.Add(btnSave);
            panelButtons.Controls.Add(btnDelete);

            Controls.Add(panelButtons);

            // Form
            ClientSize = new Size(480, startY + 80);
            Text = "ProductForm";

            ResumeLayout(false);
        }

        private void SetupField(LabelControl lbl, TextEdit txt, string text)
        {
            lbl.Location = new Point(50, startY);
            lbl.Size = new Size(100, 20);
            lbl.Text = text;

            txt.Location = new Point(150, startY);
            txt.Size = new Size(250, 22);

            Controls.Add(lbl);
            Controls.Add(txt);

            startY += spacing;
        }
    }
}