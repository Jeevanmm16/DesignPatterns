using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Repositoryy.Migrations
{
    /// <inheritdoc />
    public partial class Empty_Migration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "ProductId", "Name", "Price" },
                values: new object[,]
                {
                    { 1, "Laptop", 75000.00 },
                    { 2, "Smartphone", 25000.00 },
                    { 3, "Tablet", 18000.00 },
                    { 4, "Headphones", 3000.00 },
                    { 5, "Keyboard", 1500.00 },
                    { 6, "Mouse", 800.00 },
                    { 7, "Monitor", 12000.00 },
                    { 8, "Printer", 9000.00 },
                    { 9, "Router", 2500.00 },
                    { 10, "Webcam", 2000.00 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            for (int i = 1; i <= 10; i++)
            {
                migrationBuilder.DeleteData(
                    table: "Products",
                    keyColumn: "ProductId",
                    keyValue: i
                );
            }
        }
    }
}
