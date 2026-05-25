# Sınav Sonuç Sistemi
**Doğuş Üniversitesi Meslek Yüksekokulu**  
Görsel Programlama Dersi | 2025-2026 Bahar Dönemi  
**Öğrenci:** Cemre Akkaya | **No:** 202507125009

---

## 📁 Proje Yapısı

```
SinavSonucSistemi/
├── Program.cs                    → Uygulamanın başlangıç noktası
├── SinavSonucSistemi.csproj      → Proje dosyası
├── Models/
│   └── Models.cs                 → Veri modelleri (Kullanici, Ogrenci, Ders, Not)
├── Database/
│   ├── DatabaseHelper.cs         → MySQL bağlantı yöneticisi
│   └── veritabani_kurulum.sql    → Veritabanı kurulum scripti
└── Forms/
    ├── GirisForm.cs              → Giriş ekranı (Öğrenci / Öğretmen)
    ├── OgretmenForm.cs           → Öğretmen paneli (CRUD işlemleri)
    └── OgrenciForm.cs            → Öğrenci paneli (Not görüntüleme)
```

---

## 🛠️ Kurulum Adımları

### 1. Gereksinimler
- Visual Studio 2022 (Community veya üzeri)
- .NET 6.0 SDK
- MySQL Server 8.0+
- MySQL Connector/NET (NuGet ile otomatik yüklenir)

### 2. Veritabanı Kurulumu
```sql
-- MySQL Workbench veya komut satırında çalıştırın:
source veritabani_kurulum.sql
```

### 3. Bağlantı Ayarı
`Database/DatabaseHelper.cs` dosyasında şu satırı güncelleyin:
```csharp
private static string connectionString =
    "Server=localhost;Database=sinav_sonuc_db;Uid=root;Pwd=SIFRENZ;Charset=utf8;";
```

### 4. Projeyi Çalıştırma
```bash
dotnet restore
dotnet run
```
Ya da Visual Studio'da F5 ile çalıştırın.

---

## 🔑 Varsayılan Giriş Bilgileri

| Rol | Kullanıcı Adı | Şifre |
|-----|--------------|-------|
| Öğretmen | ogretmen | ogretmen123 |
| Öğrenci | 202507125009 | 202507125009 |
| Öğrenci | 202507125010 | 202507125010 |

> **Not:** Öğrenci girişinde kullanıcı adı = öğrenci numarası, şifre de aynı numaradır.

---

## ✨ Özellikler

### Öğretmen Paneli
- ✅ Öğrenci ekleme, güncelleme, silme
- ✅ Öğrenci arama (ad, soyad, numara)
- ✅ Not girişi (Vize + Final)
- ✅ Otomatik ortalama hesaplama (%40 Vize, %60 Final)
- ✅ Otomatik harf notu belirleme (AA → FF)
- ✅ Geçti / Kaldı durumu
- ✅ Not güncelleme ve silme
- ✅ Not arama (öğrenci adı, numarası)
- ✅ Ders bazlı başarı raporu
- ✅ Renk kodlu tablo (Yeşil: Geçti, Kırmızı: Kaldı)

### Öğrenci Paneli
- ✅ Kişisel not listesi görüntüleme
- ✅ Ders arama
- ✅ Genel ortalama özeti
- ✅ Geçti/Kaldı sayısı özeti
- ✅ Harf notu renk kodlaması

### Harf Notu Skalası
| Aralık | Harf |
|--------|------|
| 90-100 | AA |
| 85-89  | BA |
| 80-84  | BB |
| 75-79  | CB |
| 70-74  | CC |
| 65-69  | DC |
| 60-64  | DD |
| 50-59  | FD |
| 0-49   | FF |

---

## 🗄️ Veritabanı Şeması

```
Kullanicilar (KullaniciID, KullaniciAdi, Sifre, Rol, OgrenciID, AdSoyad)
Ogrenciler   (OgrenciID, Ad, Soyad, Numara, Sinif, Email)
Dersler      (DersID, DersAdi, DersKodu, Ogretmen)
Notlar       (NotID, OgrenciID, DersID, Vize, Final, Ortalama*, HarfNotu, Durum)
```
*Ortalama: MySQL GENERATED ALWAYS sütunu (otomatik hesaplanır)
