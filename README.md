# ShoppicaProject

ASP.NET Core ile katmanlı mimaride geliştirilmiş e-ticaret projesi.

## Özellikler
- Kategori ve alt kategorilere göre ürün listeleme
- İndirimli fiyat gösterimi
- Alışveriş sepeti

## Kullanılan Teknolojiler
- C# / ASP.NET Core (Web API ve MVC)
- Entity Framework Core
- SQL Server

## Proje Yapısı
- **Shoppica.API:** Verileri sunan Web API
- **Shoppica.UserInterface:** Web arayüzü
- **Shoppica.Service:** İş katmanı
- **Shoppica.Core:** Modeller ve veritabanı bağlantısı
- **DTO projesi:** Veri aktarım nesneleri

## Kurulum
1. SSMS'te `ShoppicaDB` adında boş bir veritabanı oluşturun.
2. `ShoppicaDB.sql` dosyasını açıp çalıştırın.
3. Gerekirse `Shoppica.Core` içindeki bağlantı satırında sunucu adını değiştirin.
4. `Shoppica.API` ve `Shoppica.UserInterface` projelerini birlikte başlatın.

## Bilinen Sorunlar
- Bazı ürünler sepete eklenirken hata oluşuyor.
