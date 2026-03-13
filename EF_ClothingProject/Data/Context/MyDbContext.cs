using EF_ClothingProject.Model;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;

namespace EF_ClothingProject.Data.Context
{
    public class MyDbContext : DbContext
    {


        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            string connectionString = "Server=localhost\\SQLEXPRESS;DataBase=Ef_clothingStore;Trusted_Connection=true;TrustServerCertificate=true";
            optionsBuilder.UseSqlServer(connectionString);
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            var category1 = Guid.Parse("11111111-1111-1111-1111-111111111111");
            var category2 = Guid.Parse("22222222-2222-2222-2222-222222222222");
            var category3 = Guid.Parse("33333333-3333-3333-3333-333333333333");
            var category4 = Guid.Parse("44444444-4444-4444-4444-444444444444");
            var category5 = Guid.Parse("55555555-5555-5555-5555-555555555555");

            var clothing1 = Guid.Parse("a1111111-1111-1111-1111-111111111111");
            var clothing2 = Guid.Parse("a2222222-2222-2222-2222-222222222222");
            var clothing3 = Guid.Parse("a3333333-3333-3333-3333-333333333333");
            var clothing4 = Guid.Parse("a4444444-4444-4444-4444-444444444444");
            var clothing5 = Guid.Parse("a5555555-5555-5555-5555-555555555555");

            var office1 = Guid.Parse("b1111111-1111-1111-1111-111111111111");
            var office2 = Guid.Parse("b2222222-2222-2222-2222-222222222222");
            var office3 = Guid.Parse("b3333333-3333-3333-3333-333333333333");
            var office4 = Guid.Parse("b4444444-4444-4444-4444-444444444444");
            var office5 = Guid.Parse("b5555555-5555-5555-5555-555555555555");

            var employee1 = Guid.Parse("c1111111-1111-1111-1111-111111111111");
            var employee2 = Guid.Parse("c2222222-2222-2222-2222-222222222222");
            var employee3 = Guid.Parse("c3333333-3333-3333-3333-333333333333");
            var employee4 = Guid.Parse("c4444444-4444-4444-4444-444444444444");
            var employee5 = Guid.Parse("c5555555-5555-5555-5555-555555555555");

            var customer1 = Guid.Parse("d1111111-1111-1111-1111-111111111111");
            var customer2 = Guid.Parse("d2222222-2222-2222-2222-222222222222");
            var customer3 = Guid.Parse("d3333333-3333-3333-3333-333333333333");
            var customer4 = Guid.Parse("d4444444-4444-4444-4444-444444444444");
            var customer5 = Guid.Parse("d5555555-5555-5555-5555-555555555555");

            var order1 = Guid.Parse("e1111111-1111-1111-1111-111111111111");
            var order2 = Guid.Parse("e2222222-2222-2222-2222-222222222222");
            var order3 = Guid.Parse("e3333333-3333-3333-3333-333333333333");
            var order4 = Guid.Parse("e4444444-4444-4444-4444-444444444444");
            var order5 = Guid.Parse("e5555555-5555-5555-5555-555555555555");

            var orderClothing1 = Guid.Parse("f1111111-1111-1111-1111-111111111111");
            var orderClothing2 = Guid.Parse("f2222222-2222-2222-2222-222222222222");
            var orderClothing3 = Guid.Parse("f3333333-3333-3333-3333-333333333333");
            var orderClothing4 = Guid.Parse("f4444444-4444-4444-4444-444444444444");
            var orderClothing5 = Guid.Parse("f5555555-5555-5555-5555-555555555555");

            var payment1 = Guid.Parse("91111111-1111-1111-1111-111111111111");
            var payment2 = Guid.Parse("92222222-2222-2222-2222-222222222222");
            var payment3 = Guid.Parse("93333333-3333-3333-3333-333333333333");
            var payment4 = Guid.Parse("94444444-4444-4444-4444-444444444444");
            var payment5 = Guid.Parse("95555555-5555-5555-5555-555555555555");


            var categories = new List<Category>
{
    new Category { Id = category1, DescInText = "Men's Clothing", DescInHTML = "<p>Men's Clothing</p>", Image = "mens.jpg" },
    new Category { Id = category2, DescInText = "Women's Clothing", DescInHTML = "<p>Women's Clothing</p>", Image = "womens.jpg" },
    new Category { Id = category3, DescInText = "Kids Clothing", DescInHTML = "<p>Kids Clothing</p>", Image = "kids.jpg" },
    new Category { Id = category4, DescInText = "Accessories", DescInHTML = "<p>Accessories</p>", Image = "accessories.jpg" },
    new Category { Id = category5, DescInText = "Shoes", DescInHTML = "<p>Shoes</p>", Image = "shoes.jpg" }
};

