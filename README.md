# 🛡️ SecurityMasterclass

SecurityMasterclass, **ASP.NET Core 9** ile geliştirilen; güvenli kimlik doğrulama, şirket bazlı kullanıcı yönetimi, rol ve yetkilendirme, gerçek zamanlı mesajlaşma, güvenlik olayları ve audit log özelliklerini bir araya getiren kurumsal bir yönetim platformudur.

Proje başlangıçta ASP.NET Core Identity ve güvenlik mekanizmalarını öğrenmek amacıyla geliştirilmiş, zaman içerisinde **multi-tenant SaaS mimarisine uygun güvenlik ve şirket içi iletişim platformuna** dönüştürülmüştür.

---

# 🚀 Projenin Amacı

SecurityMasterclass'ın temel amacı şirketlerin;

- Kullanıcılarını yönetebilmesi
- Firma bazlı roller oluşturabilmesi
- Kullanıcıları e-posta daveti ile sisteme dahil edebilmesi
- Firma kullanıcılarının güvenli şekilde mesajlaşabilmesi
- Yetkisiz erişim girişimlerini takip edebilmesi
- Güvenlik olaylarını görüntüleyebilmesi
- Kritik sistem hareketlerini Audit Log üzerinden inceleyebilmesi
- Firma yöneticilerinin yalnızca kendi şirketlerini yönetebilmesi

için merkezi bir platform oluşturmaktır.

Uzun vadeli hedef, sistemi merkezi olarak barındırılan ve farklı firmaların birbirinden izole çalıştığı bir **Multi-Tenant SaaS ürünü** haline getirmektir.

---

# 📌 Güncel Proje Durumu

🚧 **Active Development / Working MVP**

Projenin temel fonksiyonları çalışır durumdadır.

Şu anda;

- Authentication
- Authorization
- Company Management
- Company Roles
- Company User Management
- Tenant-aware Messaging
- SignalR Notifications
- Audit Logging
- Security Events
- Rate Limiting
- Security Headers
- Strict Content Security Policy
- Production Error Handling

gibi ana altyapılar tamamlanmıştır.

Strict CSP sonrasında Admin ve firma yönetim ekranlarında manuel regresyon testleri yapılmıştır.

Production ortamına geçmeden önce özellikle;

- Automated Tests
- Integration Tests
- Tenant Isolation Test Suite
- Monitoring
- Backup
- CI/CD
- Deployment

çalışmaları tamamlanacaktır.

---

# ✨ Mevcut Özellikler

## 🔐 Authentication & Identity

ASP.NET Core Identity tabanlı kullanıcı yönetim sistemi bulunmaktadır.

### Özellikler

- Kullanıcı kayıt sistemi
- Login / Logout
- E-posta doğrulama
- Benzersiz e-posta kontrolü
- Şifremi unuttum
- Şifre sıfırlama
- Kullanıcı profil yönetimi
- Security Stamp doğrulaması
- Account Lockout
- Başarısız giriş denemesi takibi
- Admin tarafından kullanıcı kilidi kaldırma

### Password Policy

Parolalar için:

- Minimum 8 karakter
- Büyük harf
- Küçük harf
- Rakam
- Özel karakter

gereksinimleri uygulanmaktadır.

---

# 👮 Authorization

Sistemde birden fazla authorization yaklaşımı birlikte kullanılmaktadır.

### Global Roller

ASP.NET Core Identity tarafından yönetilir.

```text
Admin
User
```

### Claims

Örnek:

```text
Department = IT
```

### Policy-Based Authorization

Örnek policy:

```text
ITDepartment
```

### Company Manager Policy

Firma yönetim işlemleri için özel:

```text
CompanyManager
```

authorization policy'si bulunmaktadır.

Bu policy yalnızca yetkili firma yöneticilerinin kendi şirketlerine ait yönetim ekranlarına erişmesine izin verir.

---

# 🏢 Multi-Tenant Company Management

Sistem içerisinde firmalar ayrı tenant yapıları olarak yönetilmektedir.

