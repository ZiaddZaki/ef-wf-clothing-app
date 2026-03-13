using DevExpress.Utils.About;
using EF_ClothingProject.Data.Context;
using EF_ClothingProject.Model;
using Microsoft.EntityFrameworkCore;
using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Windows.Forms;

namespace EF_ClothingProject
{
    public partial class Form1 : DevExpress.XtraEditors.XtraForm
    {
        MyDbContext db = new MyDbContext();
        private string _customerId;
        private string _currentEntity = "Customers"; // ✅ Track current entity

        public Form1()
        {
            InitializeComponent();

        }

        //private void Form1_Load(object sender, EventArgs e)
        //{
        //    var customers = db.Customers.Include(x => x.Employee).Select(x => new
        //    {
        //        Id = x.Id,
        //        Full_Name = x.Name,
        //        Phone = x.Phone,
        //        country = x.Country,
        //        city = x.City,
        //        Address = x.Address1 + x.Address2,
        //        postal_code = x.PostalCode,
        //        CreaditLimit = x.CreditLimit,
        //        Employee = x.Employee.FirstName + x.Employee.LastName,

        //    });
        //    gridControl1.DataSource = customers.ToList();

        //    var gridView = gridControl1.MainView as DevExpress.XtraGrid.Views.Grid.GridView;

        //    gridView.RowClick += GridView_RowClick;
        //}
        private void Form1_Load(object sender, EventArgs e)
        {
            // Form Style
            this.Text = "Sales Management Dashboard";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.WindowState = FormWindowState.Maximized;
            this.BackColor = Color.White;

            // Sidebar
            navBarControl1.Dock = DockStyle.Left;
            navBarControl1.Width = 200;

            // Panel for buttons
            Panel topPanel = new Panel();
            topPanel.Dock = DockStyle.Top;
            topPanel.Height = 60;
            topPanel.BackColor = Color.WhiteSmoke;
            this.Controls.Add(topPanel);

            // Grid
            gridControl1.Dock = DockStyle.Fill;

            var gridView = gridControl1.MainView as DevExpress.XtraGrid.Views.Grid.GridView;

            gridView.OptionsView.ShowGroupPanel = false;
            gridView.OptionsBehavior.Editable = false;
            gridView.RowHeight = 30;

            gridView.Appearance.HeaderPanel.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            gridView.Appearance.Row.Font = new Font("Segoe UI", 10);

            // Buttons Style
            btnAddCustomer.Appearance.BackColor = Color.FromArgb(0, 120, 215);
            btnAddCustomer.Appearance.ForeColor = Color.White;

            btnAddProduct.Appearance.BackColor = Color.FromArgb(40, 167, 69);
            btnAddProduct.Appearance.ForeColor = Color.White;

            btnAddCustomer.Size = new Size(140, 40);
            btnAddProduct.Size = new Size(140, 40);

            btnAddCustomer.Location = new Point(20, 10);
            btnAddProduct.Location = new Point(180, 10);

            // Add buttons to panel
            topPanel.Controls.Add(btnAddCustomer);
            topPanel.Controls.Add(btnAddProduct);

            // Navbar setup
            SetupNavBar();

            // Load data
            LoadCustomers();

            gridView.RowClick += GridView_RowClick;
        }
        private void GridView_RowClick(object sender, DevExpress.XtraGrid.Views.Grid.RowClickEventArgs e)
        {
            var gridView = sender as DevExpress.XtraGrid.Views.Grid.GridView;

            // Get the Id from the row
            var idValue = gridView.GetRowCellValue(e.RowHandle, "Id")?.ToString();

            if (string.IsNullOrEmpty(idValue))
                return;

            Guid selectedId = Guid.Parse(idValue);

            // Open different forms based on current entity
            switch (_currentEntity)
            {
                case "Customers":
                    OpenCustomerForm(selectedId);
                    break;

                case "Clothings":
                    OpenProductForm(selectedId);
                    break;

                case "Orders":
                    OpenOrderForm(selectedId);
                    break;

                case "Employees":
                    OpenEmployeeForm(selectedId);
                    break;

                case "Offices":
                    OpenOfficeForm(selectedId);
                    break;

                case "Product Lines":
                    OpenProductLineForm(selectedId);
                    break;

                case "Categories":

                case "Payments":
                    OpenPaymentForm(selectedId);
                    break;

                case "Order Details":
                    OpenOrderDetailForm(selectedId);
                    break;
            }
        }

