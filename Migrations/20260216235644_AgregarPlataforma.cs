using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VideoGameHub.Migrations
{
    /// <inheritdoc />
    public partial class AgregarPlataforma : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "PlataformaId",
                table: "Videojuegos",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Plataformas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Plataformas", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Videojuegos_PlataformaId",
                table: "Videojuegos",
                column: "PlataformaId");

            migrationBuilder.AddForeignKey(
                name: "FK_Videojuegos_Plataformas_PlataformaId",
                table: "Videojuegos",
                column: "PlataformaId",
                principalTable: "Plataformas",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Videojuegos_Plataformas_PlataformaId",
                table: "Videojuegos");

            migrationBuilder.DropTable(
                name: "Plataformas");

            migrationBuilder.DropIndex(
                name: "IX_Videojuegos_PlataformaId",
                table: "Videojuegos");

            migrationBuilder.DropColumn(
                name: "PlataformaId",
                table: "Videojuegos");
        }
    }
}
