using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Online_sınav_platformu.Migrations
{
    /// <inheritdoc />
    public partial class mig3_StudentExamTaking : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CorrectCount",
                table: "ExamSessions",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsPassed",
                table: "ExamSessions",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "MaxScore",
                table: "ExamSessions",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Score",
                table: "ExamSessions",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "WrongCount",
                table: "ExamSessions",
                type: "int",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "ExamSessions",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CorrectCount", "IsPassed", "MaxScore", "Score", "WrongCount" },
                values: new object[] { null, null, null, null, null });

            migrationBuilder.UpdateData(
                table: "ExamSessions",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CorrectCount", "IsPassed", "MaxScore", "Score", "WrongCount" },
                values: new object[] { null, null, null, null, null });

            migrationBuilder.UpdateData(
                table: "ExamSessions",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CorrectCount", "IsPassed", "MaxScore", "Score", "WrongCount" },
                values: new object[] { null, null, null, null, null });

            migrationBuilder.UpdateData(
                table: "ExamSessions",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CorrectCount", "IsPassed", "MaxScore", "Score", "WrongCount" },
                values: new object[] { null, null, null, null, null });

            migrationBuilder.UpdateData(
                table: "ExamSessions",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CorrectCount", "IsPassed", "MaxScore", "Score", "WrongCount" },
                values: new object[] { null, null, null, null, null });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CorrectCount",
                table: "ExamSessions");

            migrationBuilder.DropColumn(
                name: "IsPassed",
                table: "ExamSessions");

            migrationBuilder.DropColumn(
                name: "MaxScore",
                table: "ExamSessions");

            migrationBuilder.DropColumn(
                name: "Score",
                table: "ExamSessions");

            migrationBuilder.DropColumn(
                name: "WrongCount",
                table: "ExamSessions");
        }
    }
}
