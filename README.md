# 🛡️ SecurityMasterclass

SecurityMasterclass, ASP.NET Core 9.0 ile geliştirilen; güvenli kimlik doğrulama, şirket bazlı kullanıcı yönetimi, rol yönetimi, gerçek zamanlı mesajlaşma, güvenlik olayları ve audit log özelliklerini bir araya getiren modern bir kurumsal yönetim platformudur.

Proje başlangıçta ASP.NET Core Identity ve güvenlik mekanizmalarını öğrenmek amacıyla geliştirilmiş, zamanla **multi-tenant SaaS mimarisine uygun bir kurumsal güvenlik ve iletişim platformuna** dönüştürülmeye başlanmıştır.

---

## 🚀 Projenin Amacı

SecurityMasterclass'ın temel amacı şirketlerin;

- Kullanıcılarını yönetebilmesi
- Firma bazlı roller oluşturabilmesi
- Kullanıcıları e-posta daveti ile sisteme dahil edebilmesi
- Güvenli şekilde mesajlaşabilmesi
- Yetkisiz erişimleri takip edebilmesi
- Güvenlik olaylarını görüntüleyebilmesi
- Sistem aktivitelerini audit log üzerinden inceleyebilmesi

için merkezi bir platform sağlamaktır.

Uzun vadeli hedef, sistemi merkezi olarak barındırılan **multi-tenant SaaS ürünü** haline getirmektir.

---

# ✨ Mevcut Özellikler

## 🔐 Authentication & Identity

- ASP.NET Core Identity
- Kullanıcı kayıt sistemi
- Giriş / çıkış işlemleri
- Benzersiz e-posta kontrolü
- E-posta doğrulama
- Şifremi unuttum
- Şifre sıfırlama
- Kullanıcı profil yönetimi
- Account lockout
- Başarısız giriş denemesi takibi
- Admin tarafından kullanıcı kilidi kaldırma

---

## 👮 Authorization

- Identity Role sistemi
- `Admin` ve `User` sistem rolleri
- Role-based authorization
- Claims
- Policy-based authorization
- Özel Access Denied ekranı
- Department bazlı policy örneği

---

## 🏢 Company Management

Sistem içerisinde şirketler ayrı olarak yönetilebilmektedir.

Mevcut özellikler:

- Firma oluşturma
- Firma listeleme
- Firma detay ekranı
- Kullanıcıları firmaya bağlama
- Firma kullanıcılarını görüntüleme
- Firma bazlı özel roller
- Firma rolü oluşturma
- Firma rolü atama
- Firma kullanıcı sayısı
- Firma rol sayısı

Örnek yapı:

```text
ABC Hukuk Bürosu
│
├── Muhasebe
├── Avukat
├── Sekreter
└── Firma Admin
```

Firma rolleri global Identity rollerinden ayrı tutulmaktadır.

Bu sayede farklı firmalar kendi organizasyon yapılarına uygun roller oluşturabilir.

---

## ✉️ Kullanıcı Davet Sistemi

Firma yöneticisi tarafından yeni kullanıcı oluşturulduğunda kullanıcıya e-posta üzerinden davet gönderilebilir.

Akış:

```text
Admin
   ↓
Firma seçimi
   ↓
Yeni kullanıcı oluşturma
   ↓
Firma rolü atama
   ↓
Davet e-postası
   ↓
Kullanıcı kendi şifresini oluşturur
   ↓
Hesap aktif edilir
   ↓
Kullanıcı giriş yapabilir
```

Kullanıcı parolası yönetici tarafından belirlenmez.

Kullanıcı kendi e-posta adresine gönderilen güvenli bağlantı üzerinden şifresini oluşturur.

---

## 💬 Internal Messaging

Platform içerisinde kullanıcıların birbirleriyle mesajlaşabilmesini sağlayan dahili mesajlaşma sistemi bulunmaktadır.

Özellikler:

- Yeni mesaj gönderme
- Gelen kutusu
- Giden kutusu
- Mesaj detayları
- Mesaj yanıtlama
- Okundu / okunmadı takibi
- Yıldızlı mesajlar
- Gönderen ve alıcı için bağımsız silme
- Soft delete
- Gelen kutusu filtreleme
- Okunmamış mesaj sayısı

---

## ⚡ Real-Time Notifications

SignalR kullanılarak gerçek zamanlı bildirim sistemi geliştirilmiştir.

Yeni mesaj geldiğinde:

- Bildirim gösterilir
- Okunmamış mesaj sayısı güncellenir
- Toast notification görüntülenir
- Bildirim üzerinden mesaj detayına erişilebilir

