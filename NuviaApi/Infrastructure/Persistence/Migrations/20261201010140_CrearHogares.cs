using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NuviaApi.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class CrearHogares : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Hogares",
                columns: table => new
                {
                    IdUsuario = table.Column<int>(type: "int", nullable: false),
                    Presupuesto = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Restricciones = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TamanoHogar = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Hogares", x => x.IdUsuario);
                    table.CheckConstraint("CK_Hogares_Presupuesto", "[Presupuesto] >= 0");
                    table.CheckConstraint("CK_Hogares_RestriccionesJson", "ISJSON([Restricciones]) = 1");
                    table.CheckConstraint("CK_Hogares_TamanoHogar", "[TamanoHogar] >= 1");
                    table.ForeignKey(
                        name: "FK_Hogares_Usuarios_IdUsuario",
                        column: x => x.IdUsuario,
                        principalTable: "Usuarios",
                        principalColumn: "IdUsuario",
                        onDelete: ReferentialAction.Cascade);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Hogares");
        }
    }
}
