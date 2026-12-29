using IoTTelemetryLab.Data;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IoTTelemetryLab.Migrations;

[DbContext(typeof(AppDbContext))]
[Migration("20261229210100_AddUserScope")]
public partial class AddUserScope : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "Scope", table: "Users", type: "TEXT", maxLength: 200,
            nullable: false, defaultValue: "");
    }

    protected override void Down(MigrationBuilder migrationBuilder) =>
        migrationBuilder.DropColumn(name: "Scope", table: "Users");
}