Her kullanıcı isteğe bağlı olarak bir firmaya bağlıdır:

```text
AppUser
   ↓
CompanyId
   ↓
Company
```

Kullanıcı ayrıca firma içerisinde özel bir role sahip olabilir:

```text
AppUser
   ↓
CompanyRoleId
   ↓
CompanyRole
```

### Mevcut Firma Özellikleri

- Firma oluşturma
- Firma listeleme
- Firma detay ekranı
- Firma kullanıcılarını görüntüleme
- Firmaya kullanıcı ekleme
- Kullanıcıyı aktif / pasif yapma
- Firma rolü oluşturma
- Firma rolü atama
- Firma yöneticisi yetkisi
- Firma kullanıcı sayısı
- Firma rol sayısı

---

# 🔄 Sistem Rolü ve Firma Rolü Ayrımı

SecurityMasterclass içerisinde iki farklı rol sistemi bulunmaktadır.

## Sistem Rolleri

ASP.NET Core Identity tarafından yönetilir.

```text
Admin
User
```

Bu roller platform seviyesindeki yetkileri belirler.

---

## Firma Rolleri

Her firmaya özeldir.

Örneğin:

```text
ABC Hukuk Bürosu
│
├── Firma Yöneticisi
├── Avukat
├── Muhasebe
└── Sekreter
```

Başka bir firma tamamen farklı roller oluşturabilir.

Örneğin:

```text
XYZ Teknoloji
│
├── IT Manager
├── Developer
├── Finance
└── Human Resources
```

Firma rolleri global Identity rollerinden bağımsız tutulmaktadır.

---

# 🛡️ Tenant Isolation

Firma bazlı işlemlerde kullanıcıların başka firmaların verilerine erişmesini engellemek için tenant kontrolleri uygulanmaktadır.

Özellikle:

- Firma yönetimi
- Firma kullanıcı yönetimi
- Firma rol yönetimi
- Kullanıcı detay işlemleri
- Mesaj gönderme
- Gelen kutusu
- Giden kutusu
- Mesaj detayları
- Mesaj cevaplama
- Mesaj silme
- Yıldızlı mesajlar

tenant bilgisine göre filtrelenmektedir.

Firma yöneticileri yalnızca bağlı oldukları firmanın kullanıcılarını ve rollerini yönetebilir.

Platform Admin yetkisi ise sistem genelinde çalışabilir.

---

# 👥 Firma Kullanıcı Yönetimi

Firma yöneticileri kendi firmalarındaki kullanıcıları yönetebilir.

### Özellikler

- Kullanıcı listeleme
- Kullanıcı detay ekranı
- Firma rolü değiştirme
- Kullanıcıyı aktif yapma
- Kullanıcıyı pasif yapma
- Son aktif firma yöneticisini koruma
- Başka tenant kullanıcısına erişimi engelleme

Pasif hale getirilen kullanıcıların geçmiş verileri silinmez.

---

# ✉️ Kullanıcı Davet Sistemi

Firma yöneticisi veya Platform Admin yeni kullanıcı oluşturduğunda kullanıcıya e-posta üzerinden davet gönderilebilir.

Akış:

```text
Admin / Company Manager
        ↓
Firma seçimi
        ↓
Yeni kullanıcı oluşturma
        ↓
Firma rolü atama
        ↓
Davet e-postası
        ↓
Kullanıcı güvenli bağlantıyı açar
        ↓
Kendi şifresini belirler
        ↓
Hesap aktif edilir
        ↓
Kullanıcı giriş yapabilir
```

Kullanıcının parolası yönetici tarafından belirlenmez.

---

# 💬 Internal Messaging

Platform içerisinde aynı firmaya bağlı kullanıcıların birbirleriyle mesajlaşmasını sağlayan dahili mesajlaşma sistemi bulunmaktadır.

### Özellikler

