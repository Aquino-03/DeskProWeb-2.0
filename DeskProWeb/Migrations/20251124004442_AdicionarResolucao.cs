using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DeskProWeb.Migrations
{
    /// <inheritdoc />
    public partial class AdicionarResolucao : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "DataFechamento",
                table: "Chamados",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Resolucao",
                table: "Chamados",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DataFechamento",
                table: "Chamados");

            migrationBuilder.DropColumn(
                name: "Resolucao",
                table: "Chamados");
        }
    }
}
