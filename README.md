# Kırtasiye Otomasyonu

Kırtasiye işletmelerinin günlük satış, ürün ve kayıt takibini tek bir masaüstü ekranında toplamayı amaçlayan C# Windows Forms ve SQL Server tabanlı uygulama.

## Genel Bakış
Bu proje, satış kaydı açma, ürün seçimi, müşteri/kategori düzeni ve geçmiş işlemleri kağıt notlar yerine tek bir akışta yönetmek için geliştirildi. Arayüz tarafında giriş ekranı (`GirisForm`) ve ana işlem ekranı (`Form1`) yer alır; veriler ise `KirtasiyeDB` veritabanında tutulur.
<img width="748" height="440" alt="Ekran görüntüsü 2026-12-22 213453" src="https://github.com/user-attachments/assets/71047370-6758-4451-9007-b50a8c2f6201" />

## Öne Çıkan İşlevler
- Giriş ekranı üzerinden uygulamaya erişim
- Ana ekranda ürün seçimi, adet/birim bilgileri ve satış listesi takibi
- Kayıt ekleme, güncelleme ve silme işlemleri
- İlişkisel veritabanı yapısı (`Table_Categories`, `Table_Products`, `Table_Customers`, `Table_Sales`) ve stok güncelleme mantığı
<img width="1280" height="595" alt="WhatsApp Image 2026-12-22 at 21 44 31" src="https://github.com/user-attachments/assets/2fde67e5-cc80-4a39-bf57-64666ed68e04" />

## Kullanılan Araçlar
- C# Windows Forms
- Microsoft SQL Server (SSMS)
- Visual Studio
- Git ve GitHub
<img width="534" height="532" alt="Ekran görüntüsü 2026-12-21 162549" src="https://github.com/user-attachments/assets/17a64811-8255-4cc1-ac0b-80b3418b6ce6" />

## Çalıştırma Adımları
1. Depoyu bilgisayarına klonla veya indir.
2. `otomasyonkirtasiye.csproj` dosyasını Visual Studio ile aç.
3. `KirtasiyeDB` veritabanını oluştur ve bağlantı dizesindeki sunucu adını kendi kurulumuna göre güncelle.
4. Projeyi derleyip çalıştır.
5.
