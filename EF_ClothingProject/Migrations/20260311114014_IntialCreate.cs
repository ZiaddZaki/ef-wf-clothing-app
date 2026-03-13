using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace EF_ClothingProject.Migrations
{
    /// <inheritdoc />
    public partial class IntialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DescInText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DescInHTML = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Image = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Offices",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    City = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Phone = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Address1 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Address2 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    State = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Country = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PostalCode = table.Column<int>(type: "int", nullable: false),
                    Territory = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Offices", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Clothings",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Size = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Brand = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    QtyInStock = table.Column<int>(type: "int", nullable: false),
                    BuyPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    SellingPrice = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CategoryId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Clothings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Clothings_Categories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Categories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Employees",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LastName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FirstName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Extension = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    JobTitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OfficeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ReportsToId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Employees", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Employees_Employees_ReportsToId",
                        column: x => x.ReportsToId,
                        principalTable: "Employees",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Employees_Offices_OfficeId",
                        column: x => x.OfficeId,
                        principalTable: "Offices",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Customers",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FirstName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Phone = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Address1 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Address2 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    City = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    State = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PostalCode = table.Column<int>(type: "int", nullable: true),
                    Country = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreditLimit = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    EmployeeId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Customers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Customers_Employees_EmployeeId",
                        column: x => x.EmployeeId,
                        principalTable: "Employees",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Orders",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    OrderDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    RequiredDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ShippedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    Comments = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CustomerId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Orders", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Orders_Customers_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "Customers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Payments",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PaymentDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    CustomerId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Payments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Payments_Customers_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "Customers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Order_Products",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Qty = table.Column<int>(type: "int", nullable: false),
                    PriceEach = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    OrderId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ClothingId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Order_Products", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Order_Products_Clothings_ClothingId",
                        column: x => x.ClothingId,
                        principalTable: "Clothings",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Order_Products_Orders_OrderId",
                        column: x => x.OrderId,
                        principalTable: "Orders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "DescInHTML", "DescInText", "Image" },
                values: new object[,]
                {
                    { new Guid("11111111-1111-1111-1111-111111111111"), "<p>Men's Clothing</p>", "Men's Clothing", "mens.jpg" },
                    { new Guid("22222222-2222-2222-2222-222222222222"), "<p>Women's Clothing</p>", "Women's Clothing", "womens.jpg" },
                    { new Guid("33333333-3333-3333-3333-333333333333"), "<p>Kids Clothing</p>", "Kids Clothing", "kids.jpg" },
                    { new Guid("44444444-4444-4444-4444-444444444444"), "<p>Accessories</p>", "Accessories", "accessories.jpg" },
                    { new Guid("55555555-5555-5555-5555-555555555555"), "<p>Shoes</p>", "Shoes", "shoes.jpg" }
                });

            migrationBuilder.InsertData(
                table: "Customers",
                columns: new[] { "Id", "Address1", "Address2", "City", "Country", "CreditLimit", "EmployeeId", "FirstName", "LastName", "Name", "Phone", "PostalCode", "State" },
                values: new object[,]
                {
                    { new Guid("d1111111-1111-1111-1111-111111111111"), "54 Fashion Street", "", "Paris", "France", 21000.00m, null, "Sarah", "Smith", "Fashion Hub", "40.32.2555", 44000, "" },
                    { new Guid("d2222222-2222-2222-2222-222222222222"), "8489 Trend Ave", "", "Las Vegas", "USA", 71800.00m, null, "Emily", "Johnson", "Style Boutique", "7025551838", 83030, "NV" },
                    { new Guid("d3333333-3333-3333-3333-333333333333"), "636 Style Road", "Level 3", "Melbourne", "Australia", 117300.00m, null, "Michael", "Brown", "Wardrobe Store", "03 9520 4555", 3004, "Victoria" },
                    { new Guid("d4444444-4444-4444-4444-444444444444"), "67 Fashion District", "", "Nantes", "France", 118200.00m, null, "Jessica", "Miller", "Trend Center", "40.67.8555", 44000, "" },
                    { new Guid("d5555555-5555-5555-5555-555555555555"), "78 Retail Street", "", "Oslo", "Norway", 81700.00m, null, "David", "Williams", "Style Express", "07-98 9555", 4110, "" }
                });

            migrationBuilder.InsertData(
                table: "Offices",
                columns: new[] { "Id", "Address1", "Address2", "City", "Country", "Phone", "PostalCode", "State", "Territory" },
                values: new object[,]
                {
                    { new Guid("b1111111-1111-1111-1111-111111111111"), "100 Market Street", "Suite 300", "San Francisco", "USA", "+1 650 219 4782", 94080, "CA", "NA" },
                    { new Guid("b2222222-2222-2222-2222-222222222222"), "1550 Court Place", "Suite 102", "Boston", "USA", "+1 215 837 0825", 2107, "MA", "NA" },
                    { new Guid("b3333333-3333-3333-3333-333333333333"), "25 Old Broad Street", "Level 7", "London", "UK", "+44 20 7877 2041", 51003, "London", "EMEA" },
                    { new Guid("b4444444-4444-4444-4444-444444444444"), "43 Rue Jouffroy", "", "Paris", "France", "+33 14 723 4404", 75017, "Paris", "EMEA" },
                    { new Guid("b5555555-5555-5555-5555-555555555555"), "4-1 Kioicho", "", "Tokyo", "Japan", "+81 33 224 5000", 102, "Tokyo", "Japan" }
                });

            migrationBuilder.InsertData(
                table: "Clothings",
                columns: new[] { "Id", "Brand", "BuyPrice", "CategoryId", "Description", "Name", "QtyInStock", "SellingPrice", "Size" },
                values: new object[,]
                {
                    { new Guid("a1111111-1111-1111-1111-111111111111"), "Urban Wear", 5.50m, new Guid("11111111-1111-1111-1111-111111111111"), "Classic blue cotton t-shirt", "Blue T-Shirt", 150, "14.99", "M" },
                    { new Guid("a2222222-2222-2222-2222-222222222222"), "Denim Pro", 15.75m, new Guid("11111111-1111-1111-1111-111111111111"), "Comfortable black denim jeans", "Black Jeans", 80, "49.99", "32" },
                    { new Guid("a3333333-3333-3333-3333-333333333333"), "Fashion Plus", 12.00m, new Guid("22222222-2222-2222-2222-222222222222"), "Light summer dress", "Summer Dress", 60, "39.99", "S" },
                    { new Guid("a4444444-4444-4444-4444-444444444444"), "Kids Style", 8.50m, new Guid("33333333-3333-3333-3333-333333333333"), "Warm kids hoodie", "Kids Hoodie", 40, "24.99", "10" },
                    { new Guid("a5555555-5555-5555-5555-555555555555"), "Athletic Co", 25.00m, new Guid("55555555-5555-5555-5555-555555555555"), "Professional sports shoe", "Sports Shoe", 55, "79.99", "42" }
                });

            migrationBuilder.InsertData(
                table: "Employees",
                columns: new[] { "Id", "Email", "Extension", "FirstName", "JobTitle", "LastName", "OfficeId", "ReportsToId" },
                values: new object[] { new Guid("c1111111-1111-1111-1111-111111111111"), "dmurphy@clothingstore.com", "x5800", "Diane", "President", "Murphy", new Guid("b1111111-1111-1111-1111-111111111111"), null });

            migrationBuilder.InsertData(
                table: "Orders",
                columns: new[] { "Id", "Comments", "CustomerId", "OrderDate", "RequiredDate", "ShippedDate", "Status" },
                values: new object[,]
                {
                    { new Guid("e1111111-1111-1111-1111-111111111111"), "Customer requested early delivery", new Guid("d1111111-1111-1111-1111-111111111111"), new DateTime(2024, 1, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2024, 1, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2024, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 1 },
                    { new Guid("e2222222-2222-2222-2222-222222222222"), "", new Guid("d2222222-2222-2222-2222-222222222222"), new DateTime(2024, 2, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2024, 2, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2024, 2, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 1 },
                    { new Guid("e3333333-3333-3333-3333-333333333333"), "Rush order", new Guid("d3333333-3333-3333-3333-333333333333"), new DateTime(2024, 3, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2024, 3, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2024, 3, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), 1 },
                    { new Guid("e4444444-4444-4444-4444-444444444444"), "Processing", new Guid("d4444444-4444-4444-4444-444444444444"), new DateTime(2024, 4, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2024, 4, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 0 },
                    { new Guid("e5555555-5555-5555-5555-555555555555"), "", new Guid("d5555555-5555-5555-5555-555555555555"), new DateTime(2024, 5, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2024, 5, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2024, 5, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 1 }
                });

            migrationBuilder.InsertData(
                table: "Payments",
                columns: new[] { "Id", "Amount", "CustomerId", "PaymentDate" },
                values: new object[,]
                {
                    { new Guid("91111111-1111-1111-1111-111111111111"), 104.93m, new Guid("d1111111-1111-1111-1111-111111111111"), new DateTime(2024, 1, 25, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("92222222-2222-2222-2222-222222222222"), 119.97m, new Guid("d2222222-2222-2222-2222-222222222222"), new DateTime(2024, 2, 20, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("93333333-3333-3333-3333-333333333333"), 119.97m, new Guid("d3333333-3333-3333-3333-333333333333"), new DateTime(2024, 3, 28, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("94444444-4444-4444-4444-444444444444"), 99.96m, new Guid("d4444444-4444-4444-4444-444444444444"), new DateTime(2024, 4, 10, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("95555555-5555-5555-5555-555555555555"), 159.98m, new Guid("d5555555-5555-5555-5555-555555555555"), new DateTime(2024, 5, 30, 0, 0, 0, 0, DateTimeKind.Unspecified) }
                });

            migrationBuilder.InsertData(
                table: "Employees",
                columns: new[] { "Id", "Email", "Extension", "FirstName", "JobTitle", "LastName", "OfficeId", "ReportsToId" },
                values: new object[] { new Guid("c2222222-2222-2222-2222-222222222222"), "mpatterso@clothingstore.com", "x4611", "Mary", "VP Sales", "Patterson", new Guid("b1111111-1111-1111-1111-111111111111"), new Guid("c1111111-1111-1111-1111-111111111111") });

            migrationBuilder.InsertData(
                table: "Order_Products",
                columns: new[] { "Id", "ClothingId", "OrderId", "PriceEach", "Qty" },
                values: new object[,]
                {
                    { new Guid("f1111111-1111-1111-1111-111111111111"), new Guid("a1111111-1111-1111-1111-111111111111"), new Guid("e1111111-1111-1111-1111-111111111111"), 14.99m, 5 },
                    { new Guid("f2222222-2222-2222-2222-222222222222"), new Guid("a2222222-2222-2222-2222-222222222222"), new Guid("e1111111-1111-1111-1111-111111111111"), 49.99m, 2 },
                    { new Guid("f3333333-3333-3333-3333-333333333333"), new Guid("a3333333-3333-3333-3333-333333333333"), new Guid("e2222222-2222-2222-2222-222222222222"), 39.99m, 3 },
                    { new Guid("f4444444-4444-4444-4444-444444444444"), new Guid("a4444444-4444-4444-4444-444444444444"), new Guid("e3333333-3333-3333-3333-333333333333"), 24.99m, 4 },
                    { new Guid("f5555555-5555-5555-5555-555555555555"), new Guid("a5555555-5555-5555-5555-555555555555"), new Guid("e4444444-4444-4444-4444-444444444444"), 79.99m, 2 }
                });

            migrationBuilder.InsertData(
                table: "Employees",
                columns: new[] { "Id", "Email", "Extension", "FirstName", "JobTitle", "LastName", "OfficeId", "ReportsToId" },
                values: new object[,]
                {
                    { new Guid("c3333333-3333-3333-3333-333333333333"), "jfirrelli@clothingstore.com", "x9273", "Jeff", "Sales Rep", "Firrelli", new Guid("b2222222-2222-2222-2222-222222222222"), new Guid("c2222222-2222-2222-2222-222222222222") },
                    { new Guid("c4444444-4444-4444-4444-444444444444"), "gbondur@clothingstore.com", "x5408", "Gerard", "Sales Rep", "Bondur", new Guid("b3333333-3333-3333-3333-333333333333"), new Guid("c2222222-2222-2222-2222-222222222222") },
                    { new Guid("c5555555-5555-5555-5555-555555555555"), "ghernand@clothingstore.com", "x2028", "Gerard", "Sales Rep", "Hernandez", new Guid("b4444444-4444-4444-4444-444444444444"), new Guid("c2222222-2222-2222-2222-222222222222") }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Clothings_CategoryId",
                table: "Clothings",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Customers_EmployeeId",
                table: "Customers",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_Employees_OfficeId",
                table: "Employees",
                column: "OfficeId");

            migrationBuilder.CreateIndex(
                name: "IX_Employees_ReportsToId",
                table: "Employees",
                column: "ReportsToId");

            migrationBuilder.CreateIndex(
                name: "IX_Order_Products_ClothingId",
                table: "Order_Products",
                column: "ClothingId");

            migrationBuilder.CreateIndex(
                name: "IX_Order_Products_OrderId",
                table: "Order_Products",
                column: "OrderId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_CustomerId",
                table: "Orders",
                column: "CustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_Payments_CustomerId",
                table: "Payments",
                column: "CustomerId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Order_Products");

            migrationBuilder.DropTable(
                name: "Payments");

            migrationBuilder.DropTable(
                name: "Clothings");

            migrationBuilder.DropTable(
                name: "Orders");

            migrationBuilder.DropTable(
                name: "Categories");

            migrationBuilder.DropTable(
                name: "Customers");

            migrationBuilder.DropTable(
                name: "Employees");

            migrationBuilder.DropTable(
                name: "Offices");
        }
    }
}