- Yeni mesaj gönderme
- Gelen kutusu
- Giden kutusu
- Mesaj detay ekranı
- Mesaj yanıtlama
- Okundu / okunmadı takibi
- Yıldızlı mesajlar
- Mesaj arama
- Mesaj filtreleme
- Gönderen için bağımsız silme
- Alıcı için bağımsız silme
- Soft Delete
- Okunmamış mesaj sayacı
- Tenant-aware receiver validation

Mesaj kayıtlarında `CompanyId` tutulmaktadır.

Bu sayede farklı firmaların mesajları birbirinden izole edilmektedir.

---

# ⚡ Real-Time Notifications

SignalR kullanılarak gerçek zamanlı mesaj bildirim sistemi geliştirilmiştir.

Yeni mesaj geldiğinde:

- Gerçek zamanlı bildirim alınır
- Okunmamış mesaj sayısı güncellenir
- Toast notification gösterilir
- Bildirim üzerinden mesaj detayına gidilebilir

SignalR Hub:

```text
/messageHub
```

---

# 🛡️ Security Events

Sistem içerisinde önemli güvenlik olayları kayıt altına alınmaktadır.

### Örnek Security Events

- Failed Login
- Repeated Failed Login
- Account Lockout
- Unauthorized Access
- Access Denied
- Admin tarafından kullanıcı kilidinin kaldırılması

Security Event kayıtlarında:

```text
User
Event Type
Severity
IP Address
Request Path
Description
Created Date
Resolve Status
```

bilgileri tutulmaktadır.

Admin güvenlik olaylarını görüntüleyebilir ve çözüldü olarak işaretleyebilir.

---

# 📋 Audit Logging

Kritik kullanıcı ve yönetim işlemleri Audit Log sistemi üzerinden kayıt altına alınmaktadır.

### Örnek Audit Kayıtları

- Login
- Failed Login
- Role Change
- User Unlock
- Company Change
- Company Role Assignment
- Messaging Operations
- Authorization Operations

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

Admin panelinde Audit Log kayıtları aranabilir ve filtrelenebilir.

---

# 📊 Admin Dashboard

Platform Admin için merkezi bir Dashboard bulunmaktadır.

Dashboard içerisinde:

- Kullanıcı istatistikleri
- Güvenlik olayları
- Audit aktiviteleri
- Son aktiviteler
- Login grafikleri
- Security Event grafikleri
- Sistem sağlık skoru
- Güvenlik özetleri
- Kullanıcı yönetimi
- Firma yönetimi

görüntülenmektedir.

Dashboard:

- Dark Mode
- Light Mode

desteklemektedir.

Grafikler **Chart.js** kullanılarak oluşturulmaktadır.

---

# 🔒 Security Hardening

Projede yalnızca Identity kullanmakla kalmayıp ek web güvenlik katmanları da uygulanmaktadır.

## Content Security Policy

Strict Content Security Policy kullanılmaktadır.

Inline JavaScript ve CSS kullanımı kaldırılmıştır.

Temel CSP yaklaşımı:

```text
default-src 'self'
script-src 'self'
style-src 'self'
img-src 'self' data:
font-src 'self'
object-src 'none'
base-uri 'self'
frame-ancestors 'none'
form-action 'self'
```

Chart.js CDN kullanımı için gerekli kaynak ayrıca izinli tutulmaktadır.

---

## Security Headers

Aşağıdaki güvenlik header'ları kullanılmaktadır:

```text
X-Content-Type-Options: nosniff
X-Frame-Options: DENY
Referrer-Policy: strict-origin-when-cross-origin
Permissions-Policy
Content-Security-Policy
```

---

## Anti-Forgery Protection

State-changing POST işlemlerinde Anti-Forgery Token kullanılmaktadır.

Örnek:

```text
Role Update
User Activation
Message Delete
Message Star
Security Event Resolve
User Unlock
Company Management
```

---

## Authentication Cookie Security

Authentication cookie için:

- HttpOnly
- SameSite
- Secure Policy
- Sliding Expiration

ayarları uygulanmaktadır.

Production ortamında authentication cookie yalnızca HTTPS üzerinden gönderilir.

---

