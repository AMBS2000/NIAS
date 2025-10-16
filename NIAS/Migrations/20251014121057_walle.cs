using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NIAS.Migrations
{
    /// <inheritdoc />
    public partial class walle : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "SubjectId1",
                table: "StudentResults",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_StudentResults_SubjectId1",
                table: "StudentResults",
                column: "SubjectId1");

            migrationBuilder.AddForeignKey(
                name: "FK_StudentResults_Subjects_SubjectId1",
                table: "StudentResults",
                column: "SubjectId1",
                principalTable: "Subjects",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_StudentResults_Subjects_SubjectId1",
                table: "StudentResults");

            migrationBuilder.DropIndex(
                name: "IX_StudentResults_SubjectId1",
                table: "StudentResults");

            migrationBuilder.DropColumn(
                name: "SubjectId1",
                table: "StudentResults");
        }
    }
}
