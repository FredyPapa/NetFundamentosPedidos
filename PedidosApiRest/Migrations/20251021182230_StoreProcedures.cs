using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PedidosApiRest.Migrations
{
    /// <inheritdoc />
    public partial class StoreProcedures : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                CREATE PROCEDURE uspLogin(
	                @NombreUsuario	nvarchar(20),
	                @Password nvarchar(20)
                )
                AS
                BEGIN
	                SELECT NombreUsuario, [Password], NombresCompletos
		                FROM Usuarios
			                WHERE NombreUsuario = @NombreUsuario AND [Password] = @password
                END
            ");

            migrationBuilder.Sql(@"
                CREATE PROCEDURE uspAgregarUsuario(
	                @NombreUsuario	nvarchar(20),
	                @Password nvarchar(20),
	                @NombresCompletos nvarchar(100)
                )
                AS
                BEGIN
	                INSERT INTO Usuarios
			                VALUES(@NombreUsuario,@Password,@NombresCompletos)
                END
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP PROCEDURE uspLogin");

            migrationBuilder.Sql("DROP PROCEDURE uspAgregarUsuario");
        }
    }
}
