using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class UpdateFieldName : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ToMachineToolId",
                table: "SensorMovements",
                newName: "ToEquipmentId");

            migrationBuilder.RenameColumn(
                name: "FromMachineToolId",
                table: "SensorMovements",
                newName: "FromEquipmentId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ToEquipmentId",
                table: "SensorMovements",
                newName: "ToMachineToolId");

            migrationBuilder.RenameColumn(
                name: "FromEquipmentId",
                table: "SensorMovements",
                newName: "FromMachineToolId");
        }
    }
}
