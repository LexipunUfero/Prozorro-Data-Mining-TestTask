using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ProzzoroDataMining.Domain.context.migrations
{
    /// <inheritdoc />
    public partial class MadeProcurementItemCPVUnique : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_ProcurementItems_CPV",
                table: "ProcurementItems",
                column: "CPV",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_ProcurementItems_CPV",
                table: "ProcurementItems");
        }
    }
}
