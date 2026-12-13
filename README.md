# Online Sınav Portalı (ASP.NET Core MVC — Final Kapsamı)

`.NET 10.0` ASP.NET Core MVC tabanlı; **ASP.NET Core Identity**, **Dinamik Rol Yönetimi**, **SignalR**, **Öğrenci Bazlı Sınav Atama**, `GenericRepository<T>`, AutoMapper ve SB Admin 2 yönetim paneli kullanan çevrimiçi sınav platformudur.

## Özellikler
- **ASP.NET Core Identity & Türkçe Hata Mesajları:** `AppUser` (`FullName`, `PhotoUrl`), `AppRole`, `IdentityDbContext<AppUser, AppRole, string>`, `ErrorDescription : IdentityErrorDescriber`, kilitleme politikası (3 hatalı girişte 3 dakika kilitleme) ve `OnlineSinavIdentityCookie`.
- **Dinamik Rol Yönetimi (`User/UserRole`):** `Admin` yetkili kullanıcılar üyelerin rollerini (`Admin` / `Uye`) dinamik olarak ekleyip kaldırabilir.
- **Öğrenci Bazlı Sınav Atama (`Exam/Assign`):** Sınavlar yalnızca atanan `Uye` öğrencilerine gösterilir; atanmamış sınavlara doğrudan URL erişimi sunucu tarafında engellenir.
- **SignalR Gerçek Zamanlı Bildirimler (`/general-hub`):** Ders, sınav ve canlı oturum olayları (`onCourseChange`, `onExamChange`, `onSessionUpdate`) `Admin/Index` ve `ExamMonitor/Index` ekranlarına anlık yansır.
- **Öğrenci Sınav ve Sonuç Ekranları:** Ders filtreli `Atanan Sınavlarım`, süreli çoktan seçmeli sınav çözme, sekme değişimi takibi, otomatik gönderim ve `Sınav Sonuçlarım` (`/StudentExam/MyResults`) sayfası.

## Kurulum
1. `appsettings.json` içindeki `ConnectionStrings:sqlCon` bağlantı dizesini SQL Server ortamınıza göre kontrol edin:
   ```json
   "ConnectionStrings": {
     "sqlCon": "Data Source=.;Initial Catalog=OnlineSinavDB;Integrated Security=True;TrustServerCertificate=True"
   }
   ```
2. Paketleri geri yükleyin ve veritabanı migration işlemini uygulayın:
   ```bash
   dotnet restore
   dotnet ef database update
   ```
3. Uygulamayı başlatın (`IdentitySeed` başlangıçta rolleri, kullanıcıları ve örnek sınav atamalarını otomatik oluşturur):
   ```bash
   dotnet run
   ```

## Varsayılan Kullanıcılar (Seed Data)

| Rol | Kullanıcı Adı | Parola | Adı Soyadı | E-Posta | Atanan Sınav |
| --- | --- | --- | --- | --- | --- |
| **Admin** | `yonetici` | `Yonetici123!` | Caner Yıldız | `yonetici@sinavportal.com` | Tüm sınavlar (Yönetim) |
| **Uye** | `ogrenci1` | `Ogrenci1!` | Can Aydın | `can@sinavportal.com` | Sınav 1 (`İnternet Programcılığı Vize`) |
| **Uye** | `ogrenci2` | `Ogrenci2!` | Elif Karahan | `elif@sinavportal.com` | Sınav 2 (`SQL Temel Sorgular Testi`) |
| **Uye** | `ogrenci3` | `Ogrenci3!` | Burak Özkan | `burak@sinavportal.com` | Sınav 3 (`C# Nesne Yönelimli Quiz`) |
