using DevExpress.XtraEditors;
using EF_ClothingProject.Data.Context;
using EF_ClothingProject.Model;
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace EF_ClothingProject
{
    public partial class CustomerForm : DevExpress.XtraEditors.XtraForm
    {
        private readonly MyDbContext _db = new MyDbContext();
        private readonly Guid? _customerId;

        public CustomerForm(Guid? customerId = null)
        {
            InitializeComponent();
            _customerId = customerId;
            this.Load += CustomerForm_Load;
        }

        private void CustomerForm_Load(object sender, EventArgs e)
        {
            if (_customerId != null)
            {
                var customer = _db.Customers.FirstOrDefault(p => p.Id == _customerId);
                if (customer != null)
                {
                    id.Text = customer.Id.ToString();
                    name.Text = customer.Name;
                    phone.Text = customer.Phone;
                    country.Text = customer.Country;
                    city.Text = customer.City;
                    address.Text = customer.Address1;
                }
            }
        }

        private void addCustomer()
        {
            var names = name.Text.Trim().Split(" ");
            Customer newCustomer = new Customer()
            {
                Name = name.Text.Trim(),
                FirstName = names[0],
                LastName = names.Length > 1 ? names[1] : "",
                Phone = phone.Text.Trim(),
                Country = country.Text.Trim(),
                City = city.Text.Trim(),
                Address1 = address.Text.Trim(),
            };
            _db.Add(newCustomer);
        }

        private void editCustomer()
        {
            var names = name.Text.Trim().Split(" ");
            var customer = _db.Customers.FirstOrDefault(c => c.Id == _customerId);
            if (customer != null)
            {
                customer.Name = name.Text.Trim();
                customer.FirstName = names[0];
                customer.LastName = names.Length > 1 ? names[1] : "";
                customer.Phone = phone.Text.Trim();
                customer.Country = country.Text.Trim();
                customer.City = city.Text.Trim();
                customer.Address1 = address.Text.Trim();
            }
        }

        private void save_Click(object sender, EventArgs e)
        {
            if (_customerId == null)
                addCustomer();
            else
                editCustomer();

            _db.SaveChanges();
            MessageBox.Show("Customer saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void delete_Click(object sender, EventArgs e)
        {
            var customer = _db.Customers.FirstOrDefault(c => c.Id == _customerId);
            if (customer != null)
                _db.Customers.Remove(customer);

            _db.SaveChanges();
            MessageBox.Show("Customer deleted successfully!", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}