# Apple Satış Analiz Dashboard

Modern bir Windows Forms uygulaması ile Apple ürün satışlarını analiz edin. Bu dashboard, satış verilerini kategoriler, çeyrekler ve ürünler bazında sunarak işletmelerin bilinçli kararlar almasına yardımcı olur.

![Dashboard Tasarımı](Design.png)

---

## Özellikler

### Özet Kartları
- **Toplam Satış**: Filtrelere göre toplam gelir
- **Toplam Kar**: Net kar miktarı
- **Toplam Sipariş**: Satış işlem sayısı
- **Toplam Ürün Satışı**: Satılan ürün adedi

### Grafikler
- **Çeyreklik Satış/Kar Grafiği**: Yıl ve çeyreklere göre satış ve kar karşılaştırması (Sütun grafik)
- **Kategori Dağılımı**: Apple ürün kategorilerine göre satış dağılımı (Doughnut grafik)

### En İyi Performans
- **Top 5 Ürün Listesi**: En çok satılan 5 ürün detaylı tablo ile
- **En İyi Çeyrek Göstergesi**: En karlı çeyreği otomatik tespit

### Dinamik Filtreleme
- **Yıl Filtresi**: 2024, 2025 veya tüm yıllar
- **Çeyrek Filtresi**: Q1, Q2, Q3, Q4 veya tümü
- **Kategori Filtresi**: iPhone, MacBook, iPad, iMac, Apple Watch, AirPods, Aksesuar

---

## Teknolojiler

| Teknoloji | Açıklama |
|-----------|----------|
| C# .NET Framework 4.8.1 | Ana geliştirme platformu |
| Windows Forms | Masaüstü UI framework |
| Microsoft SQL Server | Veritabanı (SQL Express) |
| System.Windows.Forms.DataVisualization | Grafik kütüphanesi |

---

## Kurulum

### Ön Gereksinimler

- Visual Studio 2019 veya üzeri
- .NET Framework 4.8.1
- Microsoft SQL Server (Express veya üzeri)
- SQL Server Management Studio (SSMS) - önerilen

### Adım 1: Veritabanı Kurulumu

**Hızlı Kurulum**: `AppleSalesDB_Setup.sql` dosyası ile veritabanını tek seferde oluşturabilirsiniz.

1. **SQL Server Management Studio (SSMS)** açın
2. SQL Server instance'ınıza bağlanın (varsayılan: `.\SQLEXPRESS`)
3. Yeni bir sorgu penceresi açın
4. `AppleSalesDB_Setup.sql` dosyasının içeriğini kopyalayıp yapıştırın
5. **Execute (F5)** tuşuna basın

Script otomatik olarak şunları yapar:
- AppleSalesDB veritabanını oluşturur
- Kategoriler, Urunler, Satislar tablolarını oluşturur
- 7 Apple kategorisi ekler
- 46 farklı Apple ürünü ekler
- 1000 adet rastgele satış verisi oluşturur (2024-2025)
- Doğrulama sorguları ile kurulumu kontrol eder

> **Not**: Bu projede kullanılan satış verileri tamamen rastgele oluşturulmuş demo verilerdir ve gerçek Apple satış rakamlarını yansıtmamaktadır. Uygulama yalnızca eğitim ve demonstrasyon amaçlıdır.

### Adım 2: Bağlantı Ayarı

`App.config` dosyasındaki bağlantı dizesini kendi ortamınıza göre düzenleyin:

```xml
<connectionStrings>
    <add name="AppleSalesDB" 
         connectionString="Server=.\SQLEXPRESS;Database=AppleSalesDB;Integrated Security=True;" 
         providerName="System.Data.SqlClient"/>
</connectionStrings>
```

Farklı bir SQL Server kullanıyorsanız `Server=` kısmını güncelleyin.

### Adım 3: Projeyi Çalıştırma

1. `SalesDashboard.sln` dosyasını Visual Studio ile açın
2. Build > Build Solution (Ctrl+Shift+B)
3. Debug > Start Debugging (F5)

---

## Proje Yapısı

```
SalesDashboard/
├── AppleSalesDB_Setup.sql    # Veritabanı kurulum scripti
├── Design.png                 # Dashboard tasarım görseli
├── SalesDashboard.sln        # Solution dosyası
└── SalesDashboard/
    ├── Form1.cs              # Ana form mantığı
    ├── Form1.Designer.cs     # Form tasarım kodu
    ├── Program.cs            # Uygulama giriş noktası
    ├── App.config            # Yapılandırma dosyası
    └── Properties/           # Assembly bilgileri
```

---

## Veritabanı Yapısı

### Tablolar

| Tablo | Açıklama |
|-------|----------|
| Kategoriler | Ürün kategorileri (iPhone, MacBook, iPad, vb.) |
| Urunler | Maliyet ve fiyat bilgileri ile ürünler |
| Satislar | Adet, fiyat ve tarih ile satış kayıtları |

### Kategoriler

| ID | Kategori | Ürün Sayısı |
|----|----------|-------------|
| 1 | iPhone | 11 |
| 2 | MacBook | 6 |
| 3 | iPad | 6 |
| 4 | iMac | 7 |
| 5 | Apple Watch | 6 |
| 6 | AirPods | 4 |
| 7 | Aksesuar | 6 |

---

## Tasarım

Dashboard, Apple'ın modern tasarım dilinden esinlenerek koyu tema ile tasarlanmıştır:

- **Arka Plan**: Koyu gri tonları (#282828)
- **Vurgu Renkleri**: Apple mavisi (#007AFF), Yeşil (#34C759)
- **Grafik Renkleri**: Apple'ın karakteristik renk paleti

---

## Lisans

Bu proje MIT lisansı altında lisanslanmıştır.

---

## Geliştirici

**Osman Yetkin**