            var clothings = new List<Clothing>
{
    new Clothing { Id = clothing1, CategoryId = category1, Name = "Blue T-Shirt", Size = "M", Brand = "Urban Wear", Description = "Classic blue cotton t-shirt", QtyInStock = 150, BuyPrice = 5.50m, SellingPrice = "14.99" },
    new Clothing { Id = clothing2, CategoryId = category1, Name = "Black Jeans", Size = "32", Brand = "Denim Pro", Description = "Comfortable black denim jeans", QtyInStock = 80, BuyPrice = 15.75m, SellingPrice = "49.99" },
    new Clothing { Id = clothing3, CategoryId = category2, Name = "Summer Dress", Size = "S", Brand = "Fashion Plus", Description = "Light summer dress", QtyInStock = 60, BuyPrice = 12.00m, SellingPrice = "39.99" },
    new Clothing { Id = clothing4, CategoryId = category3, Name = "Kids Hoodie", Size = "10", Brand = "Kids Style", Description = "Warm kids hoodie", QtyInStock = 40, BuyPrice = 8.50m, SellingPrice = "24.99" },
    new Clothing { Id = clothing5, CategoryId = category5, Name = "Sports Shoe", Size = "42", Brand = "Athletic Co", Description = "Professional sports shoe", QtyInStock = 55, BuyPrice = 25.00m, SellingPrice = "79.99" }
};

            var offices = new List<Office>
{
    new Office { Id = office1, City = "San Francisco", Phone = "+1 650 219 4782", Address1 = "100 Market Street", Address2 = "Suite 300", State = "CA", Country = "USA", PostalCode = 94080, Territory = "NA" },
    new Office { Id = office2, City = "Boston", Phone = "+1 215 837 0825", Address1 = "1550 Court Place", Address2 = "Suite 102", State = "MA", Country = "USA", PostalCode = 02107, Territory = "NA" },
    new Office { Id = office3, City = "London", Phone = "+44 20 7877 2041", Address1 = "25 Old Broad Street", Address2 = "Level 7", State = "London", Country = "UK", PostalCode = 51003, Territory = "EMEA" },
    new Office { Id = office4, City = "Paris", Phone = "+33 14 723 4404", Address1 = "43 Rue Jouffroy", Address2 = "", State = "Paris", Country = "France", PostalCode = 75017, Territory = "EMEA" },
    new Office { Id = office5, City = "Tokyo", Phone = "+81 33 224 5000", Address1 = "4-1 Kioicho", Address2 = "", State = "Tokyo", Country = "Japan", PostalCode = 102, Territory = "Japan" }
};

            var employees = new List<Employee>
{
    new Employee { Id = employee1, OfficeId = office1, ReportsToId = null, LastName = "Murphy", FirstName = "Diane", Extension = "x5800", Email = "dmurphy@clothingstore.com", JobTitle = "President" },
    new Employee { Id = employee2, OfficeId = office1, ReportsToId = employee1, LastName = "Patterson", FirstName = "Mary", Extension = "x4611", Email = "mpatterso@clothingstore.com", JobTitle = "VP Sales" },
    new Employee { Id = employee3, OfficeId = office2, ReportsToId = employee2, LastName = "Firrelli", FirstName = "Jeff", Extension = "x9273", Email = "jfirrelli@clothingstore.com", JobTitle = "Sales Rep" },
    new Employee { Id = employee4, OfficeId = office3, ReportsToId = employee2, LastName = "Bondur", FirstName = "Gerard", Extension = "x5408", Email = "gbondur@clothingstore.com", JobTitle = "Sales Rep" },
    new Employee { Id = employee5, OfficeId = office4, ReportsToId = employee2, LastName = "Hernandez", FirstName = "Gerard", Extension = "x2028", Email = "ghernand@clothingstore.com", JobTitle = "Sales Rep" }
};

            var customers = new List<Customer>
{
    new Customer { Id = customer1, EmployeeId = null, Name = "Fashion Hub", LastName = "Smith", FirstName = "Sarah", Phone = "40.32.2555", Address1 = "54 Fashion Street", Address2 = "", City = "Paris", State = "", PostalCode = 44000, Country = "France", CreditLimit = 21000.00m },
    new Customer { Id = customer2, EmployeeId = null, Name = "Style Boutique", LastName = "Johnson", FirstName = "Emily", Phone = "7025551838", Address1 = "8489 Trend Ave", Address2 = "", City = "Las Vegas", State = "NV", PostalCode = 83030, Country = "USA", CreditLimit = 71800.00m },
    new Customer { Id = customer3, EmployeeId = null, Name = "Wardrobe Store", LastName = "Brown", FirstName = "Michael", Phone = "03 9520 4555", Address1 = "636 Style Road", Address2 = "Level 3", City = "Melbourne", State = "Victoria", PostalCode = 3004, Country = "Australia", CreditLimit = 117300.00m },
    new Customer { Id = customer4, EmployeeId = null, Name = "Trend Center", LastName = "Miller", FirstName = "Jessica", Phone = "40.67.8555", Address1 = "67 Fashion District", Address2 = "", City = "Nantes", State = "", PostalCode = 44000, Country = "France", CreditLimit = 118200.00m },
    new Customer { Id = customer5, EmployeeId = null, Name = "Style Express", LastName = "Williams", FirstName = "David", Phone = "07-98 9555", Address1 = "78 Retail Street", Address2 = "", City = "Oslo", State = "", PostalCode = 4110, Country = "Norway", CreditLimit = 81700.00m }
};

