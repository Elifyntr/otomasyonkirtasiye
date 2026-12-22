<img width="748" height="440" alt="Ekran görüntüsü 2026-12-22 213453" src="https://github.com/user-attachments/assets/fac28fbf-256d-4332-8983-2b7415b4bceb" />
# Kırtasiye Otomasyonu

Kırtasiye işletmelerinin günlük satış, ürün ve kayıt takibini tek bir masaüstü ekranında toplamayı amaçlayan C# Windows Forms ve SQL Server tabanlı uygulama.

## Genel Bakış
Bu proje, satış kaydı açma, ürün seçimi, müşteri/kategori düzeni ve geçmiş işlemleri kağıt notlar yerine tek bir akışta yönetmek için geliştirildi. Arayüz tarafında giriş ekranı (`GirisForm`) ve ana işlem ekranı (`Form1`) yer alır; veriler ise `KirtasiyeDB` veritabanında tutulur.

## Öne Çıkan İşlevler
- Giriş ekranı üzerinden uygulamaya erişim
- Ana ekranda ürün seçimi, adet/birim bilgileri ve satış listesi takibi
- Kayıt ekleme, güncelleme ve silme işlemleri
- İlişkisel veritabanı yapısı (`Table_Categories`, `Table_Products`, `Table_Customers`, `Table_Sales`) ve stok güncelleme mantığı

## Ekran Görüntüleri
Görselleri depoda `docs/` klasörüne yükledikten sonra dosya adlarını kendi yüklediklerinle eşleştir:

![Giriş Ekranı](docs/giris-ekrani.png)
![Ana Ekran](docs/form1-tasarim.png)
![Veritabanı Diyagramı](docs/veritabani-diyagrami.png)

## Kullanılan Araçlar
- C# Windows Forms
- Microsoft SQL Server (SSMS)
- Visual Studio
- Git ve GitHub

## Çalıştırma Adımları
1. Depoyu bilgisayarına klonla veya indir.
2. `otomasyonkirtasiye.csproj` dosyasını Visual Studio ile aç.
3. `KirtasiyeDB` veritabanını oluştur ve bağlantı dizesindeki sunucu adını kendi kurulumuna göre güncelle.
4. Projeyi derleyip çalıştır.
5.
