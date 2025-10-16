using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NIAS.Migrations
{
    /// <inheritdoc />
    public partial class InitialLibraryAndGallery2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Statistics",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TotalGraduates = table.Column<int>(type: "int", nullable: false),
                    TotalPrograms = table.Column<int>(type: "int", nullable: false),
                    TotalPartnerships = table.Column<int>(type: "int", nullable: false),
                    TotalAwards = table.Column<int>(type: "int", nullable: false),
                    LastUpdate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Statistics", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Statistics");
        }
    }
}
