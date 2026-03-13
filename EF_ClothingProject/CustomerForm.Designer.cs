using DevExpress.XtraEditors;
using System.Drawing;
using System.Windows.Forms;

namespace EF_ClothingProject
{
    partial class CustomerForm
    {
        private System.ComponentModel.IContainer components = null;
        private SimpleButton save;
        private SimpleButton delete;
        private LabelControl labelTitle, labelId, labelName, labelPhone, labelAddress, labelCountry, labelCity;
        private TextEdit id, name, phone, address, country, city;
        private Panel panelButtons;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            save = new SimpleButton();
            delete = new SimpleButton();
            labelTitle = new LabelControl();
            labelId = new LabelControl();
            labelName = new LabelControl();
            labelPhone = new LabelControl();
            labelAddress = new LabelControl();
            labelCountry = new LabelControl();
            labelCity = new LabelControl();
            id = new TextEdit();
            name = new TextEdit();
            phone = new TextEdit();
            address = new TextEdit();
            country = new TextEdit();
            city = new TextEdit();
            panelButtons = new Panel();

            ((System.ComponentModel.ISupportInitialize)id.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)name.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)phone.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)address.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)country.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)city.Properties).BeginInit();
            SuspendLayout();

            labelTitle.Text = "Customer Form";
            labelTitle.Appearance.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            labelTitle.Location = new Point(200, 20);

            labelId.Text = "ID";
            labelId.Location = new Point(50, 80);
            id.Location = new Point(150, 75);
            id.Size = new Size(300, 28);
            id.Enabled = false;

            labelName.Text = "Name";
            labelName.Location = new Point(50, 120);
            name.Location = new Point(150, 115);
            name.Size = new Size(300, 28);

            labelPhone.Text = "Phone";
            labelPhone.Location = new Point(50, 160);
            phone.Location = new Point(150, 155);
            phone.Size = new Size(300, 28);

            labelAddress.Text = "Address";
            labelAddress.Location = new Point(50, 200);
            address.Location = new Point(150, 195);
            address.Size = new Size(300, 28);

            labelCountry.Text = "Country";
            labelCountry.Location = new Point(50, 240);
            country.Location = new Point(150, 235);
            country.Size = new Size(300, 28);

            labelCity.Text = "City";
            labelCity.Location = new Point(50, 280);
            city.Location = new Point(150, 275);
            city.Size = new Size(300, 28);

            panelButtons.Location = new Point(150, 320);
            panelButtons.Size = new Size(300, 50);

            save.Text = "Save";
            save.Size = new Size(140, 40);
            save.Appearance.BackColor = Color.FromArgb(0, 120, 215);
            save.Appearance.ForeColor = Color.White;
            save.Click += save_Click;

            delete.Text = "Delete";
            delete.Size = new Size(140, 40);
            delete.Location = new Point(160, 0);
            delete.Appearance.BackColor = Color.FromArgb(220, 53, 69);
            delete.Appearance.ForeColor = Color.White;
            delete.Click += delete_Click;

            panelButtons.Controls.Add(save);
            panelButtons.Controls.Add(delete);

            Controls.Add(labelTitle);
            Controls.Add(labelId);
            Controls.Add(id);
            Controls.Add(labelName);
            Controls.Add(name);
            Controls.Add(labelPhone);
            Controls.Add(phone);
            Controls.Add(labelAddress);
            Controls.Add(address);
            Controls.Add(labelCountry);
            Controls.Add(country);
            Controls.Add(labelCity);
            Controls.Add(city);
            Controls.Add(panelButtons);

            ClientSize = new Size(550, 420);
            Text = "CustomerForm";
            ((System.ComponentModel.ISupportInitialize)id.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)name.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)phone.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)address.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)country.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)city.Properties).EndInit();
            ResumeLayout(false);
        }
    }
}