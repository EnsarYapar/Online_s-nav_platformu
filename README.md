# Online Sınav Portalı (ASP.NET Core MVC — Ara Sınav Kapsamı)

**Online Sınav Portalı**, `.NET 10.0` ASP.NET Core MVC tabanlı, Code-First SQL Server veritabanı tasarımına, Repository desenine, AutoMapper eşleştirmesine, Cookie tabanlı kimlik doğrulamaya ve SB Admin 2 yönetim paneline sahip web uygulamasıdır.

## Özellikler
- **Code-First Veritabanı & Seed Data:** `Course`, `Exam`, `Question`, `User`, `ExamSession` tabloları ve başlangıç verileri (`SeedData`)
- **Repository Deseni:** `GenericRepository<T>` ve entity repository sınıfları (`CourseRepository`, `ExamRepository`, `QuestionRepository`, `UserRepository`, `ExamSessionRepository`)
- **ViewModel & AutoMapper:** `Models` ↔ `ViewModels` dönüşümleri (`Mapping/MapProfile.cs`)
- **Cookie Authentication & Sıkılaştırılmış Rol Yönetimi:** MD5 + Salt şifreleme (`NETCore.Encrypt`), `Claims`, `Login`, `Register`, `Logout`, `AccessDenied`, `Profile` ve `wwwroot/userPhotos/` dosya yükleme (`IFileProvider`). Yöneticiler tam CRUD ve gözetim yetkisine sahipken; üyeler yalnızca okuma ve profil işlemlerine erişebilir.
- **SB Admin 2 Yönetim Paneli:** Özet kartları, rol bazlı menü (`_SideNav.cshtml`), `AspNetCoreHero.ToastNotification` (Notyf) bildirimleri
- **CRUD Modülleri:** `CourseController` (Dersler), `ExamController` (Sınavlar - soru sayısı gösterimi), `UserController` (Üyeler - yalnızca `Admin`)
- **jQuery AJAX Modülleri:**
  - `QuestionController` (Soru bankası yönetimi - yalnızca `Admin`)
  - `ExamMonitorController` (Canlı sınav gözetimi, otomatik 5sn polling, sekme değişimi takibi, uyarı ve sınav sonlandırma - yalnızca `Admin`)

## Kurulum
1. `appsettings.json` içindeki `ConnectionStrings:sqlCon` bağlantı dizesini kendi SQL Server / LocalDB ortamınıza göre kontrol edin:
   ```json
   "ConnectionStrings": {
     "sqlCon": "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=OnlineSinavDB;Integrated Security=True;TrustServerCertificate=True"
   }
   ```
2. NuGet paketlerini geri yükleyin ve veritabanı migration işlemini uygulayın:
   ```bash
   dotnet restore
   dotnet ef database update
   ```
3. Uygulamayı başlatın:
   ```bash
   dotnet run
   ```

## Varsayılan Giriş Bilgileri (Seed Data)

| Rol | Kullanıcı Adı | Parola | E-Posta |
| --- | --- | --- | --- |
| **Admin** (`Yönetici Üye`) | `admin` | `123456` | `admin@sinavportal.com` |
| **Uye** (`Normal Üye`) | `uye` | `123456` | `uye@sinavportal.com` |
| **Uye** (`Öğrenci`) | `ayse` | `123456` | `ayse@sinavportal.com` |
| **Uye** (`Öğrenci`) | `mehmet` | `123456` | `mehmet@sinavportal.com` |
| **Uye** (`Öğrenci`) | `zeynep` | `123456` | `zeynep@sinavportal.com` |

> **Not:** `Admin` rolündeki kullanıcı tüm modüllere, `Sorular`, `Sınav Gözetimi` ve `Üyeler` menülerine erişebilir. `Uye` rolündeki kullanıcı ise yalnızca yönetim paneline, `Dersler` ve `Sınavlar` listelerine (salt okunur) ve kendi `Profil` sayfasına erişebilir; admin eylemlerine veya doğrudan URL erişiminde `/Home/AccessDenied` sayfasına yönlendirilir.