# 🚦 Rate Limiting

ASP.NET Core Rate Limiting Middleware kullanılmaktadır.

İki temel rate limit katmanı vardır.

## Global Rate Limit

Normal uygulama trafiği için IP bazlı global limit uygulanmaktadır.

Development ortamında geliştirme araçlarının ve Browser Link'in oluşturduğu ek trafik nedeniyle daha yüksek limit kullanılmaktadır.

---

## Authentication Rate Limit

Aşağıdaki hassas endpoint'ler için daha düşük rate limit uygulanmaktadır:

```text
Login
Forgot Password
Reset Password
```

Amaç brute-force ve otomatik deneme saldırılarını azaltmaktır.

Limit aşıldığında:

```text
HTTP 429 Too Many Requests
```

döndürülür.

---

# 🧯 Production Error Handling

Production ortamında kullanıcıya:

- Exception mesajı
- Stack Trace
- İç sistem detayları

gösterilmez.

Beklenmeyen hata durumunda kullanıcı güvenli hata ekranına yönlendirilir.

Kullanıcı yalnızca:

```text
Hata Referans No
```

görebilir.

Bu referans daha sonra log kayıtlarıyla eşleştirilebilir.

---

# 🔐 HTTPS / HSTS

Production ortamında:

```text
HTTP → HTTPS
```

yönlendirmesi uygulanmaktadır.

Ayrıca:

```text
HSTS
```

aktif edilmektedir.

Development ortamında LAN testlerini engellememek için HTTPS davranışı farklı yapılandırılmaktadır.

---

# 🧪 Güvenlik Testleri

Geliştirme sırasında çeşitli manuel güvenlik testleri gerçekleştirilmiştir.

### Test edilen senaryolar

- Role Based Authorization
- Claims Authorization
- Policy Authorization
- Access Denied
- Account Lockout
- Rate Limiting
- Production Error Handling
- Tenant IDOR kontrolleri
- Message Tenant Isolation
- XSS Output Encoding
- Anti-Forgery
- Strict CSP
- Admin ekranları
- Company Management ekranları

Automated ve Integration Test altyapısı roadmap içerisinde devam etmektedir.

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

---

## EntityLayer

Domain entity'lerini içerir.

Örnek entity'ler:

```text
AppUser
AppRole
Company
CompanyRole
Message
AuditLog
SecurityEvent
```

---

## DataAccessLayer

Veri erişim katmanıdır.

Kullanılan yapılar:

- Entity Framework Core
- DbContext
- SQL Server
- Code First
- EF Core Migrations

---

## BusinessLayer

İş kurallarının ve servislerin konumlandırılması amacıyla oluşturulan business katmanıdır.

Proje geliştikçe controller içerisindeki domain kurallarının bu katmana taşınması planlanmaktadır.

---

## WebUI

Presentation ve web application katmanıdır.

İçerisinde:

- ASP.NET Core MVC
- Controllers
- Razor Views
- ViewModels
- Identity
- Authorization
- SignalR
- E-mail Services
- JavaScript
- CSS
- Security Middleware

bulunmaktadır.

---

# 🧰 Kullanılan Teknolojiler

## Backend

- C#
- .NET 9
- ASP.NET Core MVC
- ASP.NET Core Identity
- Entity Framework Core 9
- LINQ

---

## Database

- Microsoft SQL Server 2022
- Entity Framework Core Code First
- EF Core Migrations

---

## Real-Time

- ASP.NET Core SignalR

---

## Frontend

- Razor Views
- HTML
- CSS
- JavaScript
- Bootstrap
- Chart.js

---

## Security

- ASP.NET Core Identity
- Role Based Authorization
- Claims
- Policy Based Authorization
- Custom Authorization Handler
- Anti-Forgery Token
- Account Lockout
- Rate Limiting
- Content Security Policy
- Security Headers
- Audit Logging
- Security Event Tracking
- Tenant Isolation
- Secure Cookie Configuration
- HSTS
- HTTPS Redirection

---

## E-Mail

