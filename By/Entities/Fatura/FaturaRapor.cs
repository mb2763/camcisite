using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("FaturaRapor")]
public class FaturaRapor {
    [Key]
    public Guid Id { get; set; }

    public Guid RaporGuid { get; set; } = Guid.NewGuid();

    // Kaynak kayıt
    public Guid StokHareketGuid { get; set; }

    // Durum / kayıt bilgileri
    public string RaporDurumu { get; set; } = "Taslak"; // Taslak, Tamamlandi, Iptal vb.
    public DateTime KayitTarihi { get; set; } = DateTime.Now;
    public string KaydedenKullanici { get; set; } = string.Empty;
    public DateTime? GuncellemeTarihi { get; set; }
    public string GuncelleyenKullanici { get; set; } = string.Empty;

    // =========================================================
    // RAPOR ÜST BİLGİLERİ
    // =========================================================
    public DateTime RaporTarihi { get; set; } = DateTime.Now;
    public string RaporNo { get; set; } = string.Empty;

    public DateTime EvrakTarihi { get; set; }
    public string EvrakSeri { get; set; } = string.Empty;
    public int EvrakSira { get; set; }
    public string EvrakNo { get; set; } = string.Empty;

    // =========================================================
    // MÜŞTERİ / SİPARİŞ / CARİ BİLGİLERİ
    // =========================================================
    public string MusteriIrsaliyeNo { get; set; } = string.Empty;      // Customer Bill No
    public string MusteriUretimTakipNo { get; set; } = string.Empty;   // Batch No

    public string MusteriNo { get; set; } = string.Empty;
    public string MusteriAdi { get; set; } = string.Empty;

    public string SiparisNo { get; set; } = string.Empty;
    public string SiparisAciklama2 { get; set; } = string.Empty;

    public string CariKodu { get; set; } = string.Empty;               // C/H kodu
    public string CariUnvan { get; set; } = string.Empty;              // C/H ünvanı

    public string CevikFaturaNo { get; set; } = string.Empty;          // Bill No
    public string BelgeNo { get; set; } = string.Empty;

    // =========================================================
    // STOK / ÜRÜN BİLGİLERİ
    // =========================================================
    public decimal Miktar { get; set; }                                // Quantity
    public decimal? SatisMiktari { get; set; }
    public decimal Tutar { get; set; }                                  // Amount
    public string Birim1 { get; set; } = string.Empty;

    public string UrunReferansNo { get; set; } = string.Empty;
    public string UrunReferansAdi { get; set; } = string.Empty;
    public string PartNo { get; set; } = string.Empty;

    public string StokKodu { get; set; } = string.Empty;
    public string StokIsmi { get; set; } = string.Empty;

    public string LakDurumu { get; set; } = string.Empty;              // Var / Yok
    public string KaplamaKalinligi { get; set; } = string.Empty;
    public string ProsesAdi { get; set; } = string.Empty;
    public string PasivasyonRengi { get; set; } = string.Empty;
    public string ReferansNormStandart { get; set; } = string.Empty;

    // =========================================================
    // STOK SINIFLANDIRMA BİLGİLERİ
    // =========================================================
    public string SezonAdi { get; set; } = string.Empty;
    public string ModelAdi { get; set; } = string.Empty;
    public string ReyonAdi { get; set; } = string.Empty;
    public string AltGrupAdi { get; set; } = string.Empty;
    public string AnaGrupAdi { get; set; } = string.Empty;
    public string UreticiAdi { get; set; } = string.Empty;
    public string AnaHammaddeAdi { get; set; } = string.Empty;
    public string KategoriAdi { get; set; } = string.Empty;

    // =========================================================
    // RAPOR GENEL AÇIKLAMA
    // =========================================================
    public string Aciklama { get; set; } = string.Empty;
    public string Mesaj1 { get; set; } = string.Empty;
    public string Mesaj2 { get; set; } = string.Empty;

