using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OsrsHighscore.Migrations
{
    /// <inheritdoc />
    public partial class serviceMigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "MetaData",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LastUpdated = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MetaData", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsAlive = table.Column<bool>(type: "bit", nullable: false),
                    AliveHighscorePos = table.Column<int>(type: "int", nullable: true),
                    DeathHighscorePos = table.Column<int>(type: "int", nullable: true),
                    DeathDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    TotalLevel = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TotalXp = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "MetaData",
                columns: new[] { "Id", "LastUpdated" },
                values: new object[] { 1, new DateTime(2024, 6, 10, 21, 52, 6, 729, DateTimeKind.Utc).AddTicks(7248) });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MetaData");

            migrationBuilder.DropTable(
                name: "Users");
        }
    }
}