---

## 🛡️ Security Events

Sistem içerisinde oluşan önemli güvenlik olayları kayıt altına alınmaktadır.

Örnek olaylar:

- Başarısız giriş denemeleri
- Tekrarlanan başarısız girişler
- Hesap kilitlenmesi
- Yetkisiz sayfa erişimi
- Access Denied olayları
- Admin tarafından hesap kilidi kaldırılması

Security Event kayıtlarında:

- Kullanıcı
- Event Type
- Severity
- IP Address
- Request Path
- Açıklama
- Tarih
- Resolve durumu

tutulmaktadır.

---

## 📋 Audit Logging

Sistem üzerinde yapılan kritik işlemler Audit Log üzerinden takip edilmektedir.

Örnek kayıtlar:

- Login
- Failed Login
- Kullanıcı rolü değiştirme
- Kullanıcı kilidi kaldırma
- Firma değiştirme
- Firma rolü atama
- Mesaj işlemleri

Audit Log kayıtlarında:

```text
User
Action
Controller
IP Address
Date
Success
Description
```

bilgileri tutulmaktadır.

---

## 📊 Admin Dashboard

Admin panelinde sistemin genel durumunu gösteren dashboard bulunmaktadır.

Dashboard içerisinde:

- Kullanıcı istatistikleri
- Güvenlik olayları
- Audit aktiviteleri
- Grafikler
- Sistem sağlık skoru
- Son aktiviteler
- Güvenlik özetleri

görüntülenmektedir.

Arayüz dark/light dashboard tasarımına uygun şekilde geliştirilmektedir.

---

# 🏗️ Proje Mimarisi

Proje katmanlı mimari kullanmaktadır.

```text
SecurityMasterclass
│
├── SecurityMasterclass.EntityLayer
│
├── SecurityMasterclass.DataAccessLayer
│
├── SecurityMasterclass.BusinessLayer
│
└── SecurityMasterclass.WebUI
```

### EntityLayer

Domain entity'lerini içerir.

Örnek:

```text
AppUser
AppRole
Company
CompanyRole
Message
AuditLog
SecurityEvent
```

### DataAccessLayer

- Entity Framework Core
- DbContext
- SQL Server bağlantısı
- Migration yönetimi

### BusinessLayer

İş kurallarının ve servislerin konumlandırılması için ayrılmış business katmanıdır.

### WebUI

- ASP.NET Core MVC
- Controllers
- Views
- ViewModels
- Identity
- SignalR
- E-mail services

---

# 🧰 Kullanılan Teknolojiler

### Backend

- C#
- .NET 9
- ASP.NET Core MVC
- ASP.NET Core Identity
- Entity Framework Core 9
- LINQ

### Database

- Microsoft SQL Server 2022
- Entity Framework Core Code First
- EF Core Migrations

### Real-Time

- SignalR

### Frontend

- Razor Views
- HTML
- CSS
- JavaScript
- Bootstrap
- Chart.js

### Security

- ASP.NET Core Identity
- Role Based Authorization
- Claims
- Policy Based Authorization
- Anti-Forgery Token
- Account Lockout
- Audit Logging
- Security Event Tracking

### E-Mail

- SMTP
- Gmail App Password
- E-mail Confirmation
- Password Reset
- User Invitation

### Version Control

- Git
- GitHub

---

# 🗄️ Database Yapısı

Projede bulunan önemli tablolar:

```text
AspNetUsers
AspNetRoles
AspNetUserRoles
AspNetUserClaims

Companies
CompanyRoles

Messages

AuditLogs

SecurityEvents
```

Kullanıcılar bir firmaya bağlı olabilir:

```text
AppUser
   ↓
CompanyId
   ↓
Company
```

ve firma içerisinde özel bir role sahip olabilir:

```text
AppUser
   ↓
CompanyRoleId
   ↓
CompanyRole
```

---

# 🔄 Firma Rolü ve Sistem Rolü Ayrımı

Sistemde iki farklı rol sistemi kullanılmaktadır.

### Sistem Rolleri

ASP.NET Identity tarafından yönetilir.

```text
Admin
User
```

### Firma Rolleri

Firmaya özgüdür.

Örneğin:

```text
ABC Hukuk
├── Muhasebe
├── Avukat
└── Sekreter
```

Başka bir şirket aynı veya tamamen farklı rollere sahip olabilir.

Bu yapı tenant bazlı organizasyon yönetiminin temelini oluşturmaktadır.

---