    // =========================================================
    // KONTROL EDEN / ONAYLAYAN
    // =========================================================
    public string KontrolEden { get; set; } = string.Empty;
    public string OnaylayanKisi { get; set; } = string.Empty;

    // =========================================================
    // KONTROL SATIRI 1
    // =========================================================
    public string Kontrol1_Ozellik { get; set; } = "Kaplama Kalınlığı";
    public string Kontrol1_OlcuVeTolerans { get; set; } = string.Empty;
    public string Kontrol1_KontrolMetodu { get; set; } = "Kaplama kalınlığı ölçüm cihazı";
    public string Kontrol1_NumuneBuyuklugu { get; set; } = "3 adet";
    public string Kontrol1_Frekans { get; set; } = "1 Askı/Dolap";
    public string Kontrol1_OlcumSonucu { get; set; } = string.Empty;

    // =========================================================
    // KONTROL SATIRI 2
    // =========================================================
    public string Kontrol2_Ozellik { get; set; } = "Kaplama Rengi";
    public string Kontrol2_OlcuVeTolerans { get; set; } = string.Empty;
    public string Kontrol2_KontrolMetodu { get; set; } = "GÖZ";
    public string Kontrol2_NumuneBuyuklugu { get; set; } = "3 adet";
    public string Kontrol2_Frekans { get; set; } = "1 Askı/Dolap";
    public string Kontrol2_OlcumSonucu { get; set; } = string.Empty;

    // =========================================================
    // KONTROL SATIRI 3
    // =========================================================
    public string Kontrol3_Ozellik { get; set; } = "Lak Kontrolü";
    public string Kontrol3_OlcuVeTolerans { get; set; } = string.Empty;
    public string Kontrol3_KontrolMetodu { get; set; } = "GÖZ";
    public string Kontrol3_NumuneBuyuklugu { get; set; } = "3 adet";
    public string Kontrol3_Frekans { get; set; } = "1 Askı/Dolap";
    public string Kontrol3_OlcumSonucu { get; set; } = string.Empty;

    // =========================================================
    // KONTROL SATIRI 4
    // =========================================================
    public string Kontrol4_Ozellik { get; set; } = "Görünüm Kontrolü";
    public string Kontrol4_OlcuVeTolerans { get; set; } = "Yüzeyde kabarma, kaplanmamış bölge ve pas olmamalıdır";
    public string Kontrol4_KontrolMetodu { get; set; } = "GÖZ";
    public string Kontrol4_NumuneBuyuklugu { get; set; } = "3 adet";
    public string Kontrol4_Frekans { get; set; } = "1 Askı/Dolap";
    public string Kontrol4_OlcumSonucu { get; set; } = "UYGUN / OKEY";

    // =========================================================
    // KONTROL SATIRI 5
    // =========================================================
    public string Kontrol5_Ozellik { get; set; } = "Tuz Sisi Dayanımı-Beyaz";
    public string Kontrol5_OlcuVeTolerans { get; set; } = string.Empty;
    public string Kontrol5_KontrolMetodu { get; set; } = "Dış Laboratuar";
    public string Kontrol5_NumuneBuyuklugu { get; set; } = "1 adet";
    public string Kontrol5_Frekans { get; set; } = "YIL";
    public string Kontrol5_OlcumSonucu { get; set; } = string.Empty;

    // =========================================================
    // KONTROL SATIRI 6
    // =========================================================
    public string Kontrol6_Ozellik { get; set; } = "Tuz Sisi Dayanımı-Kırmızı";
    public string Kontrol6_OlcuVeTolerans { get; set; } = string.Empty;
    public string Kontrol6_KontrolMetodu { get; set; } = "Dış Laboratuar";
    public string Kontrol6_NumuneBuyuklugu { get; set; } = "1 adet";
    public string Kontrol6_Frekans { get; set; } = "YIL";
    public string Kontrol6_OlcumSonucu { get; set; } = string.Empty;
    }