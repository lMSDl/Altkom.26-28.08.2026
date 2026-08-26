using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class UpdateProductInfoToProduct : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "ProductInfo",
                table: "Products",
                type: "nvarchar(max)",
                nullable: false,
                computedColumnSql: "[ProductName] + ' ' + CAST([Price] AS NVARCHAR(10))",
                stored: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldComputedColumnSql: "[ProductName] + ' ' + CAST([Price] AS NVARCHAR(10))",
                oldStored: null);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "ProductInfo",
                table: "Products",
                type: "nvarchar(max)",
                nullable: false,
                computedColumnSql: "[ProductName] + ' ' + CAST([Price] AS NVARCHAR(10))",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldComputedColumnSql: "[ProductName] + ' ' + CAST([Price] AS NVARCHAR(10))");
        }
    }
}
