## Proje Özeti

**Not Kayıt Sistemi**, öğretmenlerin öğrenci notlarını kaydetmesi, yönetmesi ve ortalamaları hesaplayıp öğrencilerin başarı durumlarını takip etmesini sağlayan bir Windows Forms masaüstü uygulamasıdır.

---

## Teknoloji Stack

| Bileşen | Versiyon |
|---------|----------|
| Framework | .NET 10 |
| Dil | C# 14.0 |
| Veritabanı | Microsoft SQL Server |
| UI Framework | Windows Forms |
| Kütüphane | Microsoft.Data.SqlClient |

---

## Veritabanı Yapısı

### Tablo: TBLDERS

Ana veri tablosu, öğrencilerin kimlik bilgileri, sınav notları ve akademik başarı durumlarını saklar.

#### Sütun Tanımlamaları

| Sütun Adı | Veri Tipi | Açıklama | Null Değer |
|-----------|-----------|---------|-----------|
| OGRID | smallint | Öğrenci Kayıt ID (Primary Key) | ✗ |
| OGRNUMARA | char(4) | Öğrenci Numarası | ✓ |
| OGRAD | varchar(15) | Öğrencinin Adı | ✓ |
| OGRSOYAD | varchar(20) | Öğrencinin Soyadı | ✓ |
| OGRS1 | tinyint | Birinci Sınav Notu (0-100) | ✓ |
| OGRS2 | tinyint | İkinci Sınav Notu (0-100) | ✓ |
| OGRS3 | tinyint | Üçüncü Sınav Notu (0-100) | ✓ |
| ORTALAMA | decimal(18, 2) | Üç Sınavın Ortalaması | ✓ |
| DURUM | bit | Geçme Durumu (1=Geçti, 0=Kaldı) | ✓ |

#### Veri Örnekleri

| OGRID | OGRNUMARA | OGRAD | OGRSOYAD | OGRS1 | OGRS2 | OGRS3 | ORTALAMA | DURUM |
|-------|-----------|-------|----------|-------|-------|-------|----------|-------|
| 1 | 1235 | ALİ | YILDIZ | 75 | 81 | 25 | 60.33 | True |
| 2 | 1346 | MEHMET | ÇINAR | 78 | 95 | 50 | 74.33 | True |
| 3 | 1438 | AYŞE | GÜNEŞ | 65 | 66 | 85 | 72.00 | True |
| 4 | 1785 | VEYSEL | ÇINAR | 14 | 81 | 40 | 45.00 | False |
| 5 | 1662 | EDA | KAYA | 74 | 65 | 98 | 79.00 | True |
| 6 | 1485 | FURKAN | İNCE | 45 | 40 | 28 | 37.67 | False |
| 7 | 1698 | BARAN | YÜCEDAĞ | 52 | 96 | 77 | 75.00 | True |
| 8 | 1782 | YUNUS | MEŞE | 36 | 28 | 75 | 46.33 | False |
| 9 | 1238 | SİNEM | TELLİ | 78 | 42 | 58 | 59.33 | True |
| 10 | 1336 | ÖMER | ÖZTÜRK | 25 | 36 | 95 | 52.00 | True |
| 11 | 1227 | MELİH | DEMİR | 10 | 25 | 36 | 23.67 | False |

---

## Uygulama Özellikleri

### 1. Öğrenci Listesi Görüntüleme
**Metod:** `Listele()`
- Veritabanından tüm öğrenci bilgilerini sorgular
- DataGridView kontrolünde tüm öğrencileri listeler
- Sorguda kullanılan SQL: `SELECT * FROM TBLDERS`

### 2. Geçen/Kalan Öğrenci Sayısı
**Metod:** `GecenKalanHesapla()`
- Başarılı olan öğrenci sayısını hesaplar (DURUM=1)
- Başarısız olan öğrenci sayısını hesaplar (DURUM=0)
- Sonuçları LblGecen ve LblKalan etiketlerinde gösterir

