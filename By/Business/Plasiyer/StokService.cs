using By.Entities.Plasiyer;
using By.Entities.Sysmond;
using By.QueryBuilder.Data.MS;
using By.QueryBuilder.Logger;
using By.QueryBuilder.Models;
using By.QueryBuilder.Result;

namespace By.Business.Plasiyer {
    public class StokService : BaseServiceMS<Stok>, IStokService {
        public StokService(ConnectionStringModel model, ILogManager logger) : base(model, logger) { }

        public async Task<IDataResult<IEnumerable<Stok>>> GetListByWhere(string whereSql) {
            var sql = $"SELECT * FROM Stok {whereSql} ORDER BY StokAdi";
            return await QueryAsync<Stok>(sql, null);
        }

        public async Task<IDataResult<Stok>> GetByKodu(string stokKodu) {
            var sql = "SELECT TOP 1 * FROM Stok WHERE StokKodu = @StokKodu";
            var rs = await QueryAsync<Stok>(sql, new { StokKodu = stokKodu });
            if (rs.Success && rs.Data != null) {
                var item = rs.Data.FirstOrDefault();
                if (item != null) return new SuccessDataResult<Stok>(item);
            }
            return new ErrorDataResult<Stok>("Stok bulunamadı.");
        }

        // Stok arama (StokKodu / StokAdi / Barkodu LIKE) + Fiyat + Miktar JOIN
        public async Task<List<SysmondStokFiyatGor>> AraSysmondList(string ara, int limit = 200) {
            ara = (ara ?? "").Trim();
            string filtre;
            object? prm;
            if (string.IsNullOrEmpty(ara)) {
                filtre = "";
                prm = null;
            } else {
                filtre = " WHERE s.StokKodu LIKE @ara OR s.StokAdi LIKE @ara OR s.Barkodu LIKE @ara ";
                prm = new { ara = "%" + ara + "%" };
            }

            var sql = $@"SELECT TOP {limit}
                        s.StokKodu      AS STOK_KODU,
                        s.StokAdi       AS STOK_ADI,
                        s.Kdv           AS KDV,
                        s.Barkodu       AS BARKODU,
                        s.StokYabanciIsim AS STOK_YABANCI_ISIM,
                        s.StokBirim     AS STOK_BIRIMI,
                        ISNULL(f.Fiyat, 0)   AS FIYAT,
                        s.Doviz         AS DOVIZ,
                        ISNULL(m.Miktar, 0)  AS TOPLAM_MIKTAR
                    FROM Stok s
                    LEFT OUTER JOIN StokFiyat   f ON f.StokKodu = s.StokKodu AND COALESCE(f.CariKodu,'') = ''
                    LEFT OUTER JOIN StokMiktar  m ON m.StokKodu = s.StokKodu
                    {filtre}
                    ORDER BY s.StokAdi";

            var rs = await QueryAsync<SysmondStokFiyatGor>(sql, prm);
            if (!rs.Success || rs.Data == null) return new List<SysmondStokFiyatGor>();
            return rs.Data.ToList();
        }

        public async Task<SysmondStokFiyatGor?> BarkoddanBulSysmond(string barkod) {
            barkod = (barkod ?? "").Trim();
            if (string.IsNullOrEmpty(barkod)) return null;

            var sql = @"SELECT TOP 1
                        s.StokKodu      AS STOK_KODU,
                        s.StokAdi       AS STOK_ADI,
                        s.Kdv           AS KDV,
                        s.Barkodu       AS BARKODU,
                        s.StokYabanciIsim AS STOK_YABANCI_ISIM,
                        s.StokBirim     AS STOK_BIRIMI,
                        ISNULL(f.Fiyat, 0)   AS FIYAT,
                        s.Doviz         AS DOVIZ,
                        ISNULL(m.Miktar, 0)  AS TOPLAM_MIKTAR
                    FROM Stok s
                    LEFT OUTER JOIN StokFiyat  f ON f.StokKodu = s.StokKodu AND COALESCE(f.CariKodu,'') = ''
                    LEFT OUTER JOIN StokMiktar m ON m.StokKodu = s.StokKodu
                    WHERE s.Barkodu = @barkod";

            var rs = await QueryAsync<SysmondStokFiyatGor>(sql, new { barkod });
            if (!rs.Success || rs.Data == null) return null;
            return rs.Data.FirstOrDefault();
        }
    }
}
