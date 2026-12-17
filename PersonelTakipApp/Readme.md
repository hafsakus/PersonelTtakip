# Personel Takip Sistemi (PersonelTakipApp)

ASP.NET Core MVC ve Entity Framework Core kullanýlarak geliþtirilmiþ, rol tabanlý yetkilendirmeye sahip kurumsal personel, departman ve izin yönetim uygulamasýdýr.

## Özellikler

- **Rol Tabanlý Yetkilendirme (ASP.NET Core Identity):** `Yonetici` ve `Personel` rolleri ile sayfa ve iþlem bazlý eriþim kontrolü. Yetkisiz eriþimlerde özel Türkçe **Yetkisiz Eriþim (`AccessDenied`)** ekraný.
- **Yönetici Dashboard:** Aktif personel sayýsý, aktif departman sayýsý, bekleyen izin talepleri, son izin talepleri tablosu ve canlý sistem hareketleri (`AuditLog`) özeti.
- **Personel Yönetimi:** Personel ekleme, düzenleme ve fiziksel silme yerine **Aktif / Pasif (`IsActive`)** durum geçiþi.
- **Departman Yönetimi:** Departman ekleme, düzenleme ve aktif/geçmiþ personel kaydý bulunan departmanlarýn silinmesini engelleyen bütünlük kýsýtlarý.
- **Ýzin Talebi Ýþ Akýþý:** Personellerin kendi izin taleplerini oluþturup takip edebilmesi; yöneticilerin talepleri onaylayýp reddedebilmesi.
- **Denetim Kaydý (`AuditLog`):** Personel, departman ve izin iþlemleri için kim tarafýndan, ne zaman ve hangi iþlemin yapýldýðýnýn otomatik kaydedilmesi.
- **Modern Kurumsal Arayüz:** Bootstrap 5, Bootstrap Icons ve özel CSS ile duyarlý (responsive) tasarým.

## Kullanýlan Teknolojiler

- **Backend:** ASP.NET Core MVC, C#
- **Veritabaný & ORM:** Entity Framework Core, SQL Server
- **Kimlik Doðrulama:** ASP.NET Core Identity
- **Frontend:** Razor Views, Bootstrap 5, Bootstrap Icons, CSS3

## Proje Yapýsý

- `Controllers/` — `HomeController`, `EmployeesController`, `DepartmentsController`, `LeaveRequestsController`
- `Models/` — `Department`, `Employee`, `LeaveRequest`, `AuditLog`, `ApplicationUser`, `Enums`
- `Data/` — `ApplicationDbContext`, `DbInitializer`
- `Views/` — Modül bazlý Razor görünümleri ve `_Layout.cshtml`
- `wwwroot/css/site.css` — Kurumsal tema ve dashboard stilleri

## Kurulum ve Çalýþtýrma

1. Depoyu klonlayýn:
   ```bash
   git clone [https://github.com/hafsakus/PersonelTtakip.git](https://github.com/hafsakus/PersonelTtakip.git)