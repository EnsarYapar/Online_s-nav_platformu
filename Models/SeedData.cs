using Microsoft.EntityFrameworkCore;
using NETCore.Encrypt.Extensions;

namespace Online_sınav_platformu.Models
{
    public static class SeedData
    {
        public static void Seed(this ModelBuilder modelBuilder)
        {
            var seedDate = new DateTime(2026, 1, 10, 9, 0, 0);
            const string md5Salt = "QWERT.5123!ASD";

            modelBuilder.Entity<Course>().HasData(
                new Course
                {
                    Id = 1,
                    Code = "BIL101",
                    Name = "Web Programlama",
                    Description = "ASP.NET Core MVC, HTML5, CSS3 ve JavaScript temelleri",
                    IsActive = true,
                    Created = seedDate,
                    Updated = seedDate
                },
                new Course
                {
                    Id = 2,
                    Code = "BIL202",
                    Name = "Veritabanı Yönetim Sistemleri",
                    Description = "İlişkisel veritabanı tasarımı, SQL Server ve T-SQL sorguları",
                    IsActive = true,
                    Created = seedDate,
                    Updated = seedDate
                },
                new Course
                {
                    Id = 3,
                    Code = "BIL303",
                    Name = "Nesne Yönelimli Programlama",
                    Description = "C# ile sınıf tasarımı, kalıtım, polimorfizm ve arayüzler",
                    IsActive = true,
                    Created = seedDate,
                    Updated = seedDate
                },
                new Course
                {
                    Id = 4,
                    Code = "BIL404",
                    Name = "Algoritmalar ve Veri Yapıları",
                    Description = "Ağaçlar, graflar, sıralama ve arama algoritmaları",
                    IsActive = true,
                    Created = seedDate,
                    Updated = seedDate
                }
            );

            modelBuilder.Entity<Exam>().HasData(
                new Exam
                {
                    Id = 1,
                    Title = "ASP.NET Core MVC Ara Sınavı",
                    Description = "Controller, Routing, Razor Views ve Entity Framework Core konularını kapsayan temel değerlendirme sınavı.",
                    DurationMinutes = 45,
                    StartDate = new DateTime(2026, 11, 1, 9, 0, 0),
                    EndDate = new DateTime(2026, 12, 30, 18, 0, 0),
                    PassScore = 60,
                    CourseId = 1,
                    IsActive = true,
                    Created = seedDate,
                    Updated = seedDate
                },
                new Exam
                {
                    Id = 2,
                    Title = "HTML5, CSS3 ve jQuery Quiz",
                    Description = "Ön yüz geliştirme, DOM manipülasyonu, semantik etiketler ve AJAX veri iletişimi değerlendirmesi.",
                    DurationMinutes = 30,
                    StartDate = new DateTime(2026, 11, 5, 10, 0, 0),
                    EndDate = new DateTime(2026, 12, 25, 20, 0, 0),
                    PassScore = 50,
                    CourseId = 1,
                    IsActive = true,
                    Created = seedDate,
                    Updated = seedDate
                },
                new Exam
                {
                    Id = 3,
                    Title = "SQL Server ve Normalizasyon Sınavı",
                    Description = "1NF, 2NF, 3NF kuralları, JOIN türleri, kümeleme ve indeksleme stratejilerini ölçen veritabanı sınavı.",
                    DurationMinutes = 60,
                    StartDate = new DateTime(2026, 11, 10, 9, 0, 0),
                    EndDate = new DateTime(2026, 12, 28, 17, 0, 0),
                    PassScore = 65,
                    CourseId = 2,
                    IsActive = true,
                    Created = seedDate,
                    Updated = seedDate
                },
                new Exam
                {
                    Id = 4,
                    Title = "C# OOP İlkeleri Değerlendirme",
                    Description = "Kapsülleme, kalıtım, soyut sınıflar, arayüzler ve çok biçimlilik (polimorfizm) konularını kapsar.",
                    DurationMinutes = 40,
                    StartDate = new DateTime(2026, 11, 15, 9, 0, 0),
                    EndDate = new DateTime(2026, 12, 31, 18, 0, 0),
                    PassScore = 70,
                    CourseId = 3,
                    IsActive = true,
                    Created = seedDate,
                    Updated = seedDate
                },
                new Exam
                {
                    Id = 5,
                    Title = "Veri Yapıları Final Hazırlık Testi",
                    Description = "Bağlı listeler, yığın (stack), kuyruk (queue), ikili arama ağaçları ve karmaşıklık analizi değerlendirmesi.",
                    DurationMinutes = 50,
                    StartDate = new DateTime(2026, 11, 20, 9, 0, 0),
                    EndDate = new DateTime(2027, 1, 15, 18, 0, 0),
                    PassScore = 60,
                    CourseId = 4,
                    IsActive = true,
                    Created = seedDate,
                    Updated = seedDate
                }
            );

            modelBuilder.Entity<Question>().HasData(
                // Exam 1: ASP.NET Core MVC (5 questions, 20 pts each = 100)
                new Question
                {
                    Id = 1,
                    ExamId = 1,
                    QuestionText = "ASP.NET Core MVC mimarisinde kullanıcı isteklerini ilk karşılayan bileşen hangisidir?",
                    OptionA = "View",
                    OptionB = "Controller",
                    OptionC = "Model",
                    OptionD = "DbContext",
                    CorrectOption = "B",
                    Points = 20,
                    IsActive = true,
                    Created = seedDate,
                    Updated = seedDate
                },
                new Question
                {
                    Id = 2,
                    ExamId = 1,
                    QuestionText = "Entity Framework Core'da veritabanı şemasını kod üzerinden güncellemek için hangi komut kullanılır?",
                    OptionA = "dotnet ef database update",
                    OptionB = "dotnet restore",
                    OptionC = "dotnet publish",
                    OptionD = "dotnet clean",
                    CorrectOption = "A",
                    Points = 20,
                    IsActive = true,
                    Created = seedDate,
                    Updated = seedDate
                },
                new Question
                {
                    Id = 3,
                    ExamId = 1,
                    QuestionText = "Program.cs içinde her HTTP isteği için yeni bir örnek oluşturan yaşam döngüsü metodu hangisidir?",
                    OptionA = "AddSingleton",
                    OptionB = "AddTransient",
                    OptionC = "AddScoped",
                    OptionD = "AddMemoryCache",
                    CorrectOption = "C",
                    Points = 20,
                    IsActive = true,
                    Created = seedDate,
                    Updated = seedDate
                },
                new Question
                {
                    Id = 9,
                    ExamId = 1,
                    QuestionText = "ASP.NET Core MVC'de Razor görünümlerinde C# kod bloklarını başlatmak için hangi sembol kullanılır?",
                    OptionA = "@",
                    OptionB = "#",
                    OptionC = "$",
                    OptionD = "&",
                    CorrectOption = "A",
                    Points = 20,
                    IsActive = true,
                    Created = seedDate,
                    Updated = seedDate
                },
                new Question
                {
                    Id = 10,
                    ExamId = 1,
                    QuestionText = "Bir Controller eyleminde gönderilen form verilerinin doğrulama kurallarına uygunluğunu kontrol eden özellik hangisidir?",
                    OptionA = "Request.IsValid",
                    OptionB = "ModelState.IsValid",
                    OptionC = "Model.Check()",
                    OptionD = "Validation.Success",
                    CorrectOption = "B",
                    Points = 20,
                    IsActive = true,
                    Created = seedDate,
                    Updated = seedDate
                },

                // Exam 2: HTML5, CSS3 ve jQuery Quiz (5 questions, 20 pts each = 100)
                new Question
                {
                    Id = 4,
                    ExamId = 2,
                    QuestionText = "jQuery ile sunucuya asenkron HTTP isteği göndermek için hangi metot kullanılır?",
                    OptionA = "$.css()",
                    OptionB = "$.ajax()",
                    OptionC = "$.hide()",
                    OptionD = "$.append()",
                    CorrectOption = "B",
                    Points = 20,
                    IsActive = true,
                    Created = seedDate,
                    Updated = seedDate
                },
                new Question
                {
                    Id = 5,
                    ExamId = 2,
                    QuestionText = "HTML5'te sayfa içi gezinme bağlantılarını tanımlamak için kullanılan semantik etiket hangisidir?",
                    OptionA = "<section>",
                    OptionB = "<article>",
                    OptionC = "<nav>",
                    OptionD = "<aside>",
                    CorrectOption = "C",
                    Points = 20,
                    IsActive = true,
                    Created = seedDate,
                    Updated = seedDate
                },
                new Question
                {
                    Id = 11,
                    ExamId = 2,
                    QuestionText = "CSS'te çakışan öğelerin dikey yığınlama sırasını (ön-arka ilişkisi) belirleyen özellik hangisidir?",
                    OptionA = "float",
                    OptionB = "z-index",
                    OptionC = "display",
                    OptionD = "overflow",
                    CorrectOption = "B",
                    Points = 20,
                    IsActive = true,
                    Created = seedDate,
                    Updated = seedDate
                },
                new Question
                {
                    Id = 12,
                    ExamId = 2,
                    QuestionText = "jQuery'de seçilen bir HTML öğesini sayfada görünmez yapmak için hangi fonksiyon kullanılır?",
                    OptionA = ".hide()",
                    OptionB = ".remove()",
                    OptionC = ".close()",
                    OptionD = ".invisible()",
                    CorrectOption = "A",
                    Points = 20,
                    IsActive = true,
                    Created = seedDate,
                    Updated = seedDate
                },
                new Question
                {
                    Id = 13,
                    ExamId = 2,
                    QuestionText = "HTML form verilerinin URL adres çubuğunda görünmeden güvenli bir gövdede gönderilmesini sağlayan HTTP yöntemi hangisidir?",
                    OptionA = "GET",
                    OptionB = "HEAD",
                    OptionC = "POST",
                    OptionD = "TRACE",
                    CorrectOption = "C",
                    Points = 20,
                    IsActive = true,
                    Created = seedDate,
                    Updated = seedDate
                },

                // Exam 3: SQL Server ve Normalizasyon (5 questions, 20 pts each = 100)
                new Question
                {
                    Id = 6,
                    ExamId = 3,
                    QuestionText = "İki tablo arasında yalnızca eşleşen kayıtları getiren SQL JOIN türü hangisidir?",
                    OptionA = "LEFT JOIN",
                    OptionB = "RIGHT JOIN",
                    OptionC = "FULL OUTER JOIN",
                    OptionD = "INNER JOIN",
                    CorrectOption = "D",
                    Points = 20,
                    IsActive = true,
                    Created = seedDate,
                    Updated = seedDate
                },
                new Question
                {
                    Id = 7,
                    ExamId = 3,
                    QuestionText = "Bir tabloda her satırı benzersiz şekilde tanımlayan kısıtlama hangisidir?",
                    OptionA = "FOREIGN KEY",
                    OptionB = "PRIMARY KEY",
                    OptionC = "CHECK",
                    OptionD = "DEFAULT",
                    CorrectOption = "B",
                    Points = 20,
                    IsActive = true,
                    Created = seedDate,
                    Updated = seedDate
                },
                new Question
                {
                    Id = 14,
                    ExamId = 3,
                    QuestionText = "Veritabanı normalizasyonunda her sütunun bölünemez (atomik) değer içermesini şart koşan normal form hangisidir?",
                    OptionA = "1NF",
                    OptionB = "2NF",
                    OptionC = "3NF",
                    OptionD = "BCNF",
                    CorrectOption = "A",
                    Points = 20,
                    IsActive = true,
                    Created = seedDate,
                    Updated = seedDate
                },
                new Question
                {
                    Id = 15,
                    ExamId = 3,
                    QuestionText = "Bir tablodan belirli kriterlere uyan kayıtları seçip getirmek için hangi iki SQL ifadesi birlikte kullanılır?",
                    OptionA = "INSERT - INTO",
                    OptionB = "SELECT - WHERE",
                    OptionC = "UPDATE - SET",
                    OptionD = "ALTER - DROP",
                    CorrectOption = "B",
                    Points = 20,
                    IsActive = true,
                    Created = seedDate,
                    Updated = seedDate
                },
                new Question
                {
                    Id = 16,
                    ExamId = 3,
                    QuestionText = "SQL sorgularında toplama fonksiyonları (COUNT, SUM, AVG) kullanılırken verileri belirli sütunlara göre gruplamak için hangi ifade kullanılır?",
                    OptionA = "ORDER BY",
                    OptionB = "GROUP BY",
                    OptionC = "HAVING ONLY",
                    OptionD = "DISTINCT ROW",
                    CorrectOption = "B",
                    Points = 20,
                    IsActive = true,
                    Created = seedDate,
                    Updated = seedDate
                },

                // Exam 4: C# OOP İlkeleri (5 questions, 20 pts each = 100)
                new Question
                {
                    Id = 8,
                    ExamId = 4,
                    QuestionText = "C# dilinde bir sınıfın başka bir sınıftan miras almasını sağlayan operatör hangisidir?",
                    OptionA = "::",
                    OptionB = "->",
                    OptionC = ":",
                    OptionD = "=>",
                    CorrectOption = "C",
                    Points = 20,
                    IsActive = true,
                    Created = seedDate,
                    Updated = seedDate
                },
                new Question
                {
                    Id = 17,
                    ExamId = 4,
                    QuestionText = "C# dilinde bir sınıfın new ile doğrudan örneğinin oluşturulmasını engelleyen ve yalnızca temel sınıf olarak türetilmesini sağlayan anahtar kelime hangisidir?",
                    OptionA = "sealed",
                    OptionB = "static",
                    OptionC = "abstract",
                    OptionD = "virtual",
                    CorrectOption = "C",
                    Points = 20,
                    IsActive = true,
                    Created = seedDate,
                    Updated = seedDate
                },
                new Question
                {
                    Id = 18,
                    ExamId = 4,
                    QuestionText = "Bir metodun alt sınıflarda yeniden yazılabilmesi (override edilebilmesi) için üst sınıfta hangi anahtar kelimeyle işaretlenmesi gerekir?",
                    OptionA = "new",
                    OptionB = "virtual",
                    OptionC = "override",
                    OptionD = "partial",
                    CorrectOption = "B",
                    Points = 20,
                    IsActive = true,
                    Created = seedDate,
                    Updated = seedDate
                },
                new Question
                {
                    Id = 19,
                    ExamId = 4,
                    QuestionText = "Sınıf değişkenlerinin private yapılıp get/set özellikleri üzerinden kontrollü şekilde erişilmesini sağlayan OOP ilkesi hangisidir?",
                    OptionA = "Kapsülleme (Encapsulation)",
                    OptionB = "Çok Biçimlilik (Polymorphism)",
                    OptionC = "Kalıtım (Inheritance)",
                    OptionD = "Soyutlama (Abstraction)",
                    CorrectOption = "A",
                    Points = 20,
                    IsActive = true,
                    Created = seedDate,
                    Updated = seedDate
                },
                new Question
                {
                    Id = 20,
                    ExamId = 4,
                    QuestionText = "C# dilinde çoklu kalıtım desteği yerine sınıfların uymak zorunda olduğu metot sözleşmelerini tanımlayan yapı hangisidir?",
                    OptionA = "struct",
                    OptionB = "enum",
                    OptionC = "record",
                    OptionD = "interface",
                    CorrectOption = "D",
                    Points = 20,
                    IsActive = true,
                    Created = seedDate,
                    Updated = seedDate
                },

                // Exam 5: Veri Yapıları Final Hazırlık Testi (5 questions, 20 pts each = 100)
                new Question
                {
                    Id = 21,
                    ExamId = 5,
                    QuestionText = "Son giren ilk çıkar (LIFO - Last In First Out) mantığıyla çalışan temel doğrusal veri yapısı hangisidir?",
                    OptionA = "Kuyruk (Queue)",
                    OptionB = "Yığın (Stack)",
                    OptionC = "İkili Ağaç (Binary Tree)",
                    OptionD = "Çizge (Graph)",
                    CorrectOption = "B",
                    Points = 20,
                    IsActive = true,
                    Created = seedDate,
                    Updated = seedDate
                },
                new Question
                {
                    Id = 22,
                    ExamId = 5,
                    QuestionText = "İlk giren ilk çıkar (FIFO - First In First Out) prensibine göre çalışan kuyruk (Queue) yapısına eleman ekleme işlemine ne ad verilir?",
                    OptionA = "Enqueue",
                    OptionB = "Dequeue",
                    OptionC = "Push",
                    OptionD = "Pop",
                    CorrectOption = "A",
                    Points = 20,
                    IsActive = true,
                    Created = seedDate,
                    Updated = seedDate
                },
                new Question
                {
                    Id = 23,
                    ExamId = 5,
                    QuestionText = "Sıralı bir dizide aranan bir değeri her adımda arama aralığını ikiye bölerek bulan ikili arama (Binary Search) algoritmasının en kötü durum zaman karmaşıklığı nedir?",
                    OptionA = "O(1)",
                    OptionB = "O(n)",
                    OptionC = "O(log n)",
                    OptionD = "O(n^2)",
                    CorrectOption = "C",
                    Points = 20,
                    IsActive = true,
                    Created = seedDate,
                    Updated = seedDate
                },
                new Question
                {
                    Id = 24,
                    ExamId = 5,
                    QuestionText = "Her düğümünün solundaki alt ağaçta kendisinden küçük, sağındaki alt ağaçta ise kendisinden büyük değerler barındıran ağaç türü hangisidir?",
                    OptionA = "B-Tree",
                    OptionB = "İkili Arama Ağacı (BST)",
                    OptionC = "Kırmızı-Siyah Ağaç",
                    OptionD = "Kuyruk Ağacı",
                    CorrectOption = "B",
                    Points = 20,
                    IsActive = true,
                    Created = seedDate,
                    Updated = seedDate
                },
                new Question
                {
                    Id = 25,
                    ExamId = 5,
                    QuestionText = "Elemanların bellekte ardışık yer kaplama zorunluluğu olmayan ve her elemanın bir sonraki elemanın referansını sakladığı veri yapısı hangisidir?",
                    OptionA = "Bağlı Liste (Linked List)",
                    OptionB = "Sabit Dizi (Array)",
                    OptionC = "Karma Tablo (Hash Table)",
                    OptionD = "İkili Yığın (Binary Heap)",
                    CorrectOption = "A",
                    Points = 20,
                    IsActive = true,
                    Created = seedDate,
                    Updated = seedDate
                }
            );

            modelBuilder.Entity<User>().HasData(
                new User
                {
                    Id = 1,
                    FullName = "Sistem Yöneticisi",
                    UserName = "admin",
                    Email = "admin@sinavportal.com",
                    Password = ("123456" + md5Salt).MD5(),
                    Role = "Admin",
                    PhotoUrl = "no-img.png",
                    IsActive = true,
                    Created = seedDate,
                    Updated = seedDate
                },
                new User
                {
                    Id = 2,
                    FullName = "Ahmet Yılmaz",
                    UserName = "uye",
                    Email = "uye@sinavportal.com",
                    Password = ("123456" + md5Salt).MD5(),
                    Role = "Uye",
                    PhotoUrl = "no-img.png",
                    IsActive = true,
                    Created = seedDate,
                    Updated = seedDate
                },
                new User
                {
                    Id = 3,
                    FullName = "Ayşe Kaya",
                    UserName = "ayse",
                    Email = "ayse@sinavportal.com",
                    Password = ("123456" + md5Salt).MD5(),
                    Role = "Uye",
                    PhotoUrl = "no-img.png",
                    IsActive = true,
                    Created = seedDate,
                    Updated = seedDate
                },
                new User
                {
                    Id = 4,
                    FullName = "Mehmet Demir",
                    UserName = "mehmet",
                    Email = "mehmet@sinavportal.com",
                    Password = ("123456" + md5Salt).MD5(),
                    Role = "Uye",
                    PhotoUrl = "no-img.png",
                    IsActive = true,
                    Created = seedDate,
                    Updated = seedDate
                },
                new User
                {
                    Id = 5,
                    FullName = "Zeynep Çelik",
                    UserName = "zeynep",
                    Email = "zeynep@sinavportal.com",
                    Password = ("123456" + md5Salt).MD5(),
                    Role = "Uye",
                    PhotoUrl = "no-img.png",
                    IsActive = true,
                    Created = seedDate,
                    Updated = seedDate
                }
            );

            modelBuilder.Entity<ExamSession>().HasData(
                new ExamSession
                {
                    Id = 1,
                    ExamId = 1,
                    StudentUserName = "uye",
                    StudentFullName = "Ahmet Yılmaz",
                    StartedAt = new DateTime(2026, 11, 27, 10, 0, 0),
                    EndedAt = null,
                    LastActivityAt = new DateTime(2026, 11, 27, 10, 25, 0),
                    AnsweredCount = 3,
                    TotalQuestions = 5,
                    TabSwitchCount = 1,
                    Status = "Devam Ediyor",
                    ProctorNote = null,
                    IsActive = true,
                    Created = new DateTime(2026, 11, 27, 10, 0, 0),
                    Updated = new DateTime(2026, 11, 27, 10, 25, 0)
                },
                new ExamSession
                {
                    Id = 2,
                    ExamId = 1,
                    StudentUserName = "ayse",
                    StudentFullName = "Ayşe Kaya",
                    StartedAt = new DateTime(2026, 11, 27, 9, 30, 0),
                    EndedAt = null,
                    LastActivityAt = new DateTime(2026, 11, 27, 10, 10, 0),
                    AnsweredCount = 4,
                    TotalQuestions = 5,
                    TabSwitchCount = 3,
                    Status = "Uyarıldı",
                    ProctorNote = "[Uyarı] Sekme değiştirme limiti aşıldı, ekran paylaşımı kontrol ediliyor.",
                    IsActive = true,
                    Created = new DateTime(2026, 11, 27, 9, 30, 0),
                    Updated = new DateTime(2026, 11, 27, 10, 10, 0)
                },
                new ExamSession
                {
                    Id = 3,
                    ExamId = 2,
                    StudentUserName = "mehmet",
                    StudentFullName = "Mehmet Demir",
                    StartedAt = new DateTime(2026, 11, 27, 8, 45, 0),
                    EndedAt = new DateTime(2026, 11, 27, 9, 12, 0),
                    LastActivityAt = new DateTime(2026, 11, 27, 9, 12, 0),
                    AnsweredCount = 5,
                    TotalQuestions = 5,
                    TabSwitchCount = 0,
                    Status = "Tamamlandı",
                    ProctorNote = "Sınav süresinde ve ihlalsiz başarıyla tamamlandı.",
                    IsActive = true,
                    Created = new DateTime(2026, 11, 27, 8, 45, 0),
                    Updated = new DateTime(2026, 11, 27, 9, 12, 0)
                },
                new ExamSession
                {
                    Id = 4,
                    ExamId = 3,
                    StudentUserName = "zeynep",
                    StudentFullName = "Zeynep Çelik",
                    StartedAt = new DateTime(2026, 11, 27, 10, 15, 0),
                    EndedAt = null,
                    LastActivityAt = new DateTime(2026, 11, 27, 10, 28, 0),
                    AnsweredCount = 2,
                    TotalQuestions = 5,
                    TabSwitchCount = 0,
                    Status = "Devam Ediyor",
                    ProctorNote = null,
                    IsActive = true,
                    Created = new DateTime(2026, 11, 27, 10, 15, 0),
                    Updated = new DateTime(2026, 11, 27, 10, 28, 0)
                },
                new ExamSession
                {
                    Id = 5,
                    ExamId = 4,
                    StudentUserName = "ayse",
                    StudentFullName = "Ayşe Kaya",
                    StartedAt = new DateTime(2026, 11, 26, 14, 0, 0),
                    EndedAt = new DateTime(2026, 11, 26, 14, 20, 0),
                    LastActivityAt = new DateTime(2026, 11, 26, 14, 20, 0),
                    AnsweredCount = 2,
                    TotalQuestions = 5,
                    TabSwitchCount = 4,
                    Status = "Sonlandırıldı",
                    ProctorNote = "[Sonlandırıldı] Sınav kuralları ihlal edildiği ve uyarıya yanıt verilmediği için gözetmen tarafından sonlandırıldı.",
                    IsActive = true,
                    Created = new DateTime(2026, 11, 26, 14, 0, 0),
                    Updated = new DateTime(2026, 11, 26, 14, 20, 0)
                }
            );
        }
    }
}