- SMTP
- Gmail App Password
- E-mail Confirmation
- Password Reset
- User Invitation

---

## Version Control

- Git
- GitHub
- GitHub Desktop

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

---

# 🧱 Tenant Veri Modeli

Temel tenant ilişkisi:

```text
Company
│
├── Users
│
└── CompanyRoles
```

Kullanıcı ilişkisi:

```text
AppUser
│
├── CompanyId
│
└── CompanyRoleId
```

Mesaj ilişkisi:

```text
Message
│
└── CompanyId
```

Bu yapı şirket verilerinin birbirinden ayrılması için temel tenant sınırını oluşturur.

---

# ⚙️ Kurulum

Repository'yi klonlayın:

```bash
git clone https://github.com/huseyingulistan/SecurityMasterclass.git
```

Proje dizinine geçin:

```bash
cd SecurityMasterclass
```

---

# 🗄️ SQL Server Ayarı

`appsettings.json` içerisinde SQL Server connection string tanımlayın.

Örnek:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=YOUR_SERVER;Database=SecurityMasterclassDb;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

Gerçek production bağlantı bilgileri repository içerisinde tutulmamalıdır.

---

# 📦 Migration

Migration'ları veritabanına uygulayın:

```powershell
EntityFrameworkCore\Update-Database -Project SecurityMasterclass.DataAccessLayer -StartupProject SecurityMasterclass.WebUI
```

Yeni migration oluşturmak için:

```powershell
EntityFrameworkCore\Add-Migration MigrationName -Project SecurityMasterclass.DataAccessLayer -StartupProject SecurityMasterclass.WebUI
```

---

# 🔑 E-Mail Ayarları

SMTP bilgileri kaynak kod içerisinde tutulmamalıdır.

Development ortamında **User Secrets** kullanılmalıdır.

Örnek configuration yapısı:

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

> ⚠️ Gerçek e-posta adresi şifresi veya Gmail App Password hiçbir zaman GitHub repository içerisinde paylaşılmamalıdır.

---

# ▶️ Uygulamayı Çalıştırma

Migration tamamlandıktan sonra:

```bash
dotnet run --project SecurityMasterclass.WebUI
```

veya Visual Studio üzerinden:

```text
SecurityMasterclass.WebUI
```

startup project olarak seçilerek uygulama çalıştırılabilir.

---

# 🌐 Development ve Production Ayrımı

Uygulama Development ve Production ortamlarında farklı güvenlik davranışları kullanmaktadır.

## Development

- LAN üzerinden HTTP testleri yapılabilir
- Development araçlarına uygun CSP bağlantı izinleri bulunabilir
- Test amaçlı geliştirme seed işlemleri çalışabilir

## Production

- HTTPS zorunludur
- HSTS aktiftir
- Secure Cookie kullanılır
- Güvenli hata ekranı kullanılır
- Development test admin seeding çalışmaz
- Daha sıkı güvenlik politikaları uygulanır

---

# 🛣️ Roadmap

## ✅ Tamamlananlar

- [x] ASP.NET Core Identity
- [x] Authentication
- [x] Secure Logout
- [x] Email Confirmation
- [x] Password Reset
- [x] Password Policy
- [x] Account Lockout
- [x] Global Role Management
- [x] Claims Authorization
- [x] Policy Authorization
- [x] Company Manager Authorization
- [x] Company Management
- [x] Company Roles
- [x] Company User Management
- [x] Company User Activation / Deactivation
- [x] E-mail User Invitation
- [x] Tenant-aware Company Management
- [x] Tenant-aware Messaging
- [x] Internal Messaging
- [x] Reply
- [x] Soft Delete
- [x] Starred Messages
- [x] Message Search / Filtering
- [x] Unread Message Counter
- [x] SignalR Notifications
- [x] Audit Logging
- [x] Security Events
- [x] Admin Dashboard
- [x] Global Exception Handling
- [x] Rate Limiting
- [x] Anti-Forgery Protection
- [x] Security Headers
- [x] Strict Content Security Policy
- [x] Production HTTPS Redirection
- [x] HSTS
- [x] XSS Output Encoding Review
- [x] Basic IDOR / Tenant Isolation Tests