| Sorgu | SQL |
|-------|-----|
| Geçen Sayısı | `SELECT COUNT(*) FROM TBLDERS WHERE DURUM=1` |
| Kalan Sayısı | `SELECT COUNT(*) FROM TBLDERS WHERE DURUM=0` |

**Mevcut Veriler:**
- Geçen Öğrenci: 7
- Kalan Öğrenci: 4

### 3. Yeni Öğrenci Ekleme
**Olay:** `button1_Click()`
- Öğrenci Numarası
- Öğrencinin Adı
- Öğrencinin Soyadı

```sql
INSERT INTO TBLDERS (OGRNUMARA, OGRAD, OGRSOYAD) 
VALUES (@P1, @P2, @P3)
```

### 4. Öğrenci Seçimi ve Not Girişi
**Olay:** `dataGridView1_CellClick()`
- DataGrid'den seçilen satırın tüm bilgileri form kontrolleriyle doldurulur
- MskNumara, TxtAd, TxtSoyad, TxtSinav1, TxtSinav2, TxtSinav3 alanlarında gösterilir

### 5. Not Ortalaması Hesaplama ve Başarı Durumu Belirleme
**Olay:** `button2_Click()`

**Hesaplama Formülü:**
```
Ortalama = (Sınav1 + Sınav2 + Sınav3) / 3
```

**Başarı Kriteri:**
- Ortalama ≥ 50: **Geçti** (DURUM=1)
- Ortalama < 50: **Kaldı** (DURUM=0)

**Güncelleme Sorgusu:**
```sql
UPDATE TBLDERS 
SET OGRS1=@P1, OGRS2=@P2, OGRS3=@P3, ORTALAMA=@P4, DURUM=@P5 
WHERE OGRNUMARA=@P6
```

---

## Form Kontrolleri ve Bileşenler

| Kontrol Adı | Tip | Kullanım Amacı |
|------------|-----|-----------------|
| dataGridView1 | DataGridView | Öğrenci listesini gösterir |
| MskNumara | MaskedTextBox | Öğrenci numarası girişi |
| TxtAd | TextBox | Öğrenci adı girişi |
| TxtSoyad | TextBox | Öğrenci soyadı girişi |
| TxtSinav1 | TextBox | Birinci sınav notu girişi |
| TxtSinav2 | TextBox | İkinci sınav notu girişi |
| TxtSinav3 | TextBox | Üçüncü sınav notu girişi |
| LblOrtalama | Label | Ortalama gösterimi |
| LblGecen | Label | Geçen öğrenci sayısı |
| LblKalan | Label | Kalan öğrenci sayısı |
| button1 | Button | Öğrenci ekleme |
| button2 | Button | Not ortalaması hesapla ve güncelle |

---

## İş Akışı (Workflow)

```
1. Uygulama Başlatılır
   ↓
2. Listele() çağrılır → Tüm öğrenciler yüklenir
   ↓
3. GecenKalanHesapla() → Geçen/Kalan sayıları hesaplanır
   ↓
4. Kullanıcı İşlem Seçer:
   
   ├─ YENİ ÖĞRENCİ EKLEME:
   │  ├─ Numarası, Adı, Soyadı girilir
   │  ├─ button1 tıklanır
   │  ├─ INSERT sorgusu çalıştırılır
   │  └─ Listele() çağrılarak liste güncellenir
   │
   └─ NOT ORTALAMASI HESAPLAMA:
      ├─ Listeden öğrenci seçilir
      ├─ Sınav notları girilir
      ├─ button2 tıklanır
      ├─ Ortalama = (S1+S2+S3)/3 hesaplanır
      ├─ Durum belirlenir (Geçti/Kaldı)
      ├─ UPDATE sorgusu çalıştırılır
      └─ Listele() çağrılarak liste güncellenir
```

---

## Veritabanı Bağlantı Bilgileri

```csharp
Data Source=YOUR_PC_DB
Initial Catalog=DbNotKayit
Integrated Security=True
Trust Server Certificate=True
```

| Parametre | Değer |
|-----------|-------|
| Sunucu | YOUR_PC_DB |
| Veritabanı | DbNotKayit |
| Kimlik Doğrulama | Windows Authentication |

---




