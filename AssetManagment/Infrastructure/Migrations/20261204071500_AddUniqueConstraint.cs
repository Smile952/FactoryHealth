using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddUniqueConstraint : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EquipmentCharacteristics_MeasureUnits_MeasureUnitId",
                table: "EquipmentCharacteristics");

            migrationBuilder.DropIndex(
                name: "IX_EquipmentCharacteristics_EquipmentId",
                table: "EquipmentCharacteristics");

            migrationBuilder.DropIndex(
                name: "IX_EquipmentCharacteristics_MeasureUnitId",
                table: "EquipmentCharacteristics");

            migrationBuilder.DropColumn(
                name: "MeasureUnitId",
                table: "EquipmentCharacteristics");

            migrationBuilder.DropColumn(
                name: "EquipmentId",
                table: "CharacteristicTypes");

            migrationBuilder.CreateIndex(
                name: "IX_EquipmentCharacteristics_EquipmentId_CharacteristicTypeId",
                table: "EquipmentCharacteristics",
                columns: new[] { "EquipmentId", "CharacteristicTypeId" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_EquipmentCharacteristics_EquipmentId_CharacteristicTypeId",
                table: "EquipmentCharacteristics");

            migrationBuilder.AddColumn<int>(
                name: "MeasureUnitId",
                table: "EquipmentCharacteristics",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "EquipmentId",
                table: "CharacteristicTypes",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_EquipmentCharacteristics_EquipmentId",
                table: "EquipmentCharacteristics",
                column: "EquipmentId");

            migrationBuilder.CreateIndex(
                name: "IX_EquipmentCharacteristics_MeasureUnitId",
                table: "EquipmentCharacteristics",
                column: "MeasureUnitId");

            migrationBuilder.AddForeignKey(
                name: "FK_EquipmentCharacteristics_MeasureUnits_MeasureUnitId",
                table: "EquipmentCharacteristics",
                column: "MeasureUnitId",
                principalTable: "MeasureUnits",
                principalColumn: "Id");
        }
    }
}