---

## 🚧 Geliştirme Aşamasında / Planlananlar

- [ ] Messaging regression test completion
- [ ] Permission-based authorization
- [ ] Full end-to-end tenant isolation audit
- [ ] Invitation resend mechanism
- [ ] Advanced company role management
- [ ] Automated Unit Tests
- [ ] Integration Tests
- [ ] Tenant Isolation Automated Tests
- [ ] Health Checks
- [ ] Centralized structured logging
- [ ] Background e-mail queue
- [ ] Docker
- [ ] CI/CD Pipeline
- [ ] Staging Environment
- [ ] Production Deployment
- [ ] Domain Configuration
- [ ] Reverse Proxy / Forwarded Headers Configuration
- [ ] Monitoring
- [ ] Automated Backups
- [ ] AI-assisted security analysis

---

# 🧠 Gelecek AI Özellikleri

İleri aşamalarda platforma AI destekli özelliklerin eklenmesi planlanmaktadır.

Örnekler:

- Mesaj özetleme
- Profesyonel cevap önerileri
- Mesaj öncelik analizi
- İçerik risk analizi
- Security Event analizi
- Şüpheli kullanıcı davranışı analizi
- Admin güvenlik özetleri
- Audit Log anomali analizi

---

# 🔒 Multi-Tenant SaaS Hedefi

Nihai mimari:

```text
SecurityMasterclass
│
├── Company A
│   ├── Company Manager
│   └── Users
│
├── Company B
│   ├── Company Manager
│   └── Users
│
└── Platform Admin
```

### Platform Admin

Tüm sistemi yönetebilir.

### Company Manager

Yalnızca kendi firmasına ait:

- Kullanıcıları
- Firma rollerini
- Firma operasyonlarını

yönetebilir.

### Company User

Yalnızca kendi tenant sınırları içerisinde izin verilen işlemleri gerçekleştirebilir.

Core company management ve messaging işlemlerinde tenant kontrolleri uygulanmıştır.

Production öncesinde bütün veri erişim noktaları için ek tenant isolation testleri yapılacaktır.

---

# 🔐 Güvenlik Yaklaşımı

SecurityMasterclass geliştirilirken temel yaklaşım:

> **Client tarafından gönderilen hiçbir tenant, rol veya kullanıcı bilgisine tek başına güvenilmemesi**

şeklindedir.

Yetkilendirme ve tenant doğrulamaları server-side gerçekleştirilir.

Özellikle;

```text
CompanyId
CompanyRoleId
UserId
MessageId
```

gibi istemciden gelen identifier değerleri backend tarafında yeniden doğrulanır.

---

# ⚠️ Production Notu

Proje şu anda çalışan **Demo / MVP** seviyesindedir.

Ana fonksiyonlar kullanılabilir durumdadır ancak aşağıdaki çalışmalar tamamlanmadan gerçek production kullanımı önerilmemektedir:

- Automated Tests
- Full Tenant Isolation Test Suite
- Production Secrets Management
- Reverse Proxy Configuration
- Centralized Monitoring
- Database Backup Strategy
- CI/CD
- Staging
- Production Deployment

---

# 👨‍💻 Developer

**Hüseyin Gülistan**

Software Engineer  
Full Stack .NET Developer

### Technologies

`C#`  
`.NET 9`  
`ASP.NET Core`  
`Entity Framework Core`  
`SQL Server`  
`Identity`  
`SignalR`  
`JavaScript`  
`Bootstrap`

---

# ⭐ Project Vision

SecurityMasterclass'ın hedefi yalnızca bir Identity veya mesajlaşma uygulaması oluşturmak değildir.

Amaç;

**güvenlik, iletişim, organizasyon yönetimi, tenant izolasyonu ve ileride yapay zeka özelliklerini tek bir SaaS platformunda birleştiren kurumsal bir ürün geliştirmektir.**
