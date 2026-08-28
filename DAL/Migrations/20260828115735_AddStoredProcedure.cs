using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class AddStoredProcedure : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
                        migrationBuilder.Sql(@"CREATE OR ALTER PROCEDURE GetCarByModel @model nvarchar(max)
                                    AS
                                    BEGIN
                                        SELECT * FROM [Car]
                                        WHERE Model = @model
                                    END");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
                        migrationBuilder.Sql(@"DROP PROCEDURE IF EXISTS GetCarByModel");
        }
    }
}
