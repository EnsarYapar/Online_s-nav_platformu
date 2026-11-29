# Online Sınav Portalı (ASP.NET Core MVC)

`.NET 10.0` ASP.NET Core MVC tabanlı, Code-First SQL Server veritabanı, `GenericRepository<T>`, AutoMapper, Cookie Authentication ve SB Admin 2 yönetim paneli kullanan çevrimiçi sınav uygulamasıdır.

## Projenin Amacı

Bu proje, **İnternet Programcılığı I** dersi kapsamında (Proje #7: Online Sınav Portalı) geliştirilmiştir. Projenin amacı; yöneticilerin (eğitmenlerin) dersleri, sınavları, çoktan seçmeli soru bankasını, üyeleri ve aktif sınav oturumlarını tek bir yönetim panelinden yönetebildiği, öğrencilerin (üyelerin) ise ana sayfadan ders seçerek aktif sınavlara süreli olarak katılabildiği ve sınav sonunda anlık değerlendirme sonuçlarını görüntüleyebildiği merkezi bir çevrimiçi sınav platformu sunmaktır.

## Projenin Özellikleri

- **Yönetim Paneli (SB Admin 2):**
  - Özet istatistik kartları (toplam ders, sınav, soru, üye) ve son eklenen sınavlar tablosu (`AdminController`).
  - **Ders Yönetimi (`CourseController`):** Ders ekleme, düzenleme, silme ve listeleme; üzerinde kayıtlı sınav bulunan derslerin silinmesini engelleyen iş kuralı.
  - **Sınav Yönetimi (`ExamController`):** Ders bazlı sınav oluşturma (süre, başlangıç/bitiş tarihi, geçme notu, aktiflik), düzenleme, silme ve soru sayısı gösterimi; üzerinde kayıtlı soru bulunan sınavların silinmesini engelleyen iş kuralı.
  - **Üye Yönetimi (`UserController`):** Üye ekleme, düzenleme, silme (yönetici üye silme korumalı) ve profil fotoğrafı destekli kullanıcı profili güncelleme.
- **AJAX Modülleri:**
  - **Soru Bankası Yönetimi (`QuestionController`):** Sayfa yenilenmeden sınava göre filtreleme, çoktan seçmeli (A/B/C/D) soru ekleme, düzenleme ve silme işlemleri (`ResultModel` ve jQuery `$.ajax`).
  - **Canlı Sınav Gözetimi (`ExamMonitorController`):** Devam eden sınav oturumlarını listeleme, 5 saniyede bir otomatik yenileme, sekme değiştirme sayacı takibi, gözetmen notu kaydetme, öğrenciye uyarı gönderme ve oturumu sonlandırma.
- **Öğrenci Sınav Akışı (`HomeController` & `StudentExamController`):**
  - Ana sayfada aktif derslere göre sınavları filtreleme ve sınav kartları üzerinden sınava başlama.
  - Yöneticilerin eklediği aktif çoktan seçmeli sorulardan oluşan sınav ekranı, geri sayım sayacı ve süre dolduğunda otomatik sınav teslimi.
  - Sekme değişimi algılama, gözetmen uyarılarını ekranda gösterme ve oturum sonlandırıldığında otomatik gönderim.
  - Sunucu taraflı otomatik puanlama ve detaylı sonuç ekranı (alınan puan, Geçti/Kaldı durumu, doğru/yanlış/boş soru sayıları).
- **Kimlik Doğrulama, Yetkilendirme ve Mimari:**
  - Cookie bazlı oturum açma, yeni üye kaydı, çıkış yapma ve yetkisiz erişim (`/Home/AccessDenied`) yönlendirmesi.
  - MD5 + Salt parola şifreleme (`NETCore.Encrypt`) ve `wwwroot/userPhotos/` klasörüne profil fotoğrafı yükleme (`IFileProvider`).
  - SQL Server Code-First yaklaşımı, `SeedData` ile hazır başlangıç verileri, EF Core Migrations, `GenericRepository<T>` + somut repository sınıfları, ViewModel + AutoMapper (`MapProfile`) ve Notyf bildirimleri.

## Kullanılan Teknolojiler

- **Backend:** `.NET 10.0`, ASP.NET Core MVC, Entity Framework Core (Code-First) & SQL Server
- **Mimari & Kütüphaneler:** Generic Repository Pattern, AutoMapper (`13.0.1`), `NETCore.Encrypt` (`2.1.1`), `AspNetCoreHero.ToastNotification` (`1.1.0`)
- **Frontend:** Bootstrap 4 / 5, SB Admin 2 Yönetim Paneli Teması, jQuery & AJAX

## Roller ve Yetkiler
- **Admin (`Yönetici Üye`):**
  - Giriş yaptığında **Yönetim Paneli** (`/Admin/Index`) sayfasına yönlenir.
  - **Dersler** (`/Course`), **Sınavlar** (`/Exam`), **Sorular [AJAX]** (`/Question`), **Sınav Gözetimi [AJAX]** (`/ExamMonitor`) ve **Üyeler** (`/User`) modüllerine tam erişir.
- **Uye (`Normal Üye`):**
  - Giriş yaptığında **Ana Sayfa** (`/Home/Index`) ekranına yönlenir.
  - Derslere göre aktif sınavları filtreleyebilir, süreli çoktan seçmeli **sınav ekranına** (`/StudentExam/Start/{id}`) girebilir, sürenin bitiminde veya bitir butonuna bastığında **sonuç ekranını** (`/StudentExam/Result/{id}`) ve kendi **Profil** sayfasını (`/User/Profile`) görüntüleyebilir.
  - `/Admin` ve tüm yönetim sayfalarına erişmeye çalıştığında `/Home/AccessDenied` sayfasına yönlendirilir.

## Kurulum
1. `appsettings.json` içindeki `ConnectionStrings:sqlCon` bağlantı dizesini kendi SQL Server / LocalDB ortamınıza göre kontrol edin:
   ```json
   "ConnectionStrings": {
     "sqlCon": "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=OnlineSinavDB;Integrated Security=True;TrustServerCertificate=True"
   }
   ```
2. NuGet paketlerini yükleyin ve veritabanını güncelleyin:
   ```bash
   dotnet restore
   dotnet ef database update
   ```
3. Uygulamayı başlatın:
   ```bash
   dotnet run
   ```

## Varsayılan Kullanıcılar (Seed Data)

| Rol | Kullanıcı Adı | Parola | E-Posta |
| --- | --- | --- | --- |
| **Admin** | `admin` | `123456` | `admin@sinavportal.com` |
| **Uye** | `uye` | `123456` | `uye@sinavportal.com` |
| **Uye** | `ayse` | `123456` | `ayse@sinavportal.com` |
| **Uye** | `mehmet` | `123456` | `mehmet@sinavportal.com` |
| **Uye** | `zeynep` | `123456` | `zeynep@sinavportal.com` |
