using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Online_sınav_platformu.Migrations
{
    /// <inheritdoc />
    public partial class mig1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Courses",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Code = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Updated = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Courses", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FullName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    UserName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Password = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Role = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    PhotoUrl = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Updated = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Exams",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    DurationMinutes = table.Column<int>(type: "int", nullable: false),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PassScore = table.Column<int>(type: "int", nullable: false),
                    CourseId = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Updated = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Exams", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Exams_Courses_CourseId",
                        column: x => x.CourseId,
                        principalTable: "Courses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ExamSessions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ExamId = table.Column<int>(type: "int", nullable: false),
                    StudentUserName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    StudentFullName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    StartedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastActivityAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AnsweredCount = table.Column<int>(type: "int", nullable: false),
                    TotalQuestions = table.Column<int>(type: "int", nullable: false),
                    TabSwitchCount = table.Column<int>(type: "int", nullable: false),
                    Score = table.Column<int>(type: "int", nullable: true),
                    MaxScore = table.Column<int>(type: "int", nullable: true),
                    CorrectCount = table.Column<int>(type: "int", nullable: true),
                    WrongCount = table.Column<int>(type: "int", nullable: true),
                    IsPassed = table.Column<bool>(type: "bit", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    ProctorNote = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Updated = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ExamSessions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ExamSessions_Exams_ExamId",
                        column: x => x.ExamId,
                        principalTable: "Exams",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Questions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ExamId = table.Column<int>(type: "int", nullable: false),
                    QuestionText = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    OptionA = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    OptionB = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    OptionC = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    OptionD = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    CorrectOption = table.Column<string>(type: "nvarchar(5)", maxLength: 5, nullable: false),
                    Points = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Updated = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Questions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Questions_Exams_ExamId",
                        column: x => x.ExamId,
                        principalTable: "Exams",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Courses",
                columns: new[] { "Id", "Code", "Created", "Description", "IsActive", "Name", "Updated" },
                values: new object[,]
                {
                    { 1, "BIL101", new DateTime(2026, 11, 18, 10, 15, 0, 0, DateTimeKind.Unspecified), "ASP.NET Core MVC ile web uygulama geliştirme", true, "İnternet Programcılığı", new DateTime(2026, 11, 18, 10, 15, 0, 0, DateTimeKind.Unspecified) },
                    { 2, "BIL204", new DateTime(2026, 11, 19, 14, 30, 0, 0, DateTimeKind.Unspecified), "SQL Server, tablo tasarımı ve temel sorgular", true, "Veritabanı Yönetimi", new DateTime(2026, 11, 19, 14, 30, 0, 0, DateTimeKind.Unspecified) },
                    { 3, "BIL108", new DateTime(2026, 11, 20, 11, 5, 0, 0, DateTimeKind.Unspecified), "Nesne yönelimli programlama temelleri", true, "C# Programlama", new DateTime(2026, 11, 20, 11, 5, 0, 0, DateTimeKind.Unspecified) }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "Created", "Email", "FullName", "IsActive", "Password", "PhotoUrl", "Role", "Updated", "UserName" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 11, 18, 9, 30, 0, 0, DateTimeKind.Unspecified), "ensar@sinav.com", "Ensar Yapar", true, "3B412C763A00B67704BFE7339B4B96E3", "no-img.png", "Admin", new DateTime(2026, 11, 18, 9, 30, 0, 0, DateTimeKind.Unspecified), "admin" },
                    { 2, new DateTime(2026, 11, 20, 12, 45, 0, 0, DateTimeKind.Unspecified), "mert@sinav.com", "Mert Demir", true, "3B412C763A00B67704BFE7339B4B96E3", "no-img.png", "Uye", new DateTime(2026, 11, 20, 12, 45, 0, 0, DateTimeKind.Unspecified), "uye" },
                    { 3, new DateTime(2026, 11, 22, 17, 15, 0, 0, DateTimeKind.Unspecified), "elif@sinav.com", "Elif Aydın", true, "3B412C763A00B67704BFE7339B4B96E3", "no-img.png", "Uye", new DateTime(2026, 11, 22, 17, 15, 0, 0, DateTimeKind.Unspecified), "elif" }
                });

            migrationBuilder.InsertData(
                table: "Exams",
                columns: new[] { "Id", "CourseId", "Created", "Description", "DurationMinutes", "EndDate", "IsActive", "PassScore", "StartDate", "Title", "Updated" },
                values: new object[,]
                {
                    { 1, 1, new DateTime(2026, 11, 20, 15, 20, 0, 0, DateTimeKind.Unspecified), "MVC yapısı, controller ve razor kullanımı", 40, new DateTime(2027, 1, 31, 18, 0, 0, 0, DateTimeKind.Unspecified), true, 50, new DateTime(2026, 11, 20, 9, 0, 0, 0, DateTimeKind.Unspecified), "İnternet Programcılığı Vize", new DateTime(2026, 11, 20, 15, 20, 0, 0, DateTimeKind.Unspecified) },
                    { 2, 2, new DateTime(2026, 11, 21, 16, 40, 0, 0, DateTimeKind.Unspecified), "SELECT, JOIN ve anahtar kavramları", 30, new DateTime(2027, 1, 31, 18, 0, 0, 0, DateTimeKind.Unspecified), true, 50, new DateTime(2026, 11, 21, 9, 0, 0, 0, DateTimeKind.Unspecified), "SQL Temel Sorgular Testi", new DateTime(2026, 11, 21, 16, 40, 0, 0, DateTimeKind.Unspecified) },
                    { 3, 3, new DateTime(2026, 11, 22, 11, 10, 0, 0, DateTimeKind.Unspecified), "Sınıf, kalıtım ve arayüz soruları", 25, new DateTime(2027, 1, 31, 18, 0, 0, 0, DateTimeKind.Unspecified), true, 60, new DateTime(2026, 11, 22, 10, 0, 0, 0, DateTimeKind.Unspecified), "C# Nesne Yönelimli Quiz", new DateTime(2026, 11, 22, 11, 10, 0, 0, DateTimeKind.Unspecified) }
                });

            migrationBuilder.InsertData(
                table: "ExamSessions",
                columns: new[] { "Id", "AnsweredCount", "CorrectCount", "Created", "EndedAt", "ExamId", "IsActive", "IsPassed", "LastActivityAt", "MaxScore", "ProctorNote", "Score", "StartedAt", "Status", "StudentFullName", "StudentUserName", "TabSwitchCount", "TotalQuestions", "Updated", "WrongCount" },
                values: new object[,]
                {
                    { 1, 1, null, new DateTime(2026, 11, 27, 10, 5, 0, 0, DateTimeKind.Unspecified), null, 1, true, null, new DateTime(2026, 11, 27, 10, 18, 0, 0, DateTimeKind.Unspecified), null, null, null, new DateTime(2026, 11, 27, 10, 5, 0, 0, DateTimeKind.Unspecified), "Devam Ediyor", "Mert Demir", "uye", 1, 3, new DateTime(2026, 11, 27, 10, 18, 0, 0, DateTimeKind.Unspecified), null },
                    { 2, 3, 2, new DateTime(2026, 11, 25, 14, 10, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 25, 14, 28, 0, 0, DateTimeKind.Unspecified), 2, true, true, new DateTime(2026, 11, 25, 14, 28, 0, 0, DateTimeKind.Unspecified), 100, null, 70, new DateTime(2026, 11, 25, 14, 10, 0, 0, DateTimeKind.Unspecified), "Tamamlandı", "Elif Aydın", "elif", 0, 3, new DateTime(2026, 11, 25, 14, 28, 0, 0, DateTimeKind.Unspecified), 1 }
                });

            migrationBuilder.InsertData(
                table: "Questions",
                columns: new[] { "Id", "CorrectOption", "Created", "ExamId", "IsActive", "OptionA", "OptionB", "OptionC", "OptionD", "Points", "QuestionText", "Updated" },
                values: new object[,]
                {
                    { 1, "B", new DateTime(2026, 11, 21, 10, 0, 0, 0, DateTimeKind.Unspecified), 1, true, "View", "Controller", "Model", "Layout", 30, "MVC yapısında kullanıcı isteğini ilk karşılayan bölüm hangisidir?", new DateTime(2026, 11, 21, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 2, "A", new DateTime(2026, 11, 21, 10, 5, 0, 0, DateTimeKind.Unspecified), 1, true, "@", "#", "$", "%", 30, "Razor sayfasında C# kodu yazmak için hangi işaret kullanılır?", new DateTime(2026, 11, 21, 10, 5, 0, 0, DateTimeKind.Unspecified) },
                    { 3, "C", new DateTime(2026, 11, 21, 10, 12, 0, 0, DateTimeKind.Unspecified), 1, true, "$.hide()", "$.css()", "$.ajax()", "$.val()", 40, "Sayfa yenilenmeden sunucuya istek atmak için jQuery'de hangisi kullanılır?", new DateTime(2026, 11, 21, 10, 12, 0, 0, DateTimeKind.Unspecified) },
                    { 4, "D", new DateTime(2026, 11, 22, 13, 0, 0, 0, DateTimeKind.Unspecified), 2, true, "INSERT", "UPDATE", "DELETE", "SELECT", 30, "Tablodan kayıt okumak için hangi SQL komutu yazılır?", new DateTime(2026, 11, 22, 13, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 5, "A", new DateTime(2026, 11, 22, 13, 6, 0, 0, DateTimeKind.Unspecified), 2, true, "PRIMARY KEY", "FOREIGN KEY", "DEFAULT", "CHECK", 30, "Tablodaki satırları tekil olarak ayıran anahtar hangisidir?", new DateTime(2026, 11, 22, 13, 6, 0, 0, DateTimeKind.Unspecified) },
                    { 6, "B", new DateTime(2026, 11, 22, 13, 15, 0, 0, DateTimeKind.Unspecified), 2, true, "LEFT JOIN", "INNER JOIN", "RIGHT JOIN", "CROSS JOIN", 40, "İki tabloda sadece eşleşen satırları getiren JOIN hangisidir?", new DateTime(2026, 11, 22, 13, 15, 0, 0, DateTimeKind.Unspecified) },
                    { 7, "C", new DateTime(2026, 11, 23, 16, 0, 0, 0, DateTimeKind.Unspecified), 3, true, "->", "::", ":", "=>", 30, "C# dilinde bir sınıftan miras almak için hangi işaret kullanılır?", new DateTime(2026, 11, 23, 16, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 8, "A", new DateTime(2026, 11, 23, 16, 8, 0, 0, DateTimeKind.Unspecified), 3, true, "abstract", "sealed", "static", "const", 30, "Doğrudan new ile örneği oluşturulamayan sınıf hangisiyle tanımlanır?", new DateTime(2026, 11, 23, 16, 8, 0, 0, DateTimeKind.Unspecified) },
                    { 9, "D", new DateTime(2026, 11, 23, 16, 14, 0, 0, DateTimeKind.Unspecified), 3, true, "struct", "enum", "record", "interface", 40, "Sınıfların uygulaması gereken metotları tanımlayan yapı hangisidir?", new DateTime(2026, 11, 23, 16, 14, 0, 0, DateTimeKind.Unspecified) }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Exams_CourseId",
                table: "Exams",
                column: "CourseId");

            migrationBuilder.CreateIndex(
                name: "IX_ExamSessions_ExamId",
                table: "ExamSessions",
                column: "ExamId");

            migrationBuilder.CreateIndex(
                name: "IX_Questions_ExamId",
                table: "Questions",
                column: "ExamId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ExamSessions");

            migrationBuilder.DropTable(
                name: "Questions");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "Exams");

            migrationBuilder.DropTable(
                name: "Courses");
        }
    }
}
