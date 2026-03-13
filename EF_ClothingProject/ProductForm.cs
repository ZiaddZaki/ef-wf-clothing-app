using System;
using System.Linq;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using EF_ClothingProject.Data.Context;
using EF_ClothingProject.Model;

namespace EF_ClothingProject
{
    public partial class ProductForm : XtraForm
    {
        private readonly MyDbContext _db = new MyDbContext();
        private readonly Guid? _clothingId;

        public ProductForm(Guid? clothingId = null)
        {
            InitializeComponent();
            _clothingId = clothingId;
            this.Load += ProductForm_Load;
        }

        private void ProductForm_Load(object sender, EventArgs e)
        {
            if (_clothingId != null)
            {
                var clothing = _db.Clothings.FirstOrDefault(p => p.Id == _clothingId);

                if (clothing != null)
                {
                    txtId.Text = clothing.Id.ToString();
                    txtName.Text = clothing.Name;
                    txtVendor.Text = clothing.Brand;
                    txtDescription.Text = clothing.Description;
                    txtScale.Text = clothing.Size;
                    txtQtyInStock.Text = clothing.QtyInStock.ToString();
                    txtBuyPrice.Text = clothing.BuyPrice.ToString();
                    txtMSRP.Text = clothing.SellingPrice;
                }
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (_clothingId.HasValue)
                {
                    var clothing = _db.Clothings.FirstOrDefault(p => p.Id == _clothingId);

                    if (clothing != null)
                    {
                        clothing.Name = txtName.Text.Trim();
                        clothing.Brand = txtVendor.Text.Trim();
                        clothing.Description = txtDescription.Text.Trim();
                        clothing.Size = txtScale.Text;
                        clothing.QtyInStock = int.Parse(txtQtyInStock.Text);
                        clothing.BuyPrice = decimal.Parse(txtBuyPrice.Text);
                        clothing.SellingPrice = txtMSRP.Text.Trim();
                    }
                }
                else
                {
                    var clothing = new Clothing
                    {
                        Name = txtName.Text.Trim(),
                        Brand = txtVendor.Text.Trim(),
                        Description = txtDescription.Text.Trim(),
                        Size = txtScale.Text,
                        QtyInStock = int.Parse(txtQtyInStock.Text),
                        BuyPrice = decimal.Parse(txtBuyPrice.Text),
                        SellingPrice = txtMSRP.Text.Trim(),
                        CategoryId = Guid.Parse("11111111-1111-1111-1111-111111111111")
                    };

                    _db.Clothings.Add(clothing);
                }

                _db.SaveChanges();

                XtraMessageBox.Show(
                    "Product saved successfully!",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(
                    $"Error: {ex.Message}",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (!_clothingId.HasValue)
                return;

            var clothing = _db.Clothings.FirstOrDefault(p => p.Id == _clothingId);

            if (clothing != null)
            {
                _db.Clothings.Remove(clothing);
                _db.SaveChanges();

                XtraMessageBox.Show(
                    "Product deleted successfully!",
                    "Deleted",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                DialogResult = DialogResult.OK;
                Close();
            }
        }
    }
}