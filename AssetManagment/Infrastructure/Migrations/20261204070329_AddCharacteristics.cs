using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddCharacteristics : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Sensor_MachineTool_MachineToolId",
                table: "Sensor");

            migrationBuilder.DropForeignKey(
                name: "FK_Sensor_MeasureTypes_MeasureTypeId",
                table: "Sensor");

            migrationBuilder.DropForeignKey(
                name: "FK_SensorMovements_MachineTool_FromMachineToolId",
                table: "SensorMovements");

            migrationBuilder.DropForeignKey(
                name: "FK_SensorMovements_MachineTool_ToMachineToolId",
                table: "SensorMovements");

            migrationBuilder.DropTable(
                name: "MachineTool");

            migrationBuilder.DropTable(
                name: "MeasureTypes");

            migrationBuilder.DropTable(
                name: "MachineToolTypes");

            migrationBuilder.DropIndex(
                name: "IX_SensorMovements_FromMachineToolId",
                table: "SensorMovements");

            migrationBuilder.DropIndex(
                name: "IX_SensorMovements_ToMachineToolId",
                table: "SensorMovements");

            migrationBuilder.RenameColumn(
                name: "MeasureTypeId",
                table: "Sensor",
                newName: "MeasureUnitId");

            migrationBuilder.RenameColumn(
                name: "MachineToolId",
                table: "Sensor",
                newName: "ConnectedEquipmentId");

            migrationBuilder.RenameIndex(
                name: "IX_Sensor_MeasureTypeId",
                table: "Sensor",
                newName: "IX_Sensor_MeasureUnitId");

            migrationBuilder.RenameIndex(
                name: "IX_Sensor_MachineToolId",
                table: "Sensor",
                newName: "IX_Sensor_ConnectedEquipmentId");

            migrationBuilder.AddColumn<int>(
                name: "FromEquipmentToolId",
                table: "SensorMovements",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ToEquipmentToolId",
                table: "SensorMovements",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "EquipmentTypes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "text", nullable: false),
                    Group = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EquipmentTypes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MeasureUnits",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MeasureUnits", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Equipment",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "text", nullable: false),
                    EquipmentTypeId = table.Column<int>(type: "integer", nullable: false),
                    Activity_IsActive = table.Column<bool>(type: "boolean", nullable: true),
                    Activity_LastActiveDateTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Equipment", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Equipment_EquipmentTypes_EquipmentTypeId",
                        column: x => x.EquipmentTypeId,
                        principalTable: "EquipmentTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CharacteristicTypes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "text", nullable: false),
                    MeasureUnitId = table.Column<int>(type: "integer", nullable: false),
                    EquipmentId = table.Column<int>(type: "integer", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CharacteristicTypes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CharacteristicTypes_MeasureUnits_MeasureUnitId",
                        column: x => x.MeasureUnitId,
                        principalTable: "MeasureUnits",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "EquipmentCharacteristics",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Value = table.Column<float>(type: "real", nullable: false),
                    EquipmentId = table.Column<int>(type: "integer", nullable: false),
                    CharacteristicTypeId = table.Column<int>(type: "integer", nullable: false),
                    MeasureUnitId = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EquipmentCharacteristics", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EquipmentCharacteristics_CharacteristicTypes_Characteristic~",
                        column: x => x.CharacteristicTypeId,
                        principalTable: "CharacteristicTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_EquipmentCharacteristics_Equipment_EquipmentId",
                        column: x => x.EquipmentId,
                        principalTable: "Equipment",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_EquipmentCharacteristics_MeasureUnits_MeasureUnitId",
                        column: x => x.MeasureUnitId,
                        principalTable: "MeasureUnits",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_SensorMovements_FromEquipmentToolId",
                table: "SensorMovements",
                column: "FromEquipmentToolId");

            migrationBuilder.CreateIndex(
                name: "IX_SensorMovements_ToEquipmentToolId",
                table: "SensorMovements",
                column: "ToEquipmentToolId");

            migrationBuilder.CreateIndex(
                name: "IX_CharacteristicTypes_MeasureUnitId",
                table: "CharacteristicTypes",
                column: "MeasureUnitId");

            migrationBuilder.CreateIndex(
                name: "IX_Equipment_EquipmentTypeId",
                table: "Equipment",
                column: "EquipmentTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_EquipmentCharacteristics_CharacteristicTypeId",
                table: "EquipmentCharacteristics",
                column: "CharacteristicTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_EquipmentCharacteristics_EquipmentId",
                table: "EquipmentCharacteristics",
                column: "EquipmentId");

            migrationBuilder.CreateIndex(
                name: "IX_EquipmentCharacteristics_MeasureUnitId",
                table: "EquipmentCharacteristics",
                column: "MeasureUnitId");

            migrationBuilder.AddForeignKey(
                name: "FK_Sensor_Equipment_ConnectedEquipmentId",
                table: "Sensor",
                column: "ConnectedEquipmentId",
                principalTable: "Equipment",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Sensor_MeasureUnits_MeasureUnitId",
                table: "Sensor",
                column: "MeasureUnitId",
                principalTable: "MeasureUnits",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_SensorMovements_Equipment_FromEquipmentToolId",
                table: "SensorMovements",
                column: "FromEquipmentToolId",
                principalTable: "Equipment",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_SensorMovements_Equipment_ToEquipmentToolId",
                table: "SensorMovements",
                column: "ToEquipmentToolId",
                principalTable: "Equipment",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Sensor_Equipment_ConnectedEquipmentId",
                table: "Sensor");

            migrationBuilder.DropForeignKey(
                name: "FK_Sensor_MeasureUnits_MeasureUnitId",
                table: "Sensor");

            migrationBuilder.DropForeignKey(
                name: "FK_SensorMovements_Equipment_FromEquipmentToolId",
                table: "SensorMovements");

            migrationBuilder.DropForeignKey(
                name: "FK_SensorMovements_Equipment_ToEquipmentToolId",
                table: "SensorMovements");

            migrationBuilder.DropTable(
                name: "EquipmentCharacteristics");

            migrationBuilder.DropTable(
                name: "CharacteristicTypes");

            migrationBuilder.DropTable(
                name: "Equipment");

            migrationBuilder.DropTable(
                name: "MeasureUnits");

            migrationBuilder.DropTable(
                name: "EquipmentTypes");

            migrationBuilder.DropIndex(
                name: "IX_SensorMovements_FromEquipmentToolId",
                table: "SensorMovements");

            migrationBuilder.DropIndex(
                name: "IX_SensorMovements_ToEquipmentToolId",
                table: "SensorMovements");

            migrationBuilder.DropColumn(
                name: "FromEquipmentToolId",
                table: "SensorMovements");

            migrationBuilder.DropColumn(
                name: "ToEquipmentToolId",
                table: "SensorMovements");

            migrationBuilder.RenameColumn(
                name: "MeasureUnitId",
                table: "Sensor",
                newName: "MeasureTypeId");

            migrationBuilder.RenameColumn(
                name: "ConnectedEquipmentId",
                table: "Sensor",
                newName: "MachineToolId");

            migrationBuilder.RenameIndex(
                name: "IX_Sensor_MeasureUnitId",
                table: "Sensor",
                newName: "IX_Sensor_MeasureTypeId");

            migrationBuilder.RenameIndex(
                name: "IX_Sensor_ConnectedEquipmentId",
                table: "Sensor",
                newName: "IX_Sensor_MachineToolId");

            migrationBuilder.CreateTable(
                name: "MachineToolTypes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Group = table.Column<string>(type: "text", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MachineToolTypes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MeasureTypes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MeasureTypes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MachineTool",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    MachineToolTypeId = table.Column<int>(type: "integer", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false),
                    Activity_IsActive = table.Column<bool>(type: "boolean", nullable: true),
                    Activity_LastActiveDateTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MachineTool", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MachineTool_MachineToolTypes_MachineToolTypeId",
                        column: x => x.MachineToolTypeId,
                        principalTable: "MachineToolTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SensorMovements_FromMachineToolId",
                table: "SensorMovements",
                column: "FromMachineToolId");

            migrationBuilder.CreateIndex(
                name: "IX_SensorMovements_ToMachineToolId",
                table: "SensorMovements",
                column: "ToMachineToolId");

            migrationBuilder.CreateIndex(
                name: "IX_MachineTool_MachineToolTypeId",
                table: "MachineTool",
                column: "MachineToolTypeId");

            migrationBuilder.AddForeignKey(
                name: "FK_Sensor_MachineTool_MachineToolId",
                table: "Sensor",
                column: "MachineToolId",
                principalTable: "MachineTool",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Sensor_MeasureTypes_MeasureTypeId",
                table: "Sensor",
                column: "MeasureTypeId",
                principalTable: "MeasureTypes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_SensorMovements_MachineTool_FromMachineToolId",
                table: "SensorMovements",
                column: "FromMachineToolId",
                principalTable: "MachineTool",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_SensorMovements_MachineTool_ToMachineToolId",
                table: "SensorMovements",
                column: "ToMachineToolId",
                principalTable: "MachineTool",
                principalColumn: "Id");
        }
    }
}
