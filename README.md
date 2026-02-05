# FootballAI - Futbol Oyuncu ve Takım Yönetim Sistemi

Bu proje, futbol takımlarını ve oyuncularını yönetmek için geliştirdiğim bir ASP.NET Core MVC uygulamasıdır. Projede yapay zeka entegrasyonu sayesinde oyuncu ve takım analizleri otomatik olarak yapılabilmektedir.

## Proje Hakkında

Projeyi N-tier (Katmanlı) mimari kullanarak geliştirdim. Bu sayede her katman kendi sorumluluğunu üstleniyor ve kod daha düzenli/sürdürülebilir oluyor.

**Temel Özellikler:**
- Takım ekleme, düzenleme, silme
- Oyuncu ekleme, düzenleme, silme (takımlara bağlı)
- Kullanıcı giriş sistemi (BCrypt ile şifreleme)
- Yapay zeka destekli oyuncu ve takım analizi (Groq AI)
- API-Football entegrasyonu ile gerçek futbol verileri

## Kullanılan Teknolojiler

- **Backend:** ASP.NET Core 8.0 MVC
- **Veritabanı:** SQL Server + Entity Framework Core (Code First)
- **AI:** Groq API (LLaMA 3.3 70B modeli)
- **Harici API:** API-Football
- **Şifreleme:** BCrypt.Net
- **Frontend:** Razor Views, Bootstrap

## Proje Yapısı

```
FootballAI_Project/
├── FootballAI.Entity/          # Entity sınıfları (Player, Team, User)
├── FootballAI.DataAccess/      # Repository pattern, DbContext, Migrations
├── FootballAI.Business/        # Servis katmanı, AI servisi, API servisi
└── FootballAI.WebUI/           # MVC katmanı (Controllers, Views)
```

## Kurulum

1. Repoyu klonlayın:
```bash
git clone https://github.com/kullanici-adi/FootballAI_Project.git
```

2. SQL Server'da veritabanını oluşturun ve connection string'i `appsettings.json` içinde güncelleyin:
```json
"ConnectionStrings": {
    "DefaultConnection": "Server=.\\SQLEXPRESS;Database=FootballAI_DB;Trusted_Connection=True;TrustServerCertificate=True;"
}
```

3. Migration'ları uygulayın:
```bash
dotnet ef database update --project FootballAI.DataAccess --startup-project FootballAI.WebUI
```

4. API anahtarlarını `appsettings.json` dosyasına ekleyin (Groq AI ve API-Football).

5. Projeyi çalıştırın:
```bash
cd FootballAI.WebUI
dotnet run
```

## API Anahtarları

Projeyi kullanabilmek için şu API'lere kayıt olmanız gerekiyor:
- **Groq AI:** https://console.groq.com
- **API-Football:** https://www.api-football.com

## Notlar

- Proje geliştirme aşamasında SQL Server Express kullandım
- AI analiz özelliği Türkçe yanıtlar veriyor
- Kullanıcı yetkilendirmesi rol bazlı (Admin, Scout vb.)

---

Herhangi bir soru veya öneriniz varsa issue açabilirsiniz.
