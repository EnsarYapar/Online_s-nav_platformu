using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Online_sınav_platformu.Migrations
{
    /// <inheritdoc />
    public partial class mig2_RolesProctoringAndSeed : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ExamSessions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ExamId = table.Column<int>(type: "int", nullable: false),
                    StudentUserName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    StudentFullName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    StartedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastActivityAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AnsweredCount = table.Column<int>(type: "int", nullable: false),
                    TotalQuestions = table.Column<int>(type: "int", nullable: false),
                    TabSwitchCount = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ProctorNote = table.Column<string>(type: "nvarchar(max)", nullable: true),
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

            migrationBuilder.UpdateData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 4,
                column: "IsActive",
                value: true);

            migrationBuilder.InsertData(
                table: "ExamSessions",
                columns: new[] { "Id", "AnsweredCount", "Created", "EndedAt", "ExamId", "IsActive", "LastActivityAt", "ProctorNote", "StartedAt", "Status", "StudentFullName", "StudentUserName", "TabSwitchCount", "TotalQuestions", "Updated" },
                values: new object[,]
                {
                    { 1, 3, new DateTime(2026, 11, 27, 10, 0, 0, 0, DateTimeKind.Unspecified), null, 1, true, new DateTime(2026, 11, 27, 10, 25, 0, 0, DateTimeKind.Unspecified), null, new DateTime(2026, 11, 27, 10, 0, 0, 0, DateTimeKind.Unspecified), "Devam Ediyor", "Ahmet Yılmaz", "uye", 1, 5, new DateTime(2026, 11, 27, 10, 25, 0, 0, DateTimeKind.Unspecified) },
                    { 2, 4, new DateTime(2026, 11, 27, 9, 30, 0, 0, DateTimeKind.Unspecified), null, 1, true, new DateTime(2026, 11, 27, 10, 10, 0, 0, DateTimeKind.Unspecified), "[Uyarı] Sekme değiştirme limiti aşıldı, ekran paylaşımı kontrol ediliyor.", new DateTime(2026, 11, 27, 9, 30, 0, 0, DateTimeKind.Unspecified), "Uyarıldı", "Ayşe Kaya", "ayse", 3, 5, new DateTime(2026, 11, 27, 10, 10, 0, 0, DateTimeKind.Unspecified) },
                    { 3, 5, new DateTime(2026, 11, 27, 8, 45, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 27, 9, 12, 0, 0, DateTimeKind.Unspecified), 2, true, new DateTime(2026, 11, 27, 9, 12, 0, 0, DateTimeKind.Unspecified), "Sınav süresinde ve ihlalsiz başarıyla tamamlandı.", new DateTime(2026, 11, 27, 8, 45, 0, 0, DateTimeKind.Unspecified), "Tamamlandı", "Mehmet Demir", "mehmet", 0, 5, new DateTime(2026, 11, 27, 9, 12, 0, 0, DateTimeKind.Unspecified) },
                    { 4, 2, new DateTime(2026, 11, 27, 10, 15, 0, 0, DateTimeKind.Unspecified), null, 3, true, new DateTime(2026, 11, 27, 10, 28, 0, 0, DateTimeKind.Unspecified), null, new DateTime(2026, 11, 27, 10, 15, 0, 0, DateTimeKind.Unspecified), "Devam Ediyor", "Zeynep Çelik", "zeynep", 0, 5, new DateTime(2026, 11, 27, 10, 28, 0, 0, DateTimeKind.Unspecified) },
                    { 5, 2, new DateTime(2026, 11, 26, 14, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 26, 14, 20, 0, 0, DateTimeKind.Unspecified), 4, true, new DateTime(2026, 11, 26, 14, 20, 0, 0, DateTimeKind.Unspecified), "[Sonlandırıldı] Sınav kuralları ihlal edildiği ve uyarıya yanıt verilmediği için gözetmen tarafından sonlandırıldı.", new DateTime(2026, 11, 26, 14, 0, 0, 0, DateTimeKind.Unspecified), "Sonlandırıldı", "Ayşe Kaya", "ayse", 4, 5, new DateTime(2026, 11, 26, 14, 20, 0, 0, DateTimeKind.Unspecified) }
                });

            migrationBuilder.UpdateData(
                table: "Exams",
                keyColumn: "Id",
                keyValue: 1,
                column: "Description",
                value: "Controller, Routing, Razor Views ve Entity Framework Core konularını kapsayan temel değerlendirme sınavı.");

            migrationBuilder.UpdateData(
                table: "Exams",
                keyColumn: "Id",
                keyValue: 2,
                column: "Description",
                value: "Ön yüz geliştirme, DOM manipülasyonu, semantik etiketler ve AJAX veri iletişimi değerlendirmesi.");

            migrationBuilder.UpdateData(
                table: "Exams",
                keyColumn: "Id",
                keyValue: 3,
                column: "Description",
                value: "1NF, 2NF, 3NF kuralları, JOIN türleri, kümeleme ve indeksleme stratejilerini ölçen veritabanı sınavı.");

            migrationBuilder.UpdateData(
                table: "Exams",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Description", "IsActive", "StartDate" },
                values: new object[] { "Kapsülleme, kalıtım, soyut sınıflar, arayüzler ve çok biçimlilik (polimorfizm) konularını kapsar.", true, new DateTime(2026, 11, 15, 9, 0, 0, 0, DateTimeKind.Unspecified) });

            migrationBuilder.UpdateData(
                table: "Exams",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Description", "IsActive", "StartDate" },
                values: new object[] { "Bağlı listeler, yığın (stack), kuyruk (queue), ikili arama ağaçları ve karmaşıklık analizi değerlendirmesi.", true, new DateTime(2026, 11, 20, 9, 0, 0, 0, DateTimeKind.Unspecified) });

            migrationBuilder.UpdateData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 1,
                column: "Points",
                value: 20);

            migrationBuilder.UpdateData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 2,
                column: "Points",
                value: 20);

            migrationBuilder.UpdateData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 3,
                column: "Points",
                value: 20);

            migrationBuilder.UpdateData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 4,
                column: "Points",
                value: 20);

            migrationBuilder.UpdateData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 5,
                column: "Points",
                value: 20);

            migrationBuilder.UpdateData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 7,
                column: "Points",
                value: 20);

            migrationBuilder.InsertData(
                table: "Questions",
                columns: new[] { "Id", "CorrectOption", "Created", "ExamId", "IsActive", "OptionA", "OptionB", "OptionC", "OptionD", "Points", "QuestionText", "Updated" },
                values: new object[,]
                {
                    { 9, "A", new DateTime(2026, 1, 10, 9, 0, 0, 0, DateTimeKind.Unspecified), 1, true, "@", "#", "$", "&", 20, "ASP.NET Core MVC'de Razor görünümlerinde C# kod bloklarını başlatmak için hangi sembol kullanılır?", new DateTime(2026, 1, 10, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 10, "B", new DateTime(2026, 1, 10, 9, 0, 0, 0, DateTimeKind.Unspecified), 1, true, "Request.IsValid", "ModelState.IsValid", "Model.Check()", "Validation.Success", 20, "Bir Controller eyleminde gönderilen form verilerinin doğrulama kurallarına uygunluğunu kontrol eden özellik hangisidir?", new DateTime(2026, 1, 10, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 11, "B", new DateTime(2026, 1, 10, 9, 0, 0, 0, DateTimeKind.Unspecified), 2, true, "float", "z-index", "display", "overflow", 20, "CSS'te çakışan öğelerin dikey yığınlama sırasını (ön-arka ilişkisi) belirleyen özellik hangisidir?", new DateTime(2026, 1, 10, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 12, "A", new DateTime(2026, 1, 10, 9, 0, 0, 0, DateTimeKind.Unspecified), 2, true, ".hide()", ".remove()", ".close()", ".invisible()", 20, "jQuery'de seçilen bir HTML öğesini sayfada görünmez yapmak için hangi fonksiyon kullanılır?", new DateTime(2026, 1, 10, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 13, "C", new DateTime(2026, 1, 10, 9, 0, 0, 0, DateTimeKind.Unspecified), 2, true, "GET", "HEAD", "POST", "TRACE", 20, "HTML form verilerinin URL adres çubuğunda görünmeden güvenli bir gövdede gönderilmesini sağlayan HTTP yöntemi hangisidir?", new DateTime(2026, 1, 10, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 14, "A", new DateTime(2026, 1, 10, 9, 0, 0, 0, DateTimeKind.Unspecified), 3, true, "1NF", "2NF", "3NF", "BCNF", 20, "Veritabanı normalizasyonunda her sütunun bölünemez (atomik) değer içermesini şart koşan normal form hangisidir?", new DateTime(2026, 1, 10, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 15, "B", new DateTime(2026, 1, 10, 9, 0, 0, 0, DateTimeKind.Unspecified), 3, true, "INSERT - INTO", "SELECT - WHERE", "UPDATE - SET", "ALTER - DROP", 20, "Bir tablodan belirli kriterlere uyan kayıtları seçip getirmek için hangi iki SQL ifadesi birlikte kullanılır?", new DateTime(2026, 1, 10, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 16, "B", new DateTime(2026, 1, 10, 9, 0, 0, 0, DateTimeKind.Unspecified), 3, true, "ORDER BY", "GROUP BY", "HAVING ONLY", "DISTINCT ROW", 20, "SQL sorgularında toplama fonksiyonları (COUNT, SUM, AVG) kullanılırken verileri belirli sütunlara göre gruplamak için hangi ifade kullanılır?", new DateTime(2026, 1, 10, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 17, "C", new DateTime(2026, 1, 10, 9, 0, 0, 0, DateTimeKind.Unspecified), 4, true, "sealed", "static", "abstract", "virtual", 20, "C# dilinde bir sınıfın new ile doğrudan örneğinin oluşturulmasını engelleyen ve yalnızca temel sınıf olarak türetilmesini sağlayan anahtar kelime hangisidir?", new DateTime(2026, 1, 10, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 18, "B", new DateTime(2026, 1, 10, 9, 0, 0, 0, DateTimeKind.Unspecified), 4, true, "new", "virtual", "override", "partial", 20, "Bir metodun alt sınıflarda yeniden yazılabilmesi (override edilebilmesi) için üst sınıfta hangi anahtar kelimeyle işaretlenmesi gerekir?", new DateTime(2026, 1, 10, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 19, "A", new DateTime(2026, 1, 10, 9, 0, 0, 0, DateTimeKind.Unspecified), 4, true, "Kapsülleme (Encapsulation)", "Çok Biçimlilik (Polymorphism)", "Kalıtım (Inheritance)", "Soyutlama (Abstraction)", 20, "Sınıf değişkenlerinin private yapılıp get/set özellikleri üzerinden kontrollü şekilde erişilmesini sağlayan OOP ilkesi hangisidir?", new DateTime(2026, 1, 10, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 20, "D", new DateTime(2026, 1, 10, 9, 0, 0, 0, DateTimeKind.Unspecified), 4, true, "struct", "enum", "record", "interface", 20, "C# dilinde çoklu kalıtım desteği yerine sınıfların uymak zorunda olduğu metot sözleşmelerini tanımlayan yapı hangisidir?", new DateTime(2026, 1, 10, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 21, "B", new DateTime(2026, 1, 10, 9, 0, 0, 0, DateTimeKind.Unspecified), 5, true, "Kuyruk (Queue)", "Yığın (Stack)", "İkili Ağaç (Binary Tree)", "Çizge (Graph)", 20, "Son giren ilk çıkar (LIFO - Last In First Out) mantığıyla çalışan temel doğrusal veri yapısı hangisidir?", new DateTime(2026, 1, 10, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 22, "A", new DateTime(2026, 1, 10, 9, 0, 0, 0, DateTimeKind.Unspecified), 5, true, "Enqueue", "Dequeue", "Push", "Pop", 20, "İlk giren ilk çıkar (FIFO - First In First Out) prensibine göre çalışan kuyruk (Queue) yapısına eleman ekleme işlemine ne ad verilir?", new DateTime(2026, 1, 10, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 23, "C", new DateTime(2026, 1, 10, 9, 0, 0, 0, DateTimeKind.Unspecified), 5, true, "O(1)", "O(n)", "O(log n)", "O(n^2)", 20, "Sıralı bir dizide aranan bir değeri her adımda arama aralığını ikiye bölerek bulan ikili arama (Binary Search) algoritmasının en kötü durum zaman karmaşıklığı nedir?", new DateTime(2026, 1, 10, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 24, "B", new DateTime(2026, 1, 10, 9, 0, 0, 0, DateTimeKind.Unspecified), 5, true, "B-Tree", "İkili Arama Ağacı (BST)", "Kırmızı-Siyah Ağaç", "Kuyruk Ağacı", 20, "Her düğümünün solundaki alt ağaçta kendisinden küçük, sağındaki alt ağaçta ise kendisinden büyük değerler barındıran ağaç türü hangisidir?", new DateTime(2026, 1, 10, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 25, "A", new DateTime(2026, 1, 10, 9, 0, 0, 0, DateTimeKind.Unspecified), 5, true, "Bağlı Liste (Linked List)", "Sabit Dizi (Array)", "Karma Tablo (Hash Table)", "İkili Yığın (Binary Heap)", 20, "Elemanların bellekte ardışık yer kaplama zorunluluğu olmayan ve her elemanın bir sonraki elemanın referansını sakladığı veri yapısı hangisidir?", new DateTime(2026, 1, 10, 9, 0, 0, 0, DateTimeKind.Unspecified) }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "Created", "Email", "FullName", "IsActive", "Password", "PhotoUrl", "Role", "Updated", "UserName" },
                values: new object[,]
                {
                    { 3, new DateTime(2026, 1, 10, 9, 0, 0, 0, DateTimeKind.Unspecified), "ayse@sinavportal.com", "Ayşe Kaya", true, "3B412C763A00B67704BFE7339B4B96E3", "no-img.png", "Uye", new DateTime(2026, 1, 10, 9, 0, 0, 0, DateTimeKind.Unspecified), "ayse" },
                    { 4, new DateTime(2026, 1, 10, 9, 0, 0, 0, DateTimeKind.Unspecified), "mehmet@sinavportal.com", "Mehmet Demir", true, "3B412C763A00B67704BFE7339B4B96E3", "no-img.png", "Uye", new DateTime(2026, 1, 10, 9, 0, 0, 0, DateTimeKind.Unspecified), "mehmet" },
                    { 5, new DateTime(2026, 1, 10, 9, 0, 0, 0, DateTimeKind.Unspecified), "zeynep@sinavportal.com", "Zeynep Çelik", true, "3B412C763A00B67704BFE7339B4B96E3", "no-img.png", "Uye", new DateTime(2026, 1, 10, 9, 0, 0, 0, DateTimeKind.Unspecified), "zeynep" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_ExamSessions_ExamId",
                table: "ExamSessions",
                column: "ExamId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ExamSessions");

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.UpdateData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 4,
                column: "IsActive",
                value: false);

            migrationBuilder.UpdateData(
                table: "Exams",
                keyColumn: "Id",
                keyValue: 1,
                column: "Description",
                value: "Controller, Routing, Razor Views ve Entity Framework Core konularını kapsar.");

            migrationBuilder.UpdateData(
                table: "Exams",
                keyColumn: "Id",
                keyValue: 2,
                column: "Description",
                value: "Ön yüz geliştirme, DOM manipülasyonu ve AJAX temel kavramları.");

            migrationBuilder.UpdateData(
                table: "Exams",
                keyColumn: "Id",
                keyValue: 3,
                column: "Description",
                value: "1NF, 2NF, 3NF kuralları, JOIN türleri ve indeksleme stratejileri.");

            migrationBuilder.UpdateData(
                table: "Exams",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Description", "IsActive", "StartDate" },
                values: new object[] { "Kapsülleme, kalıtım, soyutlama ve çok biçimlilik soruları.", false, new DateTime(2026, 12, 1, 9, 0, 0, 0, DateTimeKind.Unspecified) });

            migrationBuilder.UpdateData(
                table: "Exams",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Description", "IsActive", "StartDate" },
                values: new object[] { "Bağlı listeler, yığın, kuyruk ve ikili arama ağaçları.", false, new DateTime(2026, 12, 10, 9, 0, 0, 0, DateTimeKind.Unspecified) });

            migrationBuilder.UpdateData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 1,
                column: "Points",
                value: 10);

            migrationBuilder.UpdateData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 2,
                column: "Points",
                value: 15);

            migrationBuilder.UpdateData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 3,
                column: "Points",
                value: 15);

            migrationBuilder.UpdateData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 4,
                column: "Points",
                value: 10);

            migrationBuilder.UpdateData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 5,
                column: "Points",
                value: 10);

            migrationBuilder.UpdateData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 7,
                column: "Points",
                value: 15);
        }
    }
}
