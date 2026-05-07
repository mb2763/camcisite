# CLAUDE.md - Rapor-Fatura Projesi

## Proje Ozeti

Turk isletmeleri icin fatura yonetimi, kontrol raporu olusturma ve finansal raporlama uygulamasi. Mikro ERP (Sysmond) sistemiyle entegre calisir. ASP.NET Core 8.0 Blazor Server-Side uzerinde gelistirilmistir.

## Teknoloji Yigini

- **Framework**: .NET 8.0, Blazor Server-Side
- **UI**: DevExpress Blazor 24.2.3, Bootstrap 5
- **Veritabani**: SQL Server (EF Core 8.0 + Dapper 2.1)
- **Diger**: RestSharp, Newtonsoft.Json, ExcelDataReader, BlazorBarcodeScanner (ZXing)
- **Ozel Kutuphaneler**: By.QueryBuilder.N8.dll, By.Blazor.24.dll (`_Dll/` klasorunde)

## Cozum Yapisi

```
RaporFatura.sln
├── ByUI/          # Blazor Server frontend (sunum katmani)
├── By/            # Is mantigi ve veri erisim katmani
└── _Dll/          # Harici DLL referanslari
```

## Derleme ve Calistirma

```bash
dotnet build RaporFatura.sln
dotnet run --project ByUI
```

- Development: https://localhost:7060 / http://localhost:5060
- IIS Express: http://localhost:14099

## Kod Konvansiyonlari

### Adlandirma

- **Turkce tanimlayicilar**: Fatura, Cari, Depo, Sube, Personel, Kullanici, Etiket
- **Siniflar/Metotlar**: PascalCase (GetKullaniciByKodu, SaveFatura)
- **Ozel alanlar**: camelCase veya alt cizgi oneki (_mikroSqlConnectionFactory)
- **Sabitler**: UPPER_CASE (ACCESS_TOKEN_KEY)

### Sayfa/Bilesen Adlandirma Kalibi

- Sayfalar: `Pag_SayfaAdi.razor`
- Popup/Modal: `Pop_PopupAdi.razor`
- Satir bilesenleri: `Row_BilesenAdi.razor`

### Mimari Katmanlar

1. **Entities**: POCO domain modelleri (DataAnnotations ile)
2. **Business/Services**: IService arayuzu + somut uygulama (BaseServiceMS<T> turevi)
3. **Business/Managers**: Ust duzey orkestrasyon (FaturaManager, SiteAyarManager, UzakManager)
4. **DataAccess**: DatabaseOlustur (sema), MikroSqlConnectionFactory (baglanti)
5. **Pages**: Blazor bilesenleri, sayfalar, paylasilan layoutlar
6. **Services (ByUI)**: Auth, Licensing, PrintManager

### Sonuc Tipleri

- `IDataResult<T>`, `IResult` (By.QueryBuilder kutuphanesinden)
- `SuccessDataResult`, `ErrorDataResult` dondurilir
- Kullaniciya Toast bildirimleri (error, info, success)

## Kimlik Dogrulama

- Ozel `ByAuthService` (AuthenticationStateProvider)
- `AccountManager` ile giris/cikis
- ClaimsPrincipal tabanli, `ProtectedLocalStorage` ile saklanir
- Modul bazli izin matrisi: `KullaniciIzin` tablosu

## Veritabani

- **programconnection**: Yerel FaturaRaporDB (uygulama verileri - FaturaRapor tablosu burada)
- **mikroconnection**: Uzak Mikro ERP veritabani (STOK_HAREKETLERI, STOKLAR, SIPARISLER vb.)
- PK: Guid, Audit alanlari: KayitEden, Guncelleyen, KayitTarihi, GuncellemeTarihi

## Mikro ERP Tablo Baglantilari

Fatura rapor sorgusunda kullanilan Mikro ERP tablolari ve JOIN iliskileri:

| Alan | STOKLAR FK | Referans Tablo | Kolon |
|------|-----------|----------------|-------|
| Sezon Adi | `sto_sezon_kodu` | `STOK_YILSEZON_TANIMLARI` | `ysn_ismi` |
| Model Adi | `sto_model_kodu` | `STOK_MODEL_TANIMLARI_CHOOSE_2` | `msg_S_0070` |
| Reyon Ismi | `sto_reyon_kodu` | `STOK_REYONLARI_CHOOSE_2` | `msg_S_1080` |
| Alt Grup Adi | `sto_altgrup_kod` | `STOK_ALT_GRUPLARI_CHOOSE_2` | `msg_S_0136` |
| Ana Grup Adi | `sto_anagrup_kod` | `STOK_ANA_GRUPLARI` | `san_isim` |
| Uretici Adi | `sto_uretici_kodu` | `STOK_URETICILERI` | `urt_ismi` |
| Hammadde Adi | `sto_hammadde_kodu` | `STOK_ANAHAMMADDELERI` | `ahm_ismi` |
| Kategori Adi | `sto_kategori_kodu` | `STOK_KATEGORILERI` | `ktg_isim` |
| Birim | `sto_birim1_ad` | (dogrudan STOKLAR) | - |
| Cari Ismi | `sth_cari_kodu` | `fn_CarininIsminiBul()` fonksiyonu | - |

Referans: `D:\Projelerimmm\MobilMikroApi - V17` projesindeki entity dosyalari

## Onemli Klasor Yapisi