        // Keep customer editing in main form

        private void OpenCustomerForm(Guid customerId)
        {
            using (var customerForm = new CustomerForm(customerId))
            {
                if (customerForm.ShowDialog() == DialogResult.OK)
                {
                    // Reload products if saved
                    LoadCustomers();
                }
            }
        }
        // Open product form
        private void OpenProductForm(Guid productId)
        {
            using (var productForm = new ProductForm(productId))
            {
                if (productForm.ShowDialog() == DialogResult.OK)
                {
                    // Reload products if saved
                    LoadProducts();
                }
            }
        }

        // Open other entity forms
        private void OpenOrderForm(Guid orderId)
        {
            MessageBox.Show("Order form coming soon!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
            // TODO: Create OrderForm and open it
        }

        private void OpenEmployeeForm(Guid employeeId)
        {
            MessageBox.Show("Employee form coming soon!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
            // TODO: Create EmployeeForm and open it
        }

        private void OpenOfficeForm(Guid officeId)
        {
            MessageBox.Show("Office form coming soon!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
            // TODO: Create OfficeForm and open it
        }

        private void OpenProductLineForm(Guid productLineId)
        {
            MessageBox.Show("Product Line form coming soon!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
            // TODO: Create ProductLineForm and open it
        }

        private void OpenPaymentForm(Guid paymentId)
        {
            MessageBox.Show("Payment form coming soon!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
            // TODO: Create PaymentForm and open it
        }

        private void OpenOrderDetailForm(Guid orderDetailId)
        {
            MessageBox.Show("Order Detail form coming soon!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
            // TODO: Create OrderDetailForm and open it
        }
        private void SetupNavBar()
        {
            // Create group
            var entitiesGroup = new DevExpress.XtraNavBar.NavBarGroup("Entities");
            navBarControl1.Groups.Add(entitiesGroup);

            // Create items for each entity
            var customers = new DevExpress.XtraNavBar.NavBarItem("Customers");
            var clothings = new DevExpress.XtraNavBar.NavBarItem("Clothings");
            var orders = new DevExpress.XtraNavBar.NavBarItem("Orders");
            var employees = new DevExpress.XtraNavBar.NavBarItem("Employees");
            var offices = new DevExpress.XtraNavBar.NavBarItem("Offices");
            var categories = new DevExpress.XtraNavBar.NavBarItem("Categories");
            var payments = new DevExpress.XtraNavBar.NavBarItem("Payments");
            var orderProducts = new DevExpress.XtraNavBar.NavBarItem("Order Details");

            // Add items to group
            entitiesGroup.ItemLinks.Add(customers);
            entitiesGroup.ItemLinks.Add(clothings);
            entitiesGroup.ItemLinks.Add(orders);
            entitiesGroup.ItemLinks.Add(employees);
            entitiesGroup.ItemLinks.Add(offices);
            entitiesGroup.ItemLinks.Add(categories);
            entitiesGroup.ItemLinks.Add(payments);
            entitiesGroup.ItemLinks.Add(orderProducts);

            // Subscribe to click event
            navBarControl1.LinkClicked += NavBarControl1_LinkClicked;
        }

        private void NavBarControl1_LinkClicked(object sender, DevExpress.XtraNavBar.NavBarLinkEventArgs e)
        {
            string entityName = e.Link.Caption;

            switch (entityName)
            {
                case "Customers":
                    _currentEntity = "Customers";
                    LoadCustomers();
                    break;
                case "Clothings":
                    _currentEntity = "Clothings";
                    LoadProducts();
                    break;
                case "Categories":
                    _currentEntity = "Categories";
                    LoadProducts();
                    break;
                    //case "Orders":
                    //    LoadOrders();
                    //    break;
                    //case "Employees":
                    //    LoadEmployees();
                    //    break;
                    //case "Offices":
                    //    LoadOffices();
                    //    break;
                    //case "Product Lines":
                    //    LoadProductLines();
                    //    break;
                    //case "Payments":
                    //    LoadPayments();
                    //    break;
                    //case "Order Details":
                    //    LoadOrderProducts();
                    //    break;
            }
        }


        private void RefreshGridView()
        {
            switch (_currentEntity)
            {
                case "Customers":
                    LoadCustomers();
                    break;
                case "Clothings":
                    LoadProducts();
                    break;
                case "Categories":
                    LoadProducts();
                    break;
                    //case "Orders":
                    //    LoadOrders();
                    //    break;
                    //case "Employees":
                    //    LoadEmployees();
                    //    break;
                    //case "Offices":
                    //    LoadOffices();
                    //    break;
                    //case "ProductLines":
                    //    LoadProductLines();
                    //    break;
                    //case "Payments":
                    //    LoadPayments();
                    //    break;
                    //case "OrderDetails":
                    //    LoadOrderProducts();
                    //    break;
            }
        }
        // Method to clear all text fields

        // Open product form

       
        private void LoadCustomers()
        {
            var customers = db.Customers
                .Include(x => x.Employee)
                .Select(x => new
                {
                    Id = x.Id,
                    Full_Name = x.Name,
                    Phone = x.Phone,
                    country = x.Country,
                    city = x.City,
                    Address = x.Address1 + x.Address2,
                    postal_code = x.PostalCode,
                    CreaditLimit = x.CreditLimit,
                    Employee = x.Employee.FirstName + " " + x.Employee.LastName,
                })
                .ToList();

            // ✅ Get GridView
            var gridView = gridControl1.MainView as DevExpress.XtraGrid.Views.Grid.GridView;

            // ✅ Clear existing columns
            gridView.Columns.Clear();

            // ✅ Set new data
            gridControl1.DataSource = customers;

            // ✅ Regenerate columns
            gridView.PopulateColumns();

            // ✅ Auto-resize columns
            gridView.BestFitColumns();
        }
        private void LoadProducts()
        {
            var clothings = db.Clothings
                .Include(x => x.Category)
                .Select(x => new
                {
                    Id = x.Id,
                    Name = x.Name,
                    Size = x.Size,
                    Brand = x.Brand,
                    Description = x.Description,
                    QtyInStock = x.QtyInStock,
                    BuyPrice = x.BuyPrice,
                    SellingPrice = x.SellingPrice,
                    Category = x.Category.DescInText
                })
                .ToList();
            // ✅ Get GridView
            var gridView = gridControl1.MainView as DevExpress.XtraGrid.Views.Grid.GridView;

            // ✅ Clear existing columns
            gridView.Columns.Clear();

            // ✅ Set new data
            gridControl1.DataSource = clothings;

            // ✅ Regenerate columns
            gridView.PopulateColumns();

            // ✅ Auto-resize columns
            gridView.BestFitColumns();
        }






        
        private void btnAddProduct_Click(object sender, EventArgs e)
        {
            using (var productForm = new ProductForm())
            {
                if (productForm.ShowDialog() == DialogResult.OK)
                {
                    // Reload products if saved
                    LoadProducts();
                }
            }
        }

        private void btnAddCustomer_Click(object sender, EventArgs e)
        {
            using (var customerForm = new CustomerForm())
            {
                if (customerForm.ShowDialog() == DialogResult.OK)
                {
                    // Reload products if saved
                    LoadCustomers();
                }
            }
        }
        // Method to reload grid data


    }
}






