using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Infrastructure.Migrations;

/// <inheritdoc />
public partial class _20261206235309_Init : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.EnsureSchema(
            name: "ts");

        migrationBuilder.CreateTable(
            name: "SensorMeasurements",
            schema: "ts",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                ReadDateTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                ReceiveDateTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                SensorId = table.Column<int>(type: "integer", nullable: false),
                Value = table.Column<float>(type: "real", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_SensorMeasurements", x => x.Id);
            });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "SensorMeasurements",
            schema: "ts");
    }
}
