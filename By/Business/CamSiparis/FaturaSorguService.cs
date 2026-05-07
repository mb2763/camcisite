using By.Entities.Plasiyer;
using By.QueryBuilder.Data;
using By.QueryBuilder.Data.MS;
using By.QueryBuilder.Logger;
using By.QueryBuilder.Models;
using By.QueryBuilder.Result;

namespace By.Business.CamSiparis {
    public class FaturaSorguService : BaseServiceMS<Fatura>, IFaturaSorguService {
        public FaturaSorguService(ConnectionStringModel model, ILogManager logger) : base(model, logger) { }

        public async Task<IDataResult<IEnumerable<Fatura>>> GetFaturaList(string whereSql, bool silinenleriDahilEt = false) {
            // Soft-delete: varsayilan olarak silinenler haric. Eger silinenleriDahilEt=false ise WHERE'a Silindi=0 ekle.
            string baseFilter = silinenleriDahilEt ? "" : "ISNULL(Silindi,0)=0";
            string finalWhere;
            if (string.IsNullOrWhiteSpace(whereSql)) {
                finalWhere = string.IsNullOrEmpty(baseFilter) ? "" : "WHERE " + baseFilter;
            } else {
                var trimmed = whereSql.TrimStart();
                if (trimmed.StartsWith("WHERE", StringComparison.OrdinalIgnoreCase)) {
                    finalWhere = string.IsNullOrEmpty(baseFilter) ? trimmed : trimmed + " AND " + baseFilter;
                } else {
                    finalWhere = string.IsNullOrEmpty(baseFilter) ? "WHERE " + trimmed : "WHERE " + trimmed + " AND " + baseFilter;
                }
            }
            var sql = $"SELECT * FROM Fatura {finalWhere} ORDER BY KayitTarihi DESC";
            return await QueryAsync<Fatura>(sql, null);
        }

        public async Task<IDataResult<IEnumerable<FaturaHareket>>> GetFaturaHareketList(Guid fatGuid) {
            var sql = $"SELECT * FROM FaturaHareket WHERE FatGuid = '{fatGuid}'";
            return await QueryAsync<FaturaHareket>(sql, null);
        }

        public async Task<IDataResult<bool>> SoftDeleteFatura(Guid fatGuid, string kullanici) {
            try {
                var safe = (kullanici ?? "").Replace("'", "''");
                var txList = new List<ExecuteTransactionModel> {
                    // 1) Faturayi soft-delete olarak isaretle
                    new ExecuteTransactionModel($@"UPDATE Fatura
                        SET Silindi = 1,
                            SilenKullanici = '{safe}',
                            SilmeTarihi = GETDATE()
                        WHERE FatGuid = '{fatGuid}'", null),
                    // 2) Iliskili SatisSiparis kaydi varsa durumunu 'Siparis'e geri cevir
                    //    (faturalandi durumundan cikarilir, tekrar faturalanabilir veya islenebilir)
                    new ExecuteTransactionModel($@"UPDATE SatisSiparis
                        SET Durum = 'Siparis',
                            FaturaEden = NULL,
                            FaturaTarihi = NULL,
                            Guncelleyen = '{safe}',
                            GuncellemeTarihi = GETDATE()
                        WHERE Id IN (SELECT KaynakSipGuid FROM Fatura WHERE FatGuid = '{fatGuid}' AND KaynakSipGuid IS NOT NULL)", null)
                };
                return await ExecuteTransactionAync(txList);
            } catch (Exception ex) {
                return new ErrorDataResult<bool>(ex.Message);
            }
        }

        public async Task<IDataResult<bool>> RestoreFatura(Guid fatGuid) {
            try {
                var txList = new List<ExecuteTransactionModel> {
                    // 1) Faturayi geri yukle
                    new ExecuteTransactionModel($@"UPDATE Fatura
                        SET Silindi = 0,
                            SilenKullanici = NULL,
                            SilmeTarihi = NULL
                        WHERE FatGuid = '{fatGuid}'", null),
                    // 2) Iliskili SatisSiparis varsa tekrar 'Faturalandi' yap (audit alanlarini Fatura'dan al)
                    new ExecuteTransactionModel($@"UPDATE s
                        SET s.Durum = 'Faturalandi',
                            s.FaturaEden = f.KayitEden,
                            s.FaturaTarihi = f.KayitTarihi,
                            s.GuncellemeTarihi = GETDATE()
                        FROM SatisSiparis s
                        INNER JOIN Fatura f ON f.KaynakSipGuid = s.Id
                        WHERE f.FatGuid = '{fatGuid}'", null)
                };
                return await ExecuteTransactionAync(txList);
            } catch (Exception ex) {
                return new ErrorDataResult<bool>(ex.Message);
            }
        }
    }
}
