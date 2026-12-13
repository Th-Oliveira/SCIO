using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SCIO.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class CriacaoInicialBanco : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Cotacoes",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    SolicitanteId = table.Column<string>(type: "TEXT", nullable: false),
                    Descricao = table.Column<string>(type: "TEXT", nullable: false),
                    DataCriacao = table.Column<DateTimeOffset>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Cotacoes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Fornecedores",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    Nome = table.Column<string>(type: "TEXT", nullable: false),
                    UsuarioId = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Fornecedores", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "CotacoesFornecedores",
                columns: table => new
                {
                    CotacaoId = table.Column<Guid>(type: "TEXT", nullable: false),
                    FornecedorId = table.Column<Guid>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CotacoesFornecedores", x => new { x.CotacaoId, x.FornecedorId });
                    table.ForeignKey(
                        name: "FK_CotacoesFornecedores_Cotacoes_CotacaoId",
                        column: x => x.CotacaoId,
                        principalTable: "Cotacoes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CotacoesFornecedores_Fornecedores_FornecedorId",
                        column: x => x.FornecedorId,
                        principalTable: "Fornecedores",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Orcamentos",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    CotacaoId = table.Column<Guid>(type: "TEXT", nullable: false),
                    FornecedorId = table.Column<Guid>(type: "TEXT", nullable: false),
                    Preco = table.Column<decimal>(type: "TEXT", nullable: false),
                    PrazoEntregaDias = table.Column<int>(type: "INTEGER", nullable: false),
                    GarantiaMeses = table.Column<int>(type: "INTEGER", nullable: false),
                    DataCriacao = table.Column<DateTimeOffset>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Orcamentos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Orcamentos_CotacoesFornecedores_CotacaoId_FornecedorId",
                        columns: x => new { x.CotacaoId, x.FornecedorId },
                        principalTable: "CotacoesFornecedores",
                        principalColumns: new[] { "CotacaoId", "FornecedorId" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Cotacoes_SolicitanteId",
                table: "Cotacoes",
                column: "SolicitanteId");

            migrationBuilder.CreateIndex(
                name: "IX_CotacoesFornecedores_FornecedorId",
                table: "CotacoesFornecedores",
                column: "FornecedorId");

            migrationBuilder.CreateIndex(
                name: "IX_Orcamentos_CotacaoId_FornecedorId",
                table: "Orcamentos",
                columns: new[] { "CotacaoId", "FornecedorId" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Orcamentos");

            migrationBuilder.DropTable(
                name: "CotacoesFornecedores");

            migrationBuilder.DropTable(
                name: "Cotacoes");

            migrationBuilder.DropTable(
                name: "Fornecedores");
        }
    }
}
