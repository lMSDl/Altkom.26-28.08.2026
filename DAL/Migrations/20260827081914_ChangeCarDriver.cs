using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class ChangeCarDriver : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            //migrationBuilder.Sql("EXEC sp_rename 'CarDriver', 'CarDriverRelation'");
            migrationBuilder.RenameTable(
                name: "CarDriver",
                newName: "CarDriverRelation");
            /*migrationBuilder.DropTable(
                name: "CarDriver");

            migrationBuilder.CreateTable(
                name: "CarDriverRelation",
                columns: table => new
                {
                    CarsId = table.Column<int>(type: "int", nullable: false),
                    DriversId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CarDriverRelation", x => new { x.CarsId, x.DriversId });
                    table.ForeignKey(
                        name: "FK_CarDriverRelation_Car_CarsId",
                        column: x => x.CarsId,
                        principalTable: "Car",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CarDriverRelation_Driver_DriversId",
                        column: x => x.DriversId,
                        principalTable: "Driver",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CarDriverRelation_DriversId",
                table: "CarDriverRelation",
                column: "DriversId");*/
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            //migrationBuilder.Sql("EXEC sp_rename 'CarDriverRelation', 'CarDriver'");
            migrationBuilder.RenameTable(
                name: "CarDriverRelation",
                newName: "CarDriver");

            /*migrationBuilder.DropTable(
                name: "CarDriverRelation");

            migrationBuilder.CreateTable(
                name: "CarDriver",
                columns: table => new
                {
                    CarsId = table.Column<int>(type: "int", nullable: false),
                    DriversId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CarDriver", x => new { x.CarsId, x.DriversId });
                    table.ForeignKey(
                        name: "FK_CarDriver_Car_CarsId",
                        column: x => x.CarsId,
                        principalTable: "Car",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CarDriver_Driver_DriversId",
                        column: x => x.DriversId,
                        principalTable: "Driver",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CarDriver_DriversId",
                table: "CarDriver",
                column: "DriversId");*/
        }
    }
}
