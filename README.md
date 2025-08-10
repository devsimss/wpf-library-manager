
# WPF Library Manager (Entity Framework Core)

## Türkçe
Küçük bir WPF uygulaması. Kitap adlarını yerel bir SQLite veritabanında tutuyor. MVVM’e tam sadık kalmak yerine, örnekte kodun anlaşılır kalmasına dikkat ettim. EF Core ile basit CRUD var, arayüz tek pencerede.

### Kurulum
1. .NET 8 SDK kurulu olmalı.
2. Projeyi açın ve çalıştırın. İlk açılışta veritabanı dosyası oluşturulur.

### Notlar
- Uygulama küçük tutuldu; gerçek bir projede ViewModel katmanı ayrı dosyalarda ve testlerle desteklenmeli.

---

## English
A compact WPF app that stores books in a local SQLite database. It’s MVVM-ish but intentionally straightforward. EF Core handles the CRUD operations and the UI is a single window.

### Setup
1. Requires .NET 8 SDK.
2. Open the solution and run. The database file is created on first launch.

### Notes
- For a production-grade app, ViewModels would be split out and covered by tests.
