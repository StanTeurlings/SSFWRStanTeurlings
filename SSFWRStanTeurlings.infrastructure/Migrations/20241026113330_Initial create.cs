using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace SSFWRStanTeurlings.infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class Initialcreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Canteens",
                columns: table => new
                {
                    CanteenId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    City = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Location = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    HotMealAvailable = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Canteens", x => x.CanteenId);
                });

            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    ProductId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ContainsAlcohol = table.Column<bool>(type: "bit", nullable: false),
                    Image = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.ProductId);
                });

            migrationBuilder.CreateTable(
                name: "Students",
                columns: table => new
                {
                    StudentNumber = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BirthDate = table.Column<DateOnly>(type: "date", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CityOfStudy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TelephoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Students", x => x.StudentNumber);
                });

            migrationBuilder.CreateTable(
                name: "CanteenWorkers",
                columns: table => new
                {
                    WorkerNumber = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CanteenId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CanteenWorkers", x => x.WorkerNumber);
                    table.ForeignKey(
                        name: "FK_CanteenWorkers_Canteens_CanteenId",
                        column: x => x.CanteenId,
                        principalTable: "Canteens",
                        principalColumn: "CanteenId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "MealPackages",
                columns: table => new
                {
                    MealPackageId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CanteenId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CollectedDateTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CollectionDateTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ContainsAlcohol = table.Column<bool>(type: "bit", nullable: false),
                    Price = table.Column<decimal>(type: "decimal(6,2)", nullable: false),
                    MealType = table.Column<int>(type: "int", nullable: false),
                    StudentNumber = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MealPackages", x => x.MealPackageId);
                    table.ForeignKey(
                        name: "FK_MealPackages_Canteens_CanteenId",
                        column: x => x.CanteenId,
                        principalTable: "Canteens",
                        principalColumn: "CanteenId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_MealPackages_Students_StudentNumber",
                        column: x => x.StudentNumber,
                        principalTable: "Students",
                        principalColumn: "StudentNumber",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "MealPackageProducts",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MealPackageId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ProductId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MealPackageProducts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MealPackageProducts_MealPackages_MealPackageId",
                        column: x => x.MealPackageId,
                        principalTable: "MealPackages",
                        principalColumn: "MealPackageId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_MealPackageProducts_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "ProductId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Canteens",
                columns: new[] { "CanteenId", "City", "HotMealAvailable", "Location" },
                values: new object[,]
                {
                    { new Guid("1b09b662-d6f4-4b4a-b25b-d55f946a8f47"), "Den Bosch", true, "Hoofdkatine" },
                    { new Guid("abe4f7d5-d7f3-4b6c-82f7-5f88c4bbd5e0"), "Breda", false, "Openx" },
                    { new Guid("ec19fd66-2342-43fb-bf96-39ab4d7d7928"), "Breda", true, "5th Floor" },
                    { new Guid("f50bce12-3d1e-4f8c-92cc-8302b26b7d4b"), "Breda", true, "LD" }
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "ProductId", "ContainsAlcohol", "Image", "Name" },
                values: new object[,]
                {
                    { new Guid("6c429f90-80c6-4bfc-9b3e-89f23a9053bc"), false, "none", "Bread" },
                    { new Guid("c7e39e7c-10ab-4b36-b7e2-dc5e2aef8c9a"), false, "none", "Tofu" }
                });

            migrationBuilder.InsertData(
                table: "Students",
                columns: new[] { "StudentNumber", "BirthDate", "CityOfStudy", "Email", "Name", "TelephoneNumber" },
                values: new object[,]
                {
                    { 1111111, new DateOnly(2008, 7, 21), "Breda", "bjj.bekelhof@student.avans.nl", "Bram Bekelhof", "0623456789" },
                    { 2213315, new DateOnly(2006, 8, 15), "Breda", "sfj.teurlings@student.avans.nl", "Stan Teurlings", "0683948957" },
                    { 2222222, new DateOnly(2004, 12, 4), "Den Bosch", "jgh.daminson@student.avans.nl", "John Damison", "0612345678" }
                });

            migrationBuilder.InsertData(
                table: "CanteenWorkers",
                columns: new[] { "WorkerNumber", "CanteenId", "Name" },
                values: new object[,]
                {
                    { 1111111, new Guid("f50bce12-3d1e-4f8c-92cc-8302b26b7d4b"), "Stan Teurlings" },
                    { 2222222, new Guid("abe4f7d5-d7f3-4b6c-82f7-5f88c4bbd5e0"), "John Doe" },
                    { 3333333, new Guid("ec19fd66-2342-43fb-bf96-39ab4d7d7928"), "Alice Johnson" }
                });

            migrationBuilder.InsertData(
                table: "MealPackages",
                columns: new[] { "MealPackageId", "CanteenId", "CollectedDateTime", "CollectionDateTime", "ContainsAlcohol", "MealType", "Name", "Price", "StudentNumber" },
                values: new object[,]
                {
                    { new Guid("d89e7f8d-2369-4a9f-9124-7bff69492373"), new Guid("f50bce12-3d1e-4f8c-92cc-8302b26b7d4b"), null, new DateTime(2024, 10, 26, 18, 33, 30, 51, DateTimeKind.Local).AddTicks(8258), false, 1, "Vegan Diner", 5.99m, 2213315 },
                    { new Guid("ea9f5f7a-d439-42a5-9751-e8c53560d37a"), new Guid("1b09b662-d6f4-4b4a-b25b-d55f946a8f47"), null, new DateTime(2024, 10, 26, 21, 33, 30, 51, DateTimeKind.Local).AddTicks(8308), true, 0, "Meat Lover's Dinner", 12.5m, 2222222 }
                });

            migrationBuilder.InsertData(
                table: "MealPackageProducts",
                columns: new[] { "Id", "MealPackageId", "ProductId" },
                values: new object[,]
                {
                    { 1, new Guid("d89e7f8d-2369-4a9f-9124-7bff69492373"), new Guid("c7e39e7c-10ab-4b36-b7e2-dc5e2aef8c9a") },
                    { 2, new Guid("d89e7f8d-2369-4a9f-9124-7bff69492373"), new Guid("6c429f90-80c6-4bfc-9b3e-89f23a9053bc") },
                    { 3, new Guid("ea9f5f7a-d439-42a5-9751-e8c53560d37a"), new Guid("6c429f90-80c6-4bfc-9b3e-89f23a9053bc") }
                });

            migrationBuilder.CreateIndex(
                name: "IX_CanteenWorkers_CanteenId",
                table: "CanteenWorkers",
                column: "CanteenId");

            migrationBuilder.CreateIndex(
                name: "IX_MealPackageProducts_MealPackageId",
                table: "MealPackageProducts",
                column: "MealPackageId");

            migrationBuilder.CreateIndex(
                name: "IX_MealPackageProducts_ProductId",
                table: "MealPackageProducts",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_MealPackages_CanteenId",
                table: "MealPackages",
                column: "CanteenId");

            migrationBuilder.CreateIndex(
                name: "IX_MealPackages_StudentNumber",
                table: "MealPackages",
                column: "StudentNumber");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CanteenWorkers");

            migrationBuilder.DropTable(
                name: "MealPackageProducts");

            migrationBuilder.DropTable(
                name: "MealPackages");

            migrationBuilder.DropTable(
                name: "Products");

            migrationBuilder.DropTable(
                name: "Canteens");

            migrationBuilder.DropTable(
                name: "Students");
        }
    }
}
