# Online Sınav Portalı

İnternet Programcılığı I dersi final ödevi kapsamında geliştirilmiş ASP.NET Core MVC uygulamasıdır.

## Özellikler

- Ders ve sınav yönetimi (ekleme, düzenleme, silme, listeleme)
- Öğrenci bazlı sınav atama (`Exam/Assign`)
- AJAX ile soru yönetimi (`Question`) ve canlı sınav gözetimi (`ExamMonitor`)
- ASP.NET Core Identity ile kayıt, giriş ve dinamik rol yönetimi (`Admin`, `Uye`)
- SignalR (`/general-hub`) ile yönetici panelinde anlık ders, sınav ve oturum bildirimleri
- Öğrenci sınav çözme ekranı, geri sayım sayacı ve sınav sonuçları (`StudentExam`)

## Kurulum

1. `appsettings.json` içindeki `sqlCon` bağlantı adresini kendi SQL Server ayarınıza göre düzenleyin.
2. Veritabanını oluşturmak için çalıştırın:
   ```bash
   dotnet ef database update
   ```
3. Projeyi başlatın:
   ```bash
   dotnet run
   ```

## Hazır Kullanıcılar

- Yönetici (`Admin`): `yonetici` / `Yonetici123!`
- Öğrenci 1 (`Uye`): `ogrenci1` / `Ogrenci1!` (Sınav 1)
- Öğrenci 2 (`Uye`): `ogrenci2` / `Ogrenci2!` (Sınav 2)
- Öğrenci 3 (`Uye`): `ogrenci3` / `Ogrenci3!` (Sınav 3)
