<div align="center">

#  Postane — Kurumsal E-posta Yönetim Sistemi

**ASP.NET Core Identity ile kimlik doğrulama, MailKit ile e-posta doğrulama ve kullanıcıya özel mesaj yönetimi sunan, uçtan uca bir kurumsal e-posta uygulaması.**

![.NET](https://img.shields.io/badge/.NET-10-512BD4?logo=dotnet&logoColor=white)
![ASP.NET Core](https://img.shields.io/badge/ASP.NET_Core-MVC-512BD4?logo=dotnet&logoColor=white)
![EF Core](https://img.shields.io/badge/EF_Core-10-6C3FB5)
![SQL Server](https://img.shields.io/badge/SQL_Server-2025-CC2927?logo=microsoftsqlserver&logoColor=white)
![Bootstrap](https://img.shields.io/badge/Bootstrap-5.3-7952B3?logo=bootstrap&logoColor=white)
![Chart.js](https://img.shields.io/badge/Chart.js-4.4-FF6384?logo=chartdotjs&logoColor=white)

### [🌐 Canlı Demo → postane-mail.doasp.net](https://postane-mail.doasp.net)

<img src="docs/screenshots/dashboard.jpg" alt="Postane Dashboard" width="900">

</div>

---

## 📑 İçindekiler

- [Proje Hakkında](#-proje-hakkında)
- [Özellikler](#-özellikler)
- [Ekran Görüntüleri](#-ekran-görüntüleri)
- [Teknolojiler](#-teknolojiler)
- [Mimari](#-mimari)
- [Veri Modeli](#-veri-modeli)
- [Teknik Kararlar](#-teknik-kararlar)
- [Güvenlik](#-güvenlik)
- [Proje Yapısı](#-proje-yapısı)
- [Kurulum](#-kurulum)
- [Yapılandırma](#-yapılandırma)
- [Canlıya Alma](#-canlıya-alma)

---

## 📌 Proje Hakkında

**Postane**, bir şirket içinde kullanıcıların birbirine mesaj gönderebildiği, gelen kutusunu yönetebildiği ve mesajlarını etiketlerle düzenleyebildiği bir e-posta yönetim sistemidir.

Projenin odağı yalnızca ekranlar değil, arkasındaki doğru kurgudur:

- Her mesaj **tek bir kayıt** olarak tutulur; ancak yıldız, etiket ve çöp kutusu durumu **gönderen ve alıcı için ayrı ayrı** yönetilir.
- Tüm sorgu kuralları tek bir yerde (`MessageQueryExtensions`) tanımlıdır; Gelen Kutusu, Dashboard ve Sidebar sayaçları **aynı kuralı** kullanır.
- Kayıt, e-posta doğrulama ve şifre sıfırlama akışları **ASP.NET Core Identity** üzerine kuruludur.
- Uygulamada **statik veri yoktur**; tüm sayaçlar, grafikler ve listeler veritabanından gelir.

> M&Y Yazılım Eğitim Akademi · 12. Dönem · Proje 02 (Identity Email Case) kapsamında geliştirilmiştir.

---

## ✨ Özellikler

### 🔐 Kimlik ve Hesap
- **Kayıt** — ad, soyad, kullanıcı adı, e-posta ve şifre kurallarıyla sunucu tarafı doğrulama
- **E-posta doğrulama** — MailKit ile gönderilen **6 haneli kod**, **5 dakika** geçerlilik, *kodu tekrar gönder*
- **Doğrulanmamış hesaplar giriş yapamaz** (`RequireConfirmedEmail`)
- **Hesap kilitleme** — 3 hatalı denemede 1 dakika kilit
- **Şifremi unuttum** — Identity reset token'ı ile **30 dakika** geçerli, **tek kullanımlık** bağlantı
- **Şifre değiştirme** — mevcut şifre doğrulamasıyla; değişiklik sonrası oturum yenilenir

### ✉️ Mesajlaşma
- **Gelen Kutusu** — sadece kullanıcının kendi mesajları, en yeni üstte, gönderen **ad soyad**, içerik önizlemesi, okunma durumu
- **Dinamik sayaçlar** — toplam ve okunmamış mesaj sayısı
- **Arama** — konu, içerik ve gönderen üzerinde (GET ile, paylaşılabilir URL)
- **Gönderilenler** — alıcı, tarih, detay ve arama
- **Yeni mesaj** — alıcının sistemde kayıtlı olup olmadığı kontrol edilir
- **Mesaj detayı** — açılınca okundu işaretlenir; *okunmadı yap*, *yanıtla*, *ilet*
- **Taslaklar** — kaydet, düzenle, gönder, sil

### 🗂️ Düzenleme
- **Yıldızlı mesajlar** — gönderen ve alıcı için bağımsız
- **Çöp kutusu** — soft delete, geri yükleme ve kalıcı silme; **kullanıcıya özel** (birinin silmesi diğerini etkilemez)
- **Etiketler** — İş, Kişisel, Önemli, Eğitim, Finans, Diğer; her kullanıcı kendi etiketini atar

### 👤 Profil ve Dashboard
- **Profil** — ad/soyad güncelleme, profil fotoğrafı yükleme; navbar anında güncellenir
- **Dashboard** — 6 özet kart (gelen, okunmamış, gönderilen, taslak, yıldızlı, çöp) ve **son 7 günün** gelen/giden grafiği (Chart.js)

### 🛡️ Hata Yönetimi
- Özel **401 · 403 · 404 · 500** sayfaları
- Beklenmeyen hatalar kullanıcıya stack trace göstermeden **loglanır**

---

## 🖼️ Ekran Görüntüleri

<table>
  <tr>
    <td align="center"><b>Gelen Kutusu</b><br><img src="docs/screenshots/inbox.jpg" alt="Gelen Kutusu" width="440"></td>
    <td align="center"><b>Mesaj Detayı</b><br><img src="docs/screenshots/detail.jpg" alt="Mesaj Detayı" width="440"></td>
  </tr>
  <tr>
    <td align="center"><b>Yeni Mesaj</b><br><img src="docs/screenshots/new.jpg" alt="Yeni Mesaj" width="440"></td>
    <td align="center"><b>Etiket Görünümü</b><br><img src="docs/screenshots/etiket.jpg" alt="Etiket Görünümü" width="440"></td>
  </tr>
  <tr>
    <td align="center"><b>Gönderilenler</b><br><img src="docs/screenshots/gonder.jpg" alt="Gönderilenler" width="440"></td>
    <td align="center"><b>Profil</b><br><img src="docs/screenshots/profile.jpg" alt="Profil" width="440"></td>
  </tr>
  <tr>
    <td align="center"><b>Giriş</b><br><img src="docs/screenshots/giris.jpg" alt="Giriş" width="440"></td>
    <td align="center"><b>Kayıt</b><br><img src="docs/screenshots/kaydol.jpg" alt="Kayıt" width="440"></td>
  </tr>
</table>

### Hata Sayfaları

<table>
  <tr>
    <td align="center"><b>401 · Yetkisiz</b><br><img src="docs/screenshots/hata-401.jpg" alt="401 Sayfası" width="440"></td>
    <td align="center"><b>403 · Erişim Engellendi</b><br><img src="docs/screenshots/hata-403.jpg" alt="403 Sayfası" width="440"></td>
  </tr>
  <tr>
    <td align="center"><b>404 · Sayfa Bulunamadı</b><br><img src="docs/screenshots/hata-404.jpg" alt="404 Sayfası" width="440"></td>
    <td align="center"><b>500 · Sunucu Hatası</b><br><img src="docs/screenshots/hata-500.jpg" alt="500 Sayfası" width="440"></td>
  </tr>
</table>

### Mobil Görünüm

<table>
  <tr>
    <td align="center"><b>Gelen Kutusu</b><br><img src="docs/screenshots/mobil-inbox.jpeg" alt="Mobil Gelen Kutusu" width="260"></td>
    <td align="center"><b>Menü</b><br><img src="docs/screenshots/mobil-menu.jpeg" alt="Mobil Menü" width="260"></td>
  </tr>
</table>

---

## 🧰 Teknolojiler

| Katman | Teknoloji |
|---|---|
| Framework | ASP.NET Core MVC (.NET 10) |
| Kimlik | ASP.NET Core Identity |
| Veri erişimi | Entity Framework Core 10 · LINQ |
| Veritabanı | Microsoft SQL Server |
| E-posta | MailKit · MimeKit (Gmail SMTP) |
| Arayüz | Razor · Bootstrap 5.3 · Bootstrap Icons · Inter |
| Grafik | Chart.js 4.4 |
| Barındırma | MonsterASP.NET (IIS · Web Deploy) |

---

## 🏗️ Mimari

```mermaid
flowchart LR
    U["Tarayıcı"] --> MW["Middleware<br/>ExceptionHandler · StatusCodePages<br/>Authentication · Authorization"]
    MW --> C["Controllers<br/>Message · Dashboard · Profile<br/>Register · ConfirmMail · Login · Password"]
    C --> VC["ViewComponents<br/>Navbar · Sidebar"]
    C --> Q["MessageQueryExtensions<br/>InboxOf · SentOf · DraftsOf<br/>StarredOf · TrashOf · OwnedBy"]
    C --> ID["ASP.NET Core Identity<br/>UserManager · SignInManager"]
    C --> MS["IEmailService<br/>MailKit / MimeKit"]
    VC --> Q
    Q --> EF["EF Core<br/>EmailContext"]
    ID --> EF
    EF --> DB[("SQL Server")]
    MS --> SMTP["Gmail SMTP"]
```

- **Controller'lar ince tutulur:** sorgu kuralları extension metotlarda, e-posta gönderimi `IEmailService` arkasında.
- **Layout parçaları ViewComponent'tir:** Navbar giriş yapan kullanıcıyı, Sidebar okunmamış/taslak/yıldızlı sayaçlarını kendi verisiyle çizer; her sayfa ayrıca veri taşımak zorunda kalmaz.
- **Ekranlar ViewModel kullanır:** `DashboardViewModel`, `SidebarViewModel`, `ProfileViewModel`, `ChangePasswordViewModel`, `ResetPasswordViewModel` …
- **Tüm veri erişimi asenkrondur** (`async/await`).

---

## 🗄️ Veri Modeli

```mermaid
erDiagram
    AspNetUsers ||--o{ Messages : "e-posta ile gönderen / alıcı"
    Categories ||--o{ Messages : "SenderCategoryId / ReceiverCategoryId"
    AspNetUsers {
        string Id PK
        string Email
        string Name
        string Surname
        string ImageUrl
        int ValidCode
        datetime ValidCodeExpire
    }
    Messages {
        int MessageId PK
        string SenderEmail
        string ReceiverEmail
        string Subject
        string MessageDetail
        datetime SendDate
        bool IsRead
        bool IsDraft
        bool IsStarredBySender
        bool IsStarredByReceiver
        bool IsDeletedBySender
        bool IsDeletedByReceiver
        bool IsPermanentlyDeletedBySender
        bool IsPermanentlyDeletedByReceiver
        int SenderCategoryId FK
        int ReceiverCategoryId FK
    }
    Categories {
        int CategoryId PK
        string CategoryName
    }
```

**Tek kayıt, iki bakış açısı.** Bir mesaj veritabanında bir kez saklanır; kullanıcıya özel her durum iki ayrı kolonla tutulur:

| Durum | Gönderen için | Alıcı için |
|---|---|---|
| Yıldız | `IsStarredBySender` | `IsStarredByReceiver` |
| Etiket | `SenderCategoryId` | `ReceiverCategoryId` |
| Çöp kutusu | `IsDeletedBySender` | `IsDeletedByReceiver` |
| Kalıcı silme | `IsPermanentlyDeletedBySender` | `IsPermanentlyDeletedByReceiver` |
| Okundu | — | `IsRead` |

Böylece alıcı mesajı çöpe attığında gönderenin *Gönderilenler* klasörü etkilenmez ve mesaj kopyalanmadığı için veri tekrarı oluşmaz.

---

## 🧠 Teknik Kararlar

### Sorgu kuralları tek yerde
"Gelen kutusu nedir?" sorusunun cevabı tek bir yerde tanımlıdır. Gelen Kutusu sayfası, Dashboard kartları ve Sidebar sayaçları aynı metodu kullanır; kural değişirse her yer birlikte değişir.

```csharp
public static IQueryable<Message> InboxOf(this IQueryable<Message> query, string email)
    => query.Where(x => x.ReceiverEmail == email && !x.IsDraft && !x.IsDeletedByReceiver);

public static IQueryable<Message> UnreadOf(this IQueryable<Message> query, string email)
    => query.InboxOf(email).Where(x => !x.IsRead);
```

```csharp
// Dashboard: veritabanına sadece SELECT COUNT(*) gider
UnreadCount = await _context.Messages.UnreadOf(user.Email).CountAsync();
```

### Performans
- **`CountAsync()`**, `ToListAsync().Count` yerine tercih edildi: tüm satırları belleğe çekmek yerine SQL tarafında sayılır.
- **N+1 önlendi:** Gelen Kutusu'ndaki gönderen ad-soyadları her mesaj için ayrı sorguyla değil, `ToDictionaryAsync` ile **tek sorguda** alınır.
- **`IQueryable` ile dinamik sorgu:** arama filtresi yalnızca arama yapıldığında sorguya eklenir; sorgu tek seferde SQL'e çevrilir.
- **Dashboard grafiği:** son 7 günün yalnızca `SendDate` kolonu çekilir, günlere göre gruplama bellekte yapılır.

---

## 🔒 Güvenlik

| Konu | Uygulama |
|---|---|
| **IDOR** | Her mesaj işleminde `OwnedBy(email)` ile sahiplik kontrolü; başkasına ait mesaj ID'si `404` döner |
| **CSRF** | `AutoValidateAntiforgeryTokenAttribute` global filtre olarak tüm POST isteklerinde |
| **XSS** | Mesaj içerikleri Razor tarafından HTML-encode edilir; `Html.Raw` kullanılmaz |
| **User enumeration** | *Şifremi unuttum* e-postanın kayıtlı olup olmadığından bağımsız olarak aynı mesajı döner |
| **Brute force** | 3 hatalı girişte hesap kilidi; doğrulama kodu 5 dakika, reset bağlantısı 30 dakika geçerli |
| **Dosya yükleme** | Uzantı beyaz listesi (`jpg`, `jpeg`, `png`, `webp`), 2 MB sınırı, `Guid` ile yeniden adlandırma |
| **Gizli bilgiler** | SMTP bilgileri kodda değil: geliştirmede **User Secrets**, canlıda git dışı `appsettings.Production.json` |
| **Girdi doğrulama** | Tüm formlarda DataAnnotations + sunucu tarafı `ModelState` kontrolü |
| **Hata sayfaları** | Kullanıcıya stack trace gösterilmez; 500 hataları `ILogger` ile loglanır |

---

## 📁 Proje Yapısı

```
IdentityEmail/
├── Context/            EmailContext (IdentityDbContext + etiket seed verisi)
├── Controllers/        Message, Dashboard, Profile, Register, ConfirmMail,
│                       Login, Password, ErrorPages, Home
├── Entities/           AppUser, Message, Category
├── Extensions/         MessageQueryExtensions — ortak sorgu kuralları
├── Migrations/         EF Core migration'ları
├── Models/             ViewModel'ler
├── Services/           IEmailService / EmailService (MailKit)
├── ViewComponents/     Navbar, Sidebar, Style, Scripts
├── Views/
│   ├── MessageLayout/  Uygulama layout'u
│   ├── Shared/         _AuthLayout + ViewComponent görünümleri
│   ├── ErrorPages/     401 · 403 · 404 · 500
│   └── ...             Message, Dashboard, Profile, Login, Register, ConfirmMail, Password
├── wwwroot/            Statik dosyalar (userimages git dışında)
└── Program.cs          DI, Identity ayarları, middleware pipeline
```

---

## 🚀 Kurulum

### Gereksinimler
- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- SQL Server veya SQL Server Express
- Gmail hesabı ve [uygulama şifresi](https://myaccount.google.com/apppasswords) (iki adımlı doğrulama açık olmalı)

### Adımlar

**1. Projeyi klonlayın**
```bash
git clone https://github.com/ipekgozlek/IdentityEmail.git
cd IdentityEmail
```

**2. Veritabanı bağlantısını ayarlayın**

`appsettings.Development.json` içindeki `DefaultConnection` değerini kendi SQL Server'ınıza göre düzenleyin:
```json
"ConnectionStrings": {
  "DefaultConnection": "Server=.\\SQLEXPRESS;initial catalog=IdentityEmailDb;integrated security=true;trust server certificate=true"
}
```

**3. SMTP bilgilerini User Secrets'a ekleyin** (koda veya appsettings'e yazmayın)
```bash
dotnet user-secrets set "Smtp:Email" "ornek@gmail.com"
dotnet user-secrets set "Smtp:Password" "gmail-uygulama-sifresi"
```

**4. Veritabanını oluşturun**
```bash
dotnet tool install --global dotnet-ef
dotnet ef database update
```
> Visual Studio kullanıyorsanız Package Manager Console'da `Update-Database` komutu da aynı işi yapar.

**5. Uygulamayı çalıştırın**
```bash
dotnet run
```

---

## ⚙️ Yapılandırma

| Anahtar | Açıklama | Geliştirme | Canlı |
|---|---|---|---|
| `ConnectionStrings:DefaultConnection` | SQL Server bağlantısı | `appsettings.Development.json` | `appsettings.Production.json` |
| `Smtp:Host` | SMTP sunucusu (`smtp.gmail.com`) | `appsettings.json` | `appsettings.json` |
| `Smtp:Port` | SMTP portu (`587`) | `appsettings.json` | `appsettings.json` |
| `Smtp:Email` | Gönderen e-posta adresi | User Secrets | `appsettings.Production.json` |
| `Smtp:Password` | Gmail uygulama şifresi | User Secrets | `appsettings.Production.json` |

> `appsettings.Production.json` `.gitignore` içindedir ve repoya **hiçbir zaman** eklenmez.

---

## 🌍 Canlıya Alma

Uygulama **MonsterASP.NET** üzerinde IIS + Web Deploy ile yayınlanmaktadır:

1. Panelden web sitesi ve SQL Server veritabanı oluşturulur.
2. Canlı bağlantı ve SMTP bilgileri git dışındaki `appsettings.Production.json` dosyasına yazılır.
3. Migration'lar uzak veritabanına uygulanır: `Update-Database -Connection '<canlı connection string>'`
4. Visual Studio → **Publish** → Web Deploy profili ile yayınlanır.



---

<div align="center">

Geliştiren: [@ipekgozlek](https://github.com/ipekgozlek)

</div>
