using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace OrderManagement.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddOrderRowVersion : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "Id",
                keyValue: new Guid("aa596700-d1a1-4ac3-86b5-2f07a4b355d5"));

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("8dab0e1b-1129-427a-9d58-9ffccc19a919"));

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("b6c51d41-bfdf-4ecd-8edc-e438f1bb9f2c"));

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("c43de63a-178b-41b1-9625-839979d6be00"));

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                table: "Orders",
                type: "rowversion",
                rowVersion: true,
                nullable: false,
                defaultValue: new byte[0]);

            migrationBuilder.InsertData(
                table: "Customers",
                columns: new[] { "Id", "Email", "Name", "Phone" },
                values: new object[] { new Guid("2527b5cd-afe1-4f21-9895-35b840bf8080"), "cliente@gmail.com", "Cliente Global", "11999999999" });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "Name", "Price" },
                values: new object[,]
                {
                    { new Guid("0927ae06-8e2a-4737-8ce4-f5cfd83d4523"), "Produto Econômico", 800.00m },
                    { new Guid("1f6ec529-21d7-4b4a-bc9d-d096a9465a78"), "Produto Standard", 2000.00m },
                    { new Guid("e6fcfa66-1591-4720-b9a9-0b7935178998"), "Produto Premium", 5300.00m }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "Id",
                keyValue: new Guid("2527b5cd-afe1-4f21-9895-35b840bf8080"));

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("0927ae06-8e2a-4737-8ce4-f5cfd83d4523"));

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("1f6ec529-21d7-4b4a-bc9d-d096a9465a78"));

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: new Guid("e6fcfa66-1591-4720-b9a9-0b7935178998"));

            migrationBuilder.DropColumn(
                name: "RowVersion",
                table: "Orders");

            migrationBuilder.InsertData(
                table: "Customers",
                columns: new[] { "Id", "Email", "Name", "Phone" },
                values: new object[] { new Guid("aa596700-d1a1-4ac3-86b5-2f07a4b355d5"), "cliente@gmail.com", "Cliente Global", "11999999999" });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "Name", "Price" },
                values: new object[,]
                {
                    { new Guid("8dab0e1b-1129-427a-9d58-9ffccc19a919"), "Produto Econômico", 800.00m },
                    { new Guid("b6c51d41-bfdf-4ecd-8edc-e438f1bb9f2c"), "Produto Standard", 2000.00m },
                    { new Guid("c43de63a-178b-41b1-9625-839979d6be00"), "Produto Premium", 5300.00m }
                });
        }
    }
}
