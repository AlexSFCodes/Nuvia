using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NuviaApi.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class CatalogoAlimentosYCompras : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Alimentos",
                columns: table => new
                {
                    IdAlimento = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Categoria = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    UnidadMedida = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Cantidad = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Alimentos", x => x.IdAlimento);
                    table.CheckConstraint("CK_Alimentos_Cantidad", "[Cantidad] > 0");
                });

            migrationBuilder.CreateTable(
                name: "Negocios",
                columns: table => new
                {
                    IdUsuario = table.Column<int>(type: "int", nullable: false),
                    Sector = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Negocios", x => x.IdUsuario);
                    table.ForeignKey(
                        name: "FK_Negocios_Usuarios_IdUsuario",
                        column: x => x.IdUsuario,
                        principalTable: "Usuarios",
                        principalColumn: "IdUsuario",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AlimentosOfrecidos",
                columns: table => new
                {
                    IdAlimento = table.Column<int>(type: "int", nullable: false),
                    IdUsuario = table.Column<int>(type: "int", nullable: false),
                    Precio = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AlimentosOfrecidos", x => new { x.IdAlimento, x.IdUsuario });
                    table.CheckConstraint("CK_AlimentosOfrecidos_Precio", "[Precio] >= 0");
                    table.ForeignKey(
                        name: "FK_AlimentosOfrecidos_Alimentos_IdAlimento",
                        column: x => x.IdAlimento,
                        principalTable: "Alimentos",
                        principalColumn: "IdAlimento");
                    table.ForeignKey(
                        name: "FK_AlimentosOfrecidos_Negocios_IdUsuario",
                        column: x => x.IdUsuario,
                        principalTable: "Negocios",
                        principalColumn: "IdUsuario");
                });

            migrationBuilder.CreateTable(
                name: "ListaCompras",
                columns: table => new
                {
                    IdCompras = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdUsuarioComprador = table.Column<int>(type: "int", nullable: false),
                    IdAlimento = table.Column<int>(type: "int", nullable: false),
                    IdUsuario = table.Column<int>(type: "int", nullable: false),
                    Precio = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Comprado = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    FechaAnadido = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false, defaultValueSql: "SYSUTCDATETIME()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ListaCompras", x => x.IdCompras);
                    table.CheckConstraint("CK_ListaCompras_Precio", "[Precio] >= 0");
                    table.ForeignKey(
                        name: "FK_ListaCompras_AlimentosOfrecidos_IdAlimento_IdUsuario",
                        columns: x => new { x.IdAlimento, x.IdUsuario },
                        principalTable: "AlimentosOfrecidos",
                        principalColumns: new[] { "IdAlimento", "IdUsuario" });
                    table.ForeignKey(
                        name: "FK_ListaCompras_Usuarios_IdUsuarioComprador",
                        column: x => x.IdUsuarioComprador,
                        principalTable: "Usuarios",
                        principalColumn: "IdUsuario",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Alimentos_Nombre",
                table: "Alimentos",
                column: "Nombre");

            migrationBuilder.CreateIndex(
                name: "IX_AlimentosOfrecidos_IdUsuario",
                table: "AlimentosOfrecidos",
                column: "IdUsuario");

            migrationBuilder.CreateIndex(
                name: "IX_ListaCompras_IdAlimento_IdUsuario",
                table: "ListaCompras",
                columns: new[] { "IdAlimento", "IdUsuario" });

            migrationBuilder.CreateIndex(
                name: "IX_ListaCompras_IdUsuarioComprador_FechaAnadido",
                table: "ListaCompras",
                columns: new[] { "IdUsuarioComprador", "FechaAnadido" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ListaCompras");

            migrationBuilder.DropTable(
                name: "AlimentosOfrecidos");

            migrationBuilder.DropTable(
                name: "Alimentos");

            migrationBuilder.DropTable(
                name: "Negocios");
        }
    }
}
