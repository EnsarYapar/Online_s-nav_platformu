using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Online_sınav_platformu.Migrations
{
    /// <inheritdoc />
    public partial class mig5_UpdateSeedUsersAndSessions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "ExamSessions",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "StudentFullName", "StudentUserName" },
                values: new object[] { "Can Aydın", "ogrenci1" });

            migrationBuilder.UpdateData(
                table: "ExamSessions",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "StudentFullName", "StudentUserName" },
                values: new object[] { "Elif Karahan", "ogrenci2" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "ExamSessions",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "StudentFullName", "StudentUserName" },
                values: new object[] { "Mert Demir", "uye" });

            migrationBuilder.UpdateData(
                table: "ExamSessions",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "StudentFullName", "StudentUserName" },
                values: new object[] { "Ayşe Kaya", "ayse" });
        }
    }
}
