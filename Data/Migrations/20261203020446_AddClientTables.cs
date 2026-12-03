using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace BlazorApp.Migrations
{
    /// <inheritdoc />
    public partial class AddClientTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "BusinessClients",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FirstName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LastName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CompanyName = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BusinessClients", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ResidentialClients",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FirstName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LastName = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ResidentialClients", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "BusinessClients",
                columns: new[] { "Id", "CompanyName", "FirstName", "LastName" },
                values: new object[,]
                {
                    { 1, "Bouchard Inc.", "Luc", "Bouchard" },
                    { 2, "Lavoie Consulting", "Anne", "Lavoie" },
                    { 3, "Côté & Fils", "Marc", "Côté" }
                });

            migrationBuilder.InsertData(
                table: "ResidentialClients",
                columns: new[] { "Id", "FirstName", "LastName" },
                values: new object[,]
                {
                    { 1, "Marie", "Tremblay" },
                    { 2, "Jean", "Gagnon" },
                    { 3, "Sophie", "Roy" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BusinessClients");

            migrationBuilder.DropTable(
                name: "ResidentialClients");
        }
    }
}
