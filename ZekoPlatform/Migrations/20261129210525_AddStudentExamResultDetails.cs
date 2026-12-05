using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ZekoPlatform.Migrations
{
    /// <inheritdoc />
    public partial class AddStudentExamResultDetails : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ExamName",
                table: "ExamAttempts",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Grade",
                table: "ExamAttempts",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "StudentName",
                table: "ExamAttempts",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ExamName",
                table: "ExamAttempts");

            migrationBuilder.DropColumn(
                name: "Grade",
                table: "ExamAttempts");

            migrationBuilder.DropColumn(
                name: "StudentName",
                table: "ExamAttempts");
        }
    }
}