            var orders = new List<Order>
{
    new Order { Id = order1, CustomerId = customer1, OrderDate = new DateTime(2024, 1, 10), RequiredDate = new DateTime(2024, 1, 20), ShippedDate = new DateTime(2024, 1, 15), Status = 1, Comments = "Customer requested early delivery" },
    new Order { Id = order2, CustomerId = customer2, OrderDate = new DateTime(2024, 2, 5), RequiredDate = new DateTime(2024, 2, 15), ShippedDate = new DateTime(2024, 2, 10), Status = 1, Comments = "" },
    new Order { Id = order3, CustomerId = customer3, OrderDate = new DateTime(2024, 3, 12), RequiredDate = new DateTime(2024, 3, 25), ShippedDate = new DateTime(2024, 3, 20), Status = 1, Comments = "Rush order" },
    new Order { Id = order4, CustomerId = customer4, OrderDate = new DateTime(2024, 4, 8), RequiredDate = new DateTime(2024, 4, 18), ShippedDate = DateTime.MinValue, Status = 0, Comments = "Processing" },
    new Order { Id = order5, CustomerId = customer5, OrderDate = new DateTime(2024, 5, 14), RequiredDate = new DateTime(2024, 5, 28), ShippedDate = new DateTime(2024, 5, 22), Status = 1, Comments = "" }
};

            var orderClothings = new List<Order_Product>
{
    new Order_Product { Id = orderClothing1, OrderId = order1, ClothingId = clothing1, Qty = 5, PriceEach = 14.99m },
    new Order_Product { Id = orderClothing2, OrderId = order1, ClothingId = clothing2, Qty = 2, PriceEach = 49.99m },
    new Order_Product { Id = orderClothing3, OrderId = order2, ClothingId = clothing3, Qty = 3, PriceEach = 39.99m },
    new Order_Product { Id = orderClothing4, OrderId = order3, ClothingId = clothing4, Qty = 4, PriceEach = 24.99m },
    new Order_Product { Id = orderClothing5, OrderId = order4, ClothingId = clothing5, Qty = 2, PriceEach = 79.99m }
};

            var payments = new List<Payment>
{
    new Payment { Id = payment1, CustomerId = customer1, PaymentDate = new DateTime(2024, 1, 25), Amount = 104.93m },
    new Payment { Id = payment2, CustomerId = customer2, PaymentDate = new DateTime(2024, 2, 20), Amount = 119.97m },
    new Payment { Id = payment3, CustomerId = customer3, PaymentDate = new DateTime(2024, 3, 28), Amount = 119.97m },
    new Payment { Id = payment4, CustomerId = customer4, PaymentDate = new DateTime(2024, 4, 10), Amount = 99.96m },
    new Payment { Id = payment5, CustomerId = customer5, PaymentDate = new DateTime(2024, 5, 30), Amount = 159.98m }
};
            modelBuilder.Entity<Category>().HasData(categories);
            modelBuilder.Entity<Clothing>().HasData(clothings);

            modelBuilder.Entity<Office>().HasData(offices);      
            modelBuilder.Entity<Employee>().HasData(employees);
            modelBuilder.Entity<Customer>().HasData(customers); 

            modelBuilder.Entity<Order>().HasData(orders);
            modelBuilder.Entity<Order_Product>().HasData(orderClothings);
            modelBuilder.Entity<Payment>().HasData(payments);


            modelBuilder.ApplyConfigurationsFromAssembly(typeof(MyDbContext).Assembly);

        }


        public virtual DbSet<Category> Categories { get; set; }
        public virtual DbSet<Clothing> Clothings { get; set; }
        public virtual DbSet<Order_Product> Order_Products { get; set; }
        public virtual DbSet<Employee> Employees { get; set; }
        public virtual DbSet<Order> Orders { get; set; }
        public virtual DbSet<Customer> Customers { get; set; }
        public virtual DbSet<Office> Offices { get; set; }
        public virtual DbSet<Payment> Payments { get; set; }
    }
}
