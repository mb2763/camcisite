

namespace By.Entities.Sysmond {
    public class SysmondStokFiyatGor {
         
        public int? STOK_ID { get; set; }
        public string? STOK_KODU { get; set; }
        public string? STOK_ADI { get; set; }
        public double? KDV { get; set; }
        public string? BARKODU { get; set; }
        public string? STOK_YABANCI_ISIM { get; set; }
        public string? STOK_BIRIMI { get; set; }
        // public string STOK_RESIM { get; set; }
        public double? FIYAT { get; set; }
        public string? DOVIZ { get; set; }
        public string? GRUP_KODU { get; set; }
        public string? FIRMA { get; set; }
        public double? DEPO_DURUM { get; set; }
        public DateTime? SON_ALIS_TARIHI { get; set; }
        public double? SON_ALIS_FIYATI { get; set; }
        public double? SON_SATIS_FIYATI { get; set; }
        public double? SON_3AY_SATIS_ADET { get; set; }
        public double? SON_1AY_SATIS_ADET { get; set; }
        public double? SON_ALIS_ADET { get; set; }

        public double YILDIRIM { get; set; }
        public double BALKAN { get; set; }
        public double DEPO { get; set; }
        public double KENT_MEYDANI { get; set; }
        public double FOMARA { get; set; }
        public double FSM_BULVARI { get; set; }
        public double GURSU { get; set; }
        public double DEMIRTAS { get; set; }
        public double TOPLAM_MIKTAR { get; set; }
        public double SecilenMiktar { get; set; }

        public SysmondStokFiyatGor() {
            SecilenMiktar = 0;
            }

        public SysmondStokFiyatGor Clone() {
            return (SysmondStokFiyatGor)MemberwiseClone();
            }


        public static string GetSelectSql(string andwhere) {
            string sql = " select TOP 20 * from View_StokFiyatGor sf LEFT OUTER JOIN View_StokDepoList sd ON sf.STOK_ID=sd.StokId  where 1 = 1  " + andwhere;
            return sql;
            }


        }
    }
