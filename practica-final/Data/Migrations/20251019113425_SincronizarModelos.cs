using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace practica_final.Data.Migrations
{
    /// <inheritdoc />
    public partial class SincronizarModelos : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "fechaSolicitud",
                table: "Tickets",
                newName: "FechaSolicitud");

            //migrationBuilder.InsertData(
            //    table: "Estados",
            //    columns: new[] { "Id", "Descripcion" },
            //    values: new object[,]
            //    {
            //        { 1, "Pendiente" },
            //        { 2, "En Proceso" },
            //        { 3, "Resuelto" }
            //    });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Estados",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Estados",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Estados",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.RenameColumn(
                name: "FechaSolicitud",
                table: "Tickets",
                newName: "fechaSolicitud");
        }
    }
}
