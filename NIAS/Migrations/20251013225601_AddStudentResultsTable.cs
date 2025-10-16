using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NIAS.Migrations
{
    /// <inheritdoc />
    public partial class AddStudentResultsTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_StudentResult_Students_StudentId",
                table: "StudentResult");

            migrationBuilder.DropForeignKey(
                name: "FK_StudentResult_Subjects_SubjectId",
                table: "StudentResult");

            migrationBuilder.DropPrimaryKey(
                name: "PK_StudentResult",
                table: "StudentResult");

            migrationBuilder.RenameTable(
                name: "StudentResult",
                newName: "StudentResults");

            migrationBuilder.RenameIndex(
                name: "IX_StudentResult_SubjectId",
                table: "StudentResults",
                newName: "IX_StudentResults_SubjectId");

            migrationBuilder.RenameIndex(
                name: "IX_StudentResult_StudentId",
                table: "StudentResults",
                newName: "IX_StudentResults_StudentId");

            migrationBuilder.AlterColumn<DateTime>(
                name: "UpdatedAt",
                table: "StudentResults",
                type: "datetime2",
                nullable: false,
                defaultValueSql: "GETDATE()",
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedAt",
                table: "StudentResults",
                type: "datetime2",
                nullable: false,
                defaultValueSql: "GETDATE()",
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AddColumn<int>(
                name: "StudentId1",
                table: "StudentResults",
                type: "int",
                nullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_StudentResults",
                table: "StudentResults",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_StudentResults_StudentId1",
                table: "StudentResults",
                column: "StudentId1");

            migrationBuilder.AddForeignKey(
                name: "FK_StudentResults_Students_StudentId",
                table: "StudentResults",
                column: "StudentId",
                principalTable: "Students",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_StudentResults_Students_StudentId1",
                table: "StudentResults",
                column: "StudentId1",
                principalTable: "Students",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_StudentResults_Subjects_SubjectId",
                table: "StudentResults",
                column: "SubjectId",
                principalTable: "Subjects",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_StudentResults_Students_StudentId",
                table: "StudentResults");

            migrationBuilder.DropForeignKey(
                name: "FK_StudentResults_Students_StudentId1",
                table: "StudentResults");

            migrationBuilder.DropForeignKey(
                name: "FK_StudentResults_Subjects_SubjectId",
                table: "StudentResults");

            migrationBuilder.DropPrimaryKey(
                name: "PK_StudentResults",
                table: "StudentResults");

            migrationBuilder.DropIndex(
                name: "IX_StudentResults_StudentId1",
                table: "StudentResults");

            migrationBuilder.DropColumn(
                name: "StudentId1",
                table: "StudentResults");

            migrationBuilder.RenameTable(
                name: "StudentResults",
                newName: "StudentResult");

            migrationBuilder.RenameIndex(
                name: "IX_StudentResults_SubjectId",
                table: "StudentResult",
                newName: "IX_StudentResult_SubjectId");

            migrationBuilder.RenameIndex(
                name: "IX_StudentResults_StudentId",
                table: "StudentResult",
                newName: "IX_StudentResult_StudentId");

            migrationBuilder.AlterColumn<DateTime>(
                name: "UpdatedAt",
                table: "StudentResult",
                type: "datetime2",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldDefaultValueSql: "GETDATE()");

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedAt",
                table: "StudentResult",
                type: "datetime2",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldDefaultValueSql: "GETDATE()");

            migrationBuilder.AddPrimaryKey(
                name: "PK_StudentResult",
                table: "StudentResult",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_StudentResult_Students_StudentId",
                table: "StudentResult",
                column: "StudentId",
                principalTable: "Students",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_StudentResult_Subjects_SubjectId",
                table: "StudentResult",
                column: "SubjectId",
                principalTable: "Subjects",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
