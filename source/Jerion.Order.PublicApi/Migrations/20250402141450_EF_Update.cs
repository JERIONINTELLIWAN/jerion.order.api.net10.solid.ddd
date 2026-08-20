using Microsoft.EntityFrameworkCore.Migrations;

namespace Jerion.Order.PublicApi.Migrations;

/// <inheritdoc />
public partial class EF_Update : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "IX_Cidades_UfId",
            table: "Cidades");

        migrationBuilder.CreateIndex(
            name: "IX_Cidades_UfId",
            table: "Cidades",
            column: "UfId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "IX_Cidades_UfId",
            table: "Cidades");

        migrationBuilder.CreateIndex(
            name: "IX_Cidades_UfId",
            table: "Cidades",
            column: "UfId")
            .Annotation("SqlServer:Include", new[] { "Nome", "Ibge" });
    }
}