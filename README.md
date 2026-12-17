# Personel Takip Sistemi

ASP.NET Core MVC ve Entity Framework Core kullanılarak geliştirilmiş, rol tabanlı yetkilendirmeye sahip kurumsal personel, departman ve izin yönetim uygulamasıdır.

# Özellikleri

- **Rol Tabanlı Yetkilendirme (ASP.NET Core Identity):** `Yonetici` ve `Personel` rolleri ile sayfa ve işlem bazlı erişim kontrolü. Yetkisiz erişimlerde özel Türkçe **Yetkisiz Erişim (`AccessDenied`)** ekranı.
- **Yönetici Dashboard:** Aktif personel sayısı, aktif departman sayısı, bekleyen izin talepleri, son izin talepleri tablosu ve canlı sistem hareketleri (`AuditLog`) özeti.
- **Personel Yönetimi:** Personel ekleme, düzenleme ve fiziksel silme yerine **Aktif / Pasif (`IsActive`)** durum geçişi.
- **Departman Yönetimi:** Departman ekleme, düzenleme ve aktif/geçmiş personel kaydı bulunan departmanların silinmesini engelleyen bütünlük kısıtları.
- **İzin Talebi İş Akışı:** Personellerin kendi izin taleplerini oluşturup takip edebilmesi; yöneticilerin talepleri onaylayıp reddedebilmesi.
- **Denetim Kaydı (`AuditLog`):** Personel, departman ve izin işlemleri için kim tarafından, ne zaman ve hangi işlemin yapıldığının otomatik kaydedilmesi.
- **Modern Kurumsal Arayüz:** Bootstrap 5, Bootstrap Icons ve özel CSS ile duyarlı (responsive) tasarım.

# Kullanılan Teknolojiler

- **Backend:** ASP.NET Core MVC, C#
- **Veritabanı & ORM:** Entity Framework Core, SQL Server
- **Kimlik Doğrulama:** ASP.NET Core Identity
- **Frontend:** Razor Views, Bootstrap 5, Bootstrap Icons, CSS3

# Proje Yapısı

- `Controllers/` — `HomeController`, `EmployeesController`, `DepartmentsController`, `LeaveRequestsController`
- `Models/` — `Department`, `Employee`, `LeaveRequest`, `AuditLog`, `ApplicationUser`, `Enums`
- `Data/` — `ApplicationDbContext`, `DbInitializer`
- `Views/` — Modül bazlı Razor görünümleri ve `_Layout.cshtml`
- `wwwroot/css/site.css` — Kurumsal tema ve dashboard stilleri

# Kurulum

1. Depoyu klonla:
   ```bash
   git clone [https://github.com/hafsakus/PersonelTtakip.git](https://github.com/hafsakus/PersonelTtakip.git)
