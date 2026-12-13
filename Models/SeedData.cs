using Microsoft.EntityFrameworkCore;

namespace Online_sınav_platformu.Models
{
    public static class SeedData
    {
        public static void Seed(this ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Course>().HasData(
                new Course() { Id = 1, Code = "BIL101", Name = "İnternet Programcılığı", Description = "ASP.NET Core MVC ile web uygulama geliştirme", IsActive = true, Created = new DateTime(2026, 11, 18, 10, 15, 0), Updated = new DateTime(2026, 11, 18, 10, 15, 0) },
                new Course() { Id = 2, Code = "BIL204", Name = "Veritabanı Yönetimi", Description = "SQL Server, tablo tasarımı ve temel sorgular", IsActive = true, Created = new DateTime(2026, 11, 19, 14, 30, 0), Updated = new DateTime(2026, 11, 19, 14, 30, 0) },
                new Course() { Id = 3, Code = "BIL108", Name = "C# Programlama", Description = "Nesne yönelimli programlama temelleri", IsActive = true, Created = new DateTime(2026, 11, 20, 11, 5, 0), Updated = new DateTime(2026, 11, 20, 11, 5, 0) }
            );

            modelBuilder.Entity<Exam>().HasData(
                new Exam() { Id = 1, Title = "İnternet Programcılığı Vize", Description = "MVC yapısı, controller ve razor kullanımı", DurationMinutes = 40, StartDate = new DateTime(2026, 11, 20, 9, 0, 0), EndDate = new DateTime(2027, 1, 31, 18, 0, 0), PassScore = 50, CourseId = 1, IsActive = true, Created = new DateTime(2026, 11, 20, 15, 20, 0), Updated = new DateTime(2026, 11, 20, 15, 20, 0) },
                new Exam() { Id = 2, Title = "SQL Temel Sorgular Testi", Description = "SELECT, JOIN ve anahtar kavramları", DurationMinutes = 30, StartDate = new DateTime(2026, 11, 21, 9, 0, 0), EndDate = new DateTime(2027, 1, 31, 18, 0, 0), PassScore = 50, CourseId = 2, IsActive = true, Created = new DateTime(2026, 11, 21, 16, 40, 0), Updated = new DateTime(2026, 11, 21, 16, 40, 0) },
                new Exam() { Id = 3, Title = "C# Nesne Yönelimli Quiz", Description = "Sınıf, kalıtım ve arayüz soruları", DurationMinutes = 25, StartDate = new DateTime(2026, 11, 22, 10, 0, 0), EndDate = new DateTime(2027, 1, 31, 18, 0, 0), PassScore = 60, CourseId = 3, IsActive = true, Created = new DateTime(2026, 11, 22, 11, 10, 0), Updated = new DateTime(2026, 11, 22, 11, 10, 0) }
            );

            modelBuilder.Entity<Question>().HasData(
                new Question() { Id = 1, ExamId = 1, QuestionText = "MVC yapısında kullanıcı isteğini ilk karşılayan bölüm hangisidir?", OptionA = "View", OptionB = "Controller", OptionC = "Model", OptionD = "Layout", CorrectOption = "B", Points = 30, IsActive = true, Created = new DateTime(2026, 11, 21, 10, 0, 0), Updated = new DateTime(2026, 11, 21, 10, 0, 0) },
                new Question() { Id = 2, ExamId = 1, QuestionText = "Razor sayfasında C# kodu yazmak için hangi işaret kullanılır?", OptionA = "@", OptionB = "#", OptionC = "$", OptionD = "%", CorrectOption = "A", Points = 30, IsActive = true, Created = new DateTime(2026, 11, 21, 10, 5, 0), Updated = new DateTime(2026, 11, 21, 10, 5, 0) },
                new Question() { Id = 3, ExamId = 1, QuestionText = "Sayfa yenilenmeden sunucuya istek atmak için jQuery'de hangisi kullanılır?", OptionA = "$.hide()", OptionB = "$.css()", OptionC = "$.ajax()", OptionD = "$.val()", CorrectOption = "C", Points = 40, IsActive = true, Created = new DateTime(2026, 11, 21, 10, 12, 0), Updated = new DateTime(2026, 11, 21, 10, 12, 0) },

                new Question() { Id = 4, ExamId = 2, QuestionText = "Tablodan kayıt okumak için hangi SQL komutu yazılır?", OptionA = "INSERT", OptionB = "UPDATE", OptionC = "DELETE", OptionD = "SELECT", CorrectOption = "D", Points = 30, IsActive = true, Created = new DateTime(2026, 11, 22, 13, 0, 0), Updated = new DateTime(2026, 11, 22, 13, 0, 0) },
                new Question() { Id = 5, ExamId = 2, QuestionText = "Tablodaki satırları tekil olarak ayıran anahtar hangisidir?", OptionA = "PRIMARY KEY", OptionB = "FOREIGN KEY", OptionC = "DEFAULT", OptionD = "CHECK", CorrectOption = "A", Points = 30, IsActive = true, Created = new DateTime(2026, 11, 22, 13, 6, 0), Updated = new DateTime(2026, 11, 22, 13, 6, 0) },
                new Question() { Id = 6, ExamId = 2, QuestionText = "İki tabloda sadece eşleşen satırları getiren JOIN hangisidir?", OptionA = "LEFT JOIN", OptionB = "INNER JOIN", OptionC = "RIGHT JOIN", OptionD = "CROSS JOIN", CorrectOption = "B", Points = 40, IsActive = true, Created = new DateTime(2026, 11, 22, 13, 15, 0), Updated = new DateTime(2026, 11, 22, 13, 15, 0) },

                new Question() { Id = 7, ExamId = 3, QuestionText = "C# dilinde bir sınıftan miras almak için hangi işaret kullanılır?", OptionA = "->", OptionB = "::", OptionC = ":", OptionD = "=>", CorrectOption = "C", Points = 30, IsActive = true, Created = new DateTime(2026, 11, 23, 16, 0, 0), Updated = new DateTime(2026, 11, 23, 16, 0, 0) },
                new Question() { Id = 8, ExamId = 3, QuestionText = "Doğrudan new ile örneği oluşturulamayan sınıf hangisiyle tanımlanır?", OptionA = "abstract", OptionB = "sealed", OptionC = "static", OptionD = "const", CorrectOption = "A", Points = 30, IsActive = true, Created = new DateTime(2026, 11, 23, 16, 8, 0), Updated = new DateTime(2026, 11, 23, 16, 8, 0) },
                new Question() { Id = 9, ExamId = 3, QuestionText = "Sınıfların uygulaması gereken metotları tanımlayan yapı hangisidir?", OptionA = "struct", OptionB = "enum", OptionC = "record", OptionD = "interface", CorrectOption = "D", Points = 40, IsActive = true, Created = new DateTime(2026, 11, 23, 16, 14, 0), Updated = new DateTime(2026, 11, 23, 16, 14, 0) }
            );

            modelBuilder.Entity<ExamSession>().HasData(
                new ExamSession() { Id = 1, ExamId = 1, StudentUserName = "ogrenci1", StudentFullName = "Can Aydın", StartedAt = new DateTime(2026, 11, 27, 10, 5, 0), EndedAt = null, LastActivityAt = new DateTime(2026, 11, 27, 10, 18, 0), AnsweredCount = 1, TotalQuestions = 3, TabSwitchCount = 1, Status = "Devam Ediyor", ProctorNote = null, IsActive = true, Created = new DateTime(2026, 11, 27, 10, 5, 0), Updated = new DateTime(2026, 11, 27, 10, 18, 0) },
                new ExamSession() { Id = 2, ExamId = 2, StudentUserName = "ogrenci2", StudentFullName = "Elif Karahan", StartedAt = new DateTime(2026, 11, 25, 14, 10, 0), EndedAt = new DateTime(2026, 11, 25, 14, 28, 0), LastActivityAt = new DateTime(2026, 11, 25, 14, 28, 0), AnsweredCount = 3, TotalQuestions = 3, TabSwitchCount = 0, Score = 70, MaxScore = 100, CorrectCount = 2, WrongCount = 1, IsPassed = true, Status = "Tamamlandı", ProctorNote = null, IsActive = true, Created = new DateTime(2026, 11, 25, 14, 10, 0), Updated = new DateTime(2026, 11, 25, 14, 28, 0) }
            );
        }
    }
}