```
By/
  Business/Faturalar/       # Fatura servisleri (FaturaRaporService dahil)
  Business/Kullanicilar/    # Kullanici yonetimi
  Business/Personeller/     # Personel servisleri
  Business/Managers/        # FaturaManager, SiteAyarManager, UzakManager
  Business/ApiService/      # Dis API entegrasyonu
  Entities/Fatura/          # FaturaRapor, Fatura, FaturaHareket entity'leri
  Entities/Sysmond/         # Sysmond ERP modelleri

ByUI/
  Pages/Faturalar/          # Fatura sayfalari
    Pag_FaturaRapor.razor   # Ana fatura listesi (sekmeli: Tumu/Kontrol Yapilmamis/Yarim/Tam)
    Pop_KontrolRaporu.razor # Kontrol raporu popup formu (yazdirma/PDF destekli)
  Pages/Kullanicilar/       # Kullanici sayfalari
  Pages/Raporlar/           # Rapor sayfalari (Satis/Satinalma Analizi)
  Pages/BarkodOkuma/        # Barkod tarama
  Pages/BasePages/BasePage.cs   # Tum sayfalarin temel sinifi (auth, toast, mesajlasma)
  Services/Auth/            # Kimlik dogrulama servisleri
  wwwroot/js/site.js        # JS fonksiyonlari (printKontrolRaporu vb.)
  wwwroot/Reports/          # REPX rapor tanimlari
```

## Haric Tutulan Klasorler (Derlenmez)

Asagidaki klasorler `.csproj` dosyalarinda derleme/icerikten cikarilmistir:
- `Business\ApiService\NewFolder\**`, `Business\_old\**`
- `Entities\_old\**`, `Pages\_old\**`, `Pages\EFaturalar\**`, `Pages\Fisler\**`

## Kontrol Raporu Sistemi

### Akis
1. Fatura listesinde (`Pag_FaturaRapor`) her hareket satirinda "Kontrol Yap" butonu
2. Butona tiklaninca `Pop_KontrolRaporu` popup acilir (FaturaRapor entity'si ile)
3. Kullanici kontrol verilerini doldurur, "Taslak Kaydet" veya "Kaydet ve Tamamla" yapar
4. Tamamlanan kontroller fatura listesinde yesil isaretlenir, buton "Goruntule"ye doner
5. 4 sekme ile filtreleme: Tumu / Kontrol Yapilmamis / Yarim Kontrol / Tam Kontrol

### Kontrol Raporu Alanlari (FaturaRapor entity)
- Rapor ust bilgileri: RaporTarihi, RaporNo, EvrakTarihi, EvrakSeri/Sira/No
- Musteri/Siparis: MusteriIrsaliyeNo, MusteriUretimTakipNo, MusteriAdi, SiparisNo, CariKodu/Unvan
- Stok/Urun: StokKodu, StokIsmi, UrunReferansNo, Miktar, SatisMiktari, Tutar, Birim1
- Kaplama/Proses: LakDurumu, KaplamaKalinligi, ProsesAdi, PasivasyonRengi, ReferansNormStandart
- Stok siniflandirma: SezonAdi, ModelAdi, ReyonAdi, AltGrupAdi, AnaGrupAdi, UreticiAdi, AnaHammaddeAdi, KategoriAdi
- 6 kontrol satiri: Kontrol1-6 (Ozellik, OlcuVeTolerans, KontrolMetodu, NumuneBuyuklugu, Frekans, OlcumSonucu)
- Aciklama, Mesaj1, Mesaj2, KontrolEden, OnaylayanKisi

### Yazdirma/PDF
- `printKontrolRaporu()` JS fonksiyonu (site.js)
- Gizli iframe yontemi ile yazdirir (Blazor SignalR baglantisini bozmaz)
- Input degerleri clone'lanip duz text'e cevrilir
- `@page { margin: 0 }` ile tarayici header/footer kaldirilir

## SQL Sorgu Optimizasyonlari

UzakManager.GetFaturaRaporList sorgusunda:
- `CariTekil` CTE: `fn_CarininIsminiBul` her cari kodu icin 1 kez cagirilir (eskiden satir basina 2x)
- `SipBilgi` CTE: Siparis bilgileri tek seferde hesaplanir (eskiden OUTER APPLY ile N+1)
- `StokTekil` CTE: Sadece ilgili stok kodlari taranir (`WHERE sto_kod IN (...)`) + referans tablolariyla JOIN
- `WITH (NOLOCK)` hint'leri eklenmis
- `CommandTimeout = 120` saniye

## Sayfa Yukleme Davranisi

- Fatura listesi sayfasi (`Pag_FaturaRapor`) bos acilir, veri otomatik yuklenmez
- "Ara" butonuna basilinca skeleton animasyon gosterilir, sonra veriler yuklenir
- `OnInitializedAsync` yerine `OnInitialized` kullanilir (sayfa aninda render olur)
- `LoadDataAsync` icinde `StateHasChanged() + Task.Yield()` ile UI thread serbest birakilir

## Temel Ozellikler

1. Fatura goruntuleme, filtreleme, detay genisletme (skeleton yukleme animasyonu)
2. Kontrol raporu olusturma (popup form, 6 kontrol satiri, stok siniflandirma)
3. Kontrol durumu takibi (sekmeli: Tumu/Yapilmamis/Yarim/Tam + renk kodlu kartlar)
4. Yazdirma/PDF (gizli iframe yontemi, tarayici header/footer kaldirilmis)
5. Kullanici CRUD, sifre degistirme, rol atama
6. Personel kayit ve takip
7. Sube yonetimi
8. Barkod tarama (ZXing)
9. Satis/Satinalma analiz raporlari (DevExpress REPX)
10. Rol bazli erisim kontrolu (modul bazli izin matrisi)
11. Mikro ERP entegrasyonu (STOK_HAREKETLERI, STOKLAR, SIPARISLER + referans tablolari)
12. Excel iceri/disari aktarim
