using By.Entities.Plasiyer;
using By.Entities.Sysmond;
using By.QueryBuilder.Data;
using By.QueryBuilder.Data.MS;
using By.QueryBuilder.Logger;
using By.QueryBuilder.Models;
using By.QueryBuilder.Result;

namespace By.Business.Plasiyer {
    public class CariService : BaseServiceMS<Cari>, ICariService {
        public CariService(ConnectionStringModel model, ILogManager logger) : base(model, logger) { }

        public async Task<IDataResult<IEnumerable<Cari>>> GetListByWhere(string whereSql) {
            var sql = $"SELECT * FROM CariHesap {whereSql} ORDER BY CariUnvan";
            return await QueryAsync<Cari>(sql, null);
        }

        public async Task<IDataResult<Cari>> GetByKodu(string cariKodu) {
            var sql = "SELECT TOP 1 * FROM CariHesap WHERE CariKodu = @CariKodu";
            var rs = await QueryAsync<Cari>(sql, new { CariKodu = cariKodu });
            if (rs.Success && rs.Data != null) {
                var item = rs.Data.FirstOrDefault();
                if (item != null) return new SuccessDataResult<Cari>(item);
            }
            return new ErrorDataResult<Cari>("Cari bulunamadı.");
        }

        /// <summary>
        /// Site'de M001/M002/... formatinda sonraki gecici Cari kodu uretir.
        /// Hem Ent=0 hem de Ent=1 olan tum prefix-li kayitlardaki en yuksek numerik suffix'i bulur.
        /// </summary>
        public async Task<string> SonrakiSiteCariKodu(string prefix = "M", int padDigits = 5) {
            try {
                var sql = $@"SELECT CariKodu FROM CariHesap
                             WHERE CariKodu LIKE @p
                             ORDER BY CariKodu DESC";
                var rs = await QueryAsync<string>(sql, new { p = prefix + "%" });
                int max = 0;
                if (rs.Success && rs.Data != null) {
                    foreach (var k in rs.Data) {
                        if (string.IsNullOrEmpty(k)) continue;
                        var num = k.Substring(prefix.Length);
                        if (int.TryParse(num, out int n) && n > max) max = n;
                    }
                }
                return prefix + (max + 1).ToString().PadLeft(padDigits, '0');
            } catch {
                return prefix + "1".PadLeft(padDigits, '0');
            }
        }

        /// <summary>
        /// Site'den yeni cari kart olusturur. Ent=0, EntCode boş, EntDate null.
        /// CariGuid yoksa NEWID atanir, KayitEden + KayitTarihi audit alanlari doldurulur.
        /// PlasiyerWebConnect bu kayidi Mikro'ya aktarinca Ent=1 + EntCode = mikro kodu olur,
        /// ardindan CariKodu da EntCode ile guncellenir (FaturaService.MikroyaFaturaAktarim'a benzer akis).
        /// </summary>
        public async Task<IDataResult<Cari>> SiteCariEkle(Cari cari, string kullanici) {
            try {
                if (cari == null) return new ErrorDataResult<Cari>("Cari bilgisi bos.");
                if (string.IsNullOrWhiteSpace(cari.CariUnvan))
                    return new ErrorDataResult<Cari>("Cari ünvanı zorunlu.");

                if (cari.CariGuid == null || cari.CariGuid == Guid.Empty)
                    cari.CariGuid = Guid.NewGuid();

                // Cari kodu verilmemisse otomatik uret
                if (string.IsNullOrWhiteSpace(cari.CariKodu))
                    cari.CariKodu = await SonrakiSiteCariKodu("M", 5);

                // Cari kodu cakisma kontrolu
                var dup = await GetByKodu(cari.CariKodu);
                if (dup.Success && dup.Data != null && dup.Data.CariGuid != cari.CariGuid)
                    return new ErrorDataResult<Cari>($"'{cari.CariKodu}' kodu zaten kayıtlı.");

                cari.Ent = 0;
                cari.EntCode = "";
                cari.EntDate = null;
                cari.KayitEden = kullanici ?? "";
                cari.KayitTarihi = DateTime.Now;
                if (cari.DovizCinsi == 0) cari.DovizCinsi = 0;

                var txList = new List<ExecuteTransactionModel> {
                    new ExecuteTransactionModel(GetInsertOrUpdateSqlWithId(""), cari)
                };
                var rs = await ExecuteTransactionAync(txList);
                if (!rs.Success) return new ErrorDataResult<Cari>(rs.Message);
                return new SuccessDataResult<Cari>(cari, "Cari kart oluşturuldu, aktarım programı Mikro'ya yansıtacak.");
            } catch (Exception ex) {
                return new ErrorDataResult<Cari>(ex.Message);
            }
        }

        public async Task<List<CariModel>> AraCariModelList(string ara, int limit = 100) {
            ara = (ara ?? "").Trim();
            string filtre;
            object? prm;
            if (string.IsNullOrEmpty(ara)) {
                filtre = "";
                prm = null;
            } else {
                filtre = " WHERE CariKodu LIKE @ara OR CariUnvan LIKE @ara ";
                prm = new { ara = "%" + ara + "%" };
            }

            var sql = $@"SELECT TOP {limit}
                        0           AS CARI_ID,
                        ''          AS CARI_TIP,
                        CariKodu    AS CARI_KODU,
                        CariUnvan   AS CARI_UNVAN
                    FROM CariHesap
                    {filtre}
                    ORDER BY CariUnvan ASC";

            var rs = await QueryAsync<CariModel>(sql, prm);
            if (!rs.Success || rs.Data == null) return new List<CariModel>();
            return rs.Data.ToList();
        }
    }
}
