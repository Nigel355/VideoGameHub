using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VideoGameHub.Migrations
{
    /// <inheritdoc />
    public partial class RelacionesCorrectas : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Videojuegos_Generos_GeneroId",
                table: "Videojuegos");

            migrationBuilder.DropForeignKey(
                name: "FK_Videojuegos_Plataformas_PlataformaId",
                table: "Videojuegos");

            migrationBuilder.DropColumn(
                name: "Genero",
                table: "Videojuegos");

            migrationBuilder.DropColumn(
                name: "Plataforma",
                table: "Videojuegos");

            migrationBuilder.AlterColumn<int>(
                name: "PlataformaId",
                table: "Videojuegos",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "GeneroId",
                table: "Videojuegos",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Videojuegos_Generos_GeneroId",
                table: "Videojuegos",
                column: "GeneroId",
                principalTable: "Generos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Videojuegos_Plataformas_PlataformaId",
                table: "Videojuegos",
                column: "PlataformaId",
                principalTable: "Plataformas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Videojuegos_Generos_GeneroId",
                table: "Videojuegos");

            migrationBuilder.DropForeignKey(
                name: "FK_Videojuegos_Plataformas_PlataformaId",
                table: "Videojuegos");

            migrationBuilder.AlterColumn<int>(
                name: "PlataformaId",
                table: "Videojuegos",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "GeneroId",
                table: "Videojuegos",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<string>(
                name: "Genero",
                table: "Videojuegos",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Plataforma",
                table: "Videojuegos",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddForeignKey(
                name: "FK_Videojuegos_Generos_GeneroId",
                table: "Videojuegos",
                column: "GeneroId",
                principalTable: "Generos",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Videojuegos_Plataformas_PlataformaId",
                table: "Videojuegos",
                column: "PlataformaId",
                principalTable: "Plataformas",
                principalColumn: "Id");
        }
    }
}
