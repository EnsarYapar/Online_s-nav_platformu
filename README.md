# Online Sınav Portalı (ASP.NET Core MVC)

`.NET 10.0` ASP.NET Core MVC tabanlı, Code-First SQL Server veritabanı, `GenericRepository<T>`, AutoMapper, Cookie Authentication ve SB Admin 2 yönetim paneli kullanan çevrimiçi sınav uygulamasıdır.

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
