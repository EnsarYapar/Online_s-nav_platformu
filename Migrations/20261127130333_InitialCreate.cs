using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Online_sınav_platformu.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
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
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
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
                    FullName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UserName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Password = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Role = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PhotoUrl = table.Column<string>(type: "nvarchar(max)", nullable: false),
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
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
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
                name: "Questions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ExamId = table.Column<int>(type: "int", nullable: false),
                    QuestionText = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    OptionA = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    OptionB = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    OptionC = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    OptionD = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CorrectOption = table.Column<string>(type: "nvarchar(max)", nullable: false),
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
                    { 1, "BIL101", new DateTime(2026, 1, 10, 9, 0, 0, 0, DateTimeKind.Unspecified), "ASP.NET Core MVC, HTML5, CSS3 ve JavaScript temelleri", true, "Web Programlama", new DateTime(2026, 1, 10, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 2, "BIL202", new DateTime(2026, 1, 10, 9, 0, 0, 0, DateTimeKind.Unspecified), "İlişkisel veritabanı tasarımı, SQL Server ve T-SQL sorguları", true, "Veritabanı Yönetim Sistemleri", new DateTime(2026, 1, 10, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 3, "BIL303", new DateTime(2026, 1, 10, 9, 0, 0, 0, DateTimeKind.Unspecified), "C# ile sınıf tasarımı, kalıtım, polimorfizm ve arayüzler", true, "Nesne Yönelimli Programlama", new DateTime(2026, 1, 10, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 4, "BIL404", new DateTime(2026, 1, 10, 9, 0, 0, 0, DateTimeKind.Unspecified), "Ağaçlar, graflar, sıralama ve arama algoritmaları", false, "Algoritmalar ve Veri Yapıları", new DateTime(2026, 1, 10, 9, 0, 0, 0, DateTimeKind.Unspecified) }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "Created", "Email", "FullName", "IsActive", "Password", "PhotoUrl", "Role", "Updated", "UserName" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 1, 10, 9, 0, 0, 0, DateTimeKind.Unspecified), "admin@sinavportal.com", "Sistem Yöneticisi", true, "3B412C763A00B67704BFE7339B4B96E3", "no-img.png", "Admin", new DateTime(2026, 1, 10, 9, 0, 0, 0, DateTimeKind.Unspecified), "admin" },
                    { 2, new DateTime(2026, 1, 10, 9, 0, 0, 0, DateTimeKind.Unspecified), "uye@sinavportal.com", "Ahmet Yılmaz", true, "3B412C763A00B67704BFE7339B4B96E3", "no-img.png", "Uye", new DateTime(2026, 1, 10, 9, 0, 0, 0, DateTimeKind.Unspecified), "uye" }
                });

            migrationBuilder.InsertData(
                table: "Exams",
                columns: new[] { "Id", "CourseId", "Created", "Description", "DurationMinutes", "EndDate", "IsActive", "PassScore", "StartDate", "Title", "Updated" },
                values: new object[,]
                {
                    { 1, 1, new DateTime(2026, 1, 10, 9, 0, 0, 0, DateTimeKind.Unspecified), "Controller, Routing, Razor Views ve Entity Framework Core konularını kapsar.", 45, new DateTime(2026, 12, 30, 18, 0, 0, 0, DateTimeKind.Unspecified), true, 60, new DateTime(2026, 11, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), "ASP.NET Core MVC Ara Sınavı", new DateTime(2026, 1, 10, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 2, 1, new DateTime(2026, 1, 10, 9, 0, 0, 0, DateTimeKind.Unspecified), "Ön yüz geliştirme, DOM manipülasyonu ve AJAX temel kavramları.", 30, new DateTime(2026, 12, 25, 20, 0, 0, 0, DateTimeKind.Unspecified), true, 50, new DateTime(2026, 11, 5, 10, 0, 0, 0, DateTimeKind.Unspecified), "HTML5, CSS3 ve jQuery Quiz", new DateTime(2026, 1, 10, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 3, 2, new DateTime(2026, 1, 10, 9, 0, 0, 0, DateTimeKind.Unspecified), "1NF, 2NF, 3NF kuralları, JOIN türleri ve indeksleme stratejileri.", 60, new DateTime(2026, 12, 28, 17, 0, 0, 0, DateTimeKind.Unspecified), true, 65, new DateTime(2026, 11, 10, 9, 0, 0, 0, DateTimeKind.Unspecified), "SQL Server ve Normalizasyon Sınavı", new DateTime(2026, 1, 10, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 4, 3, new DateTime(2026, 1, 10, 9, 0, 0, 0, DateTimeKind.Unspecified), "Kapsülleme, kalıtım, soyutlama ve çok biçimlilik soruları.", 40, new DateTime(2026, 12, 31, 18, 0, 0, 0, DateTimeKind.Unspecified), false, 70, new DateTime(2026, 12, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), "C# OOP İlkeleri Değerlendirme", new DateTime(2026, 1, 10, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 5, 4, new DateTime(2026, 1, 10, 9, 0, 0, 0, DateTimeKind.Unspecified), "Bağlı listeler, yığın, kuyruk ve ikili arama ağaçları.", 50, new DateTime(2027, 1, 15, 18, 0, 0, 0, DateTimeKind.Unspecified), false, 60, new DateTime(2026, 12, 10, 9, 0, 0, 0, DateTimeKind.Unspecified), "Veri Yapıları Final Hazırlık Testi", new DateTime(2026, 1, 10, 9, 0, 0, 0, DateTimeKind.Unspecified) }
                });

            migrationBuilder.InsertData(
                table: "Questions",
                columns: new[] { "Id", "CorrectOption", "Created", "ExamId", "IsActive", "OptionA", "OptionB", "OptionC", "OptionD", "Points", "QuestionText", "Updated" },
                values: new object[,]
                {
                    { 1, "B", new DateTime(2026, 1, 10, 9, 0, 0, 0, DateTimeKind.Unspecified), 1, true, "View", "Controller", "Model", "DbContext", 10, "ASP.NET Core MVC mimarisinde kullanıcı isteklerini ilk karşılayan bileşen hangisidir?", new DateTime(2026, 1, 10, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 2, "A", new DateTime(2026, 1, 10, 9, 0, 0, 0, DateTimeKind.Unspecified), 1, true, "dotnet ef database update", "dotnet restore", "dotnet publish", "dotnet clean", 15, "Entity Framework Core'da veritabanı şemasını kod üzerinden güncellemek için hangi komut kullanılır?", new DateTime(2026, 1, 10, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 3, "C", new DateTime(2026, 1, 10, 9, 0, 0, 0, DateTimeKind.Unspecified), 1, true, "AddSingleton", "AddTransient", "AddScoped", "AddMemoryCache", 15, "Program.cs içinde her HTTP isteği için yeni bir örnek oluşturan yaşam döngüsü metodu hangisidir?", new DateTime(2026, 1, 10, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 4, "B", new DateTime(2026, 1, 10, 9, 0, 0, 0, DateTimeKind.Unspecified), 2, true, "$.css()", "$.ajax()", "$.hide()", "$.append()", 10, "jQuery ile sunucuya asenkron HTTP isteği göndermek için hangi metot kullanılır?", new DateTime(2026, 1, 10, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 5, "C", new DateTime(2026, 1, 10, 9, 0, 0, 0, DateTimeKind.Unspecified), 2, true, "<section>", "<article>", "<nav>", "<aside>", 10, "HTML5'te sayfa içi gezinme bağlantılarını tanımlamak için kullanılan semantik etiket hangisidir?", new DateTime(2026, 1, 10, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 6, "D", new DateTime(2026, 1, 10, 9, 0, 0, 0, DateTimeKind.Unspecified), 3, true, "LEFT JOIN", "RIGHT JOIN", "FULL OUTER JOIN", "INNER JOIN", 20, "İki tablo arasında yalnızca eşleşen kayıtları getiren SQL JOIN türü hangisidir?", new DateTime(2026, 1, 10, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 7, "B", new DateTime(2026, 1, 10, 9, 0, 0, 0, DateTimeKind.Unspecified), 3, true, "FOREIGN KEY", "PRIMARY KEY", "CHECK", "DEFAULT", 15, "Bir tabloda her satırı benzersiz şekilde tanımlayan kısıtlama hangisidir?", new DateTime(2026, 1, 10, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 8, "C", new DateTime(2026, 1, 10, 9, 0, 0, 0, DateTimeKind.Unspecified), 4, true, "::", "->", ":", "=>", 20, "C# dilinde bir sınıfın başka bir sınıftan miras almasını sağlayan operatör hangisidir?", new DateTime(2026, 1, 10, 9, 0, 0, 0, DateTimeKind.Unspecified) }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Exams_CourseId",
                table: "Exams",
                column: "CourseId");

            migrationBuilder.CreateIndex(
                name: "IX_Questions_ExamId",
                table: "Questions",
                column: "ExamId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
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