# ⚙️ Kurulum

Projeyi klonlayın:

```bash
git clone https://github.com/huseyingulistan/SecurityMasterclass.git
```

Proje dizinine geçin:

```bash
cd SecurityMasterclass
```

`appsettings.json` içerisinde SQL Server bağlantınızı tanımlayın:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=YOUR_SERVER;Database=SecurityMasterclassDb;Trusted_Connection=True;TrustServerCertificate=True;"
}
```

Migration'ları veritabanına uygulayın:

```powershell
EntityFrameworkCore\Update-Database -Project SecurityMasterclass.DataAccessLayer -StartupProject SecurityMasterclass.WebUI
```

Ardından projeyi çalıştırın.

---

# 🔑 E-Mail Ayarları

SMTP bilgileri kaynak kod içerisinde tutulmamalıdır.

Development ortamında **User Secrets** kullanılması önerilmektedir.

Örnek yapı:

```json
{
  "EmailSettings": {
    "Host": "smtp.gmail.com",
    "Port": 587,
    "SenderEmail": "YOUR_EMAIL",
    "AppPassword": "YOUR_APP_PASSWORD"
  }
}
```

> ⚠️ Gerçek e-posta şifresi veya App Password hiçbir zaman GitHub repository içerisinde paylaşılmamalıdır.

---

# 🛣️ Roadmap

Projenin aktif geliştirme süreci devam etmektedir.

Planlanan geliştirmeler:

- [x] ASP.NET Core Identity
- [x] Authentication
- [x] Email Confirmation
- [x] Password Reset
- [x] Role Management
- [x] Claims & Policy Authorization
- [x] Internal Messaging
- [x] SignalR Notifications
- [x] Audit Logging
- [x] Security Events
- [x] Company Management
- [x] Company Roles
- [x] Company User Management
- [x] E-mail User Invitation
- [ ] Company Admin authorization
- [ ] Permission-based authorization
- [ ] Strict tenant isolation
- [ ] Tenant-aware messaging
- [ ] Company user activation / deactivation
- [ ] Invitation resend mechanism
- [ ] Advanced role management
- [ ] Global exception handling
- [ ] Rate limiting
- [ ] Health checks
- [ ] Automated tests
- [ ] Integration tests
- [ ] Tenant isolation tests
- [ ] Docker
- [ ] CI/CD
- [ ] Staging environment
- [ ] Production deployment
- [ ] HTTPS / domain configuration
- [ ] Monitoring
- [ ] Automated backups
- [ ] AI-assisted security analysis

---

# 🧠 Gelecek Hedefler

Projenin ileri aşamalarında AI destekli özellikler planlanmaktadır.

Örnek:

- Mesaj özetleme
- Profesyonel cevap önerileri
- Mesaj öncelik analizi
- İçerik risk analizi
- Güvenlik olaylarının AI ile değerlendirilmesi
- Şüpheli kullanıcı davranışlarının analiz edilmesi
- Admin için güvenlik özetleri

---

# 🔒 Multi-Tenant SaaS Hedefi

Projenin nihai mimarisi:

```text
SecurityMasterclass
│
├── Company A
│   ├── Company Admin
│   └── Users
│
├── Company B
│   ├── Company Admin
│   └── Users
│
└── Platform Admin
```

Platform Admin tüm sistemi yönetebilirken şirket yöneticileri yalnızca kendi şirketlerini yönetebilecektir.

> Multi-tenant izolasyonu halen geliştirme aşamasındadır ve production kullanımı öncesinde bütün veri erişim noktalarında tenant kontrolü uygulanacaktır.

---

# 📌 Proje Durumu

🚧 **Active Development**

Proje şu anda çalışan demo / MVP seviyesindedir.

Ana fonksiyonlar kullanılabilir durumdadır ancak production ortamına geçmeden önce tenant izolasyonu, automated tests, security hardening, monitoring ve deployment çalışmaları tamamlanacaktır.

---

# 👨‍💻 Developer

**Hüseyin Gülistan**

Software Engineer  
Full Stack .NET Developer

Technologies:

`C#` `ASP.NET Core` `.NET 9` `Entity Framework Core` `SQL Server` `Identity` `SignalR` `JavaScript`

---

## ⭐ Project Vision

SecurityMasterclass'ın hedefi yalnızca bir Identity veya mesajlaşma uygulaması olmak değil;

**güvenlik, iletişim, organizasyon yönetimi ve yapay zeka özelliklerini tek bir SaaS platformunda birleştiren kurumsal bir ürün haline gelmektir.**
