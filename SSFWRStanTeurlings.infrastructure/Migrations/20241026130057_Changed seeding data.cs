using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SSFWRStanTeurlings.infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class Changedseedingdata : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "MealPackages",
                keyColumn: "MealPackageId",
                keyValue: new Guid("d89e7f8d-2369-4a9f-9124-7bff69492373"),
                columns: new[] { "CollectionDateTime", "Price" },
                values: new object[] { new DateTime(2024, 10, 26, 20, 0, 56, 569, DateTimeKind.Local).AddTicks(1085), 3.99m });

            migrationBuilder.UpdateData(
                table: "MealPackages",
                keyColumn: "MealPackageId",
                keyValue: new Guid("ea9f5f7a-d439-42a5-9751-e8c53560d37a"),
                columns: new[] { "CollectionDateTime", "ContainsAlcohol", "Name", "Price" },
                values: new object[] { new DateTime(2024, 10, 26, 23, 0, 56, 569, DateTimeKind.Local).AddTicks(1147), false, "Broodassortiment", 1.99m });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: new Guid("6c429f90-80c6-4bfc-9b3e-89f23a9053bc"),
                columns: new[] { "Image", "Name" },
                values: new object[] { "/images/Bread.png", "Brood" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: new Guid("c7e39e7c-10ab-4b36-b7e2-dc5e2aef8c9a"),
                column: "Image",
                value: "/images/Tofu.png");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "MealPackages",
                keyColumn: "MealPackageId",
                keyValue: new Guid("d89e7f8d-2369-4a9f-9124-7bff69492373"),
                columns: new[] { "CollectionDateTime", "Price" },
                values: new object[] { new DateTime(2024, 10, 26, 18, 33, 30, 51, DateTimeKind.Local).AddTicks(8258), 5.99m });

            migrationBuilder.UpdateData(
                table: "MealPackages",
                keyColumn: "MealPackageId",
                keyValue: new Guid("ea9f5f7a-d439-42a5-9751-e8c53560d37a"),
                columns: new[] { "CollectionDateTime", "ContainsAlcohol", "Name", "Price" },
                values: new object[] { new DateTime(2024, 10, 26, 21, 33, 30, 51, DateTimeKind.Local).AddTicks(8308), true, "Meat Lover's Dinner", 12.5m });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: new Guid("6c429f90-80c6-4bfc-9b3e-89f23a9053bc"),
                columns: new[] { "Image", "Name" },
                values: new object[] { "none", "Bread" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: new Guid("c7e39e7c-10ab-4b36-b7e2-dc5e2aef8c9a"),
                column: "Image",
                value: "none");
        }
    }
}
