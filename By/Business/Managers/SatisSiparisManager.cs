using By.Business.ApiService;
using By.Business.CamSiparis;
using By.DataAccess;
using By.Entities.CamSiparis;
using By.QueryBuilder.Data;
using By.QueryBuilder.Models;
using By.QueryBuilder.Result;
using System.Data;
using System.Globalization;

namespace By.Business.Managers {
    public class SatisSiparisManager {
        private readonly ISatisSiparisService _srvSiparis;
        private readonly ISatisSiparisHareketService _srvHareket;
        private readonly IYazdirmaDizayniService _srvDizayn;
        private readonly IMikroSqlConnectionFactory _mikroSqlConn;
        private readonly ApiGenelService _apiGenel;
        private readonly string _siparisEvrakSeri;

        public SatisSiparisManager(
            ISatisSiparisService srvSiparis,
            ISatisSiparisHareketService srvHareket,
            IYazdirmaDizayniService srvDizayn,
            IMikroSqlConnectionFactory mikroSqlConn,
            ApiGenelService apiGenel,
            string siparisEvrakSeri = "S") {
            _srvSiparis = srvSiparis;
            _srvHareket = srvHareket;
            _srvDizayn = srvDizayn;
            _mikroSqlConn = mikroSqlConn;
            _apiGenel = apiGenel;
            _siparisEvrakSeri = siparisEvrakSeri;
        }

        // ── Yazdırma Dizayn CRUD ───────────────────────────────────────────────
        public async Task<IDataResult<IEnumerable<YazdirmaDizayni>>> GetDizaynList(bool sadeceAktif = true) {
            return await _srvDizayn.GetListByWhere(sadeceAktif ? "WHERE Aktif=1" : "");
        }

        public async Task<IDataResult<YazdirmaDizayni>> GetDizayn(Guid id) {
            return await _srvDizayn.GetById(id);
        }

        public async Task<IDataResult<bool>> SaveDizayn(YazdirmaDizayni mdl, string kullanici) {
            try {
                if (mdl.Id == Guid.Empty) {
                    mdl.Id = ByGuid.NewGuid();
                    mdl.KayitEden = kullanici;
                    mdl.KayitTarihi = DateTime.Now;
                } else {
                    mdl.Guncelleyen = kullanici;
                    mdl.GuncellemeTarihi = DateTime.Now;
                }

                List<ExecuteTransactionModel> txList = new();

                // DizaynJson kolonu eski kurulumlarda kucuk olabilir (logo base64 + tum ayarlar buyuk).
                // Kayit oncesi MAX'e genislet (idempotent — sadece -1 disinda ise calisir).
                // DEFAULT constraint varsa ALTER engellendiginden once dusurulur.
                txList.Add(new ExecuteTransactionModel(
                    @"IF EXISTS (
                        SELECT 1 FROM sys.columns
                        WHERE object_id = OBJECT_ID('YazdirmaDizayni')
                          AND name = 'DizaynJson'
                          AND max_length <> -1
                      )
                      BEGIN
                        DECLARE @cn SYSNAME;
                        SELECT @cn = dc.name
                        FROM sys.default_constraints dc
                        JOIN sys.columns c ON c.object_id = dc.parent_object_id AND c.column_id = dc.parent_column_id
                        WHERE dc.parent_object_id = OBJECT_ID('YazdirmaDizayni') AND c.name = 'DizaynJson';
                        IF @cn IS NOT NULL
                            EXEC('ALTER TABLE YazdirmaDizayni DROP CONSTRAINT [' + @cn + ']');
                        ALTER TABLE YazdirmaDizayni ALTER COLUMN DizaynJson NVARCHAR(MAX) NULL;
                      END", null));

                // Tek varsayilan kalmasi icin: yeni kayit varsayilan ise digerlerini kapat
                if (mdl.VarsayilanMi) {
                    txList.Add(new ExecuteTransactionModel(
                        $"UPDATE YazdirmaDizayni SET VarsayilanMi=0 WHERE DizaynTipi='{mdl.DizaynTipi.Replace("'", "''")}' AND Id <> '{mdl.Id}'", null));
                }
                txList.Add(new ExecuteTransactionModel(_srvDizayn.GetInsertOrUpdateSqlWithId(""), mdl));
                return await _srvDizayn.ExecuteTransactionAync(txList);
            } catch (Exception ex) {
                return new ErrorDataResult<bool>(ex.Message);
            }
        }

        public async Task<IDataResult<bool>> SilDizayn(Guid id) {
            try {
                List<ExecuteTransactionModel> txList = new();
                txList.Add(new ExecuteTransactionModel(_srvDizayn.GetDeleteSql($" WHERE Id='{id}' "), null));
                return await _srvDizayn.ExecuteTransactionAync(txList);
            } catch (Exception ex) {
                return new ErrorDataResult<bool>(ex.Message);
            }
        }

        // ── Sipariş Listesi ─────────────────────────────────────────────────────
        public async Task<IDataResult<IEnumerable<SatisSiparis>>> GetSiparisList(string andWhere = "", bool silinenleriDahilEt = false) {
            return await _srvSiparis.GetListByWhere(andWhere, silinenleriDahilEt);
        }

        public async Task<IDataResult<IEnumerable<SatisSiparisHareket>>> GetHareketList(Guid sipId) {
            return await _srvHareket.GetBySipId(sipId);
        }

        // ── Kaydet: Local DB + Mikro SIPARISLER ─────────────────────────────────
        public async Task<IDataResult<bool>> SaveSiparis(SatisSiparis mdl, List<SatisSiparisHareket> hareket) {
            try {
                // Yüksekliğe göre sırala (büyükten küçüğe)
                hareket = hareket.OrderByDescending(h => h.Boy).ToList();
                for (int i = 0; i < hareket.Count; i++) {
                    hareket[i].SatirNo = i + 1;
                    hareket[i].HesapYap();
                }

                // Header toplamlarını güncelle
                mdl.ToplamAdet = hareket.Sum(h => h.Adet);
                mdl.ToplamAlan = Math.Round(hareket.Sum(h => h.ToplamAlan), 3);
                mdl.AraToplam = Math.Round(hareket.Sum(h => h.Tutar), 2);
                mdl.ToplamKdv = Math.Round(hareket.Sum(h => h.KdvTutar), 2);
                mdl.GenelToplam = Math.Round(hareket.Sum(h => h.NetTutar), 2);

                if (mdl.Id == Guid.Empty) mdl.Id = ByGuid.NewGuid();

                foreach (var h in hareket) {
                    if (h.Id == Guid.Empty) h.Id = ByGuid.NewGuid();
                    h.SipId = mdl.Id;
                }

                List<ExecuteTransactionModel> txList = new();
                txList.Add(new ExecuteTransactionModel(_srvSiparis.GetInsertOrUpdateSqlWithId(""), mdl));
                txList.Add(new ExecuteTransactionModel(_srvHareket.GetDeleteSql($" WHERE SipId='{mdl.Id}' "), null));
                txList.Add(new ExecuteTransactionModel(_srvHareket.GetInsertOrUpdateSqlWithId(""), hareket));

                // Plasiyer aktarim tablolarina (Siparis / SiparisHareket) da yansit.
                // PlasiyerWebConnect bu tablolari okur: Ent=0 AND Taslak=0 olanlar Mikro'ya aktarilir.
                bool taslakMi = !string.Equals(mdl.Durum, "Siparis", StringComparison.OrdinalIgnoreCase);
                txList.Add(new ExecuteTransactionModel(BuildPlasiyerSiparisSql(mdl, hareket, taslakMi), null));

                var rs = await _srvSiparis.ExecuteTransactionAync(txList);
                if (!rs.Success) return rs;

                return new SuccessDataResult<bool>(true, "Kaydedildi.");
            } catch (Exception ex) {
                return new ErrorDataResult<bool>(ex.Message);
            }
        }

        // ── Plasiyer Siparis / SiparisHareket'e yansit (PlasiyerWebConnect aktarimi icin) ──
        private static string BuildPlasiyerSiparisSql(SatisSiparis mdl, List<SatisSiparisHareket> hareket, bool taslakMi) {
            static string Sql(string? s) => (s ?? "").Replace("'", "''");
            static string Dec(double d) => d.ToString(CultureInfo.InvariantCulture);

            int evrakNo = 0;
            var match = System.Text.RegularExpressions.Regex.Match(mdl.SipNo ?? "", @"\d+");
            if (match.Success) int.TryParse(match.Value, out evrakNo);

            string teslimSql = mdl.TeslimTarihi.HasValue
                ? $"'{mdl.TeslimTarihi:yyyy-MM-dd HH:mm:ss}'"
                : "NULL";

            int taslakBit = taslakMi ? 1 : 0;
            string sipId = mdl.Id.ToString();

            var sb = new System.Text.StringBuilder();
            // Eger sipariş zaten Mikro'ya aktarilmissa (Ent=1) tablolara dokunma.
            sb.AppendLine($@"IF NOT EXISTS (SELECT 1 FROM Siparis WHERE SipGuid='{sipId}' AND COALESCE(Ent,0)=1)
BEGIN
    DELETE FROM SiparisHareket WHERE SipGuid='{sipId}';
    DELETE FROM Siparis WHERE SipGuid='{sipId}';

    INSERT INTO Siparis (SipGuid, Taslak, CariKodu, CariUnvan, Tarih, TeslimTarihi,
        ProjeKodu, ProjeAdi, SomKodu, SomAdi, DepoKodu, DepoAdi,
        BrutToplam, IskontoToplam, AraToplam, KdvToplam, GenelToplam,
        Aciklama1, Aciklama2, PerKodu, SevkKodu, Ent, EntCode, EvrakNo, SipTuru, BelgeNo)
    VALUES ('{sipId}', {taslakBit},
        '{Sql(mdl.CariKodu)}', '{Sql(mdl.CariUnvan)}',
        '{mdl.Tarih:yyyy-MM-dd HH:mm:ss}', {teslimSql},
        '', '', '', '', '', '',
        {Dec(mdl.AraToplam)}, 0, {Dec(mdl.AraToplam)}, {Dec(mdl.ToplamKdv)}, {Dec(mdl.GenelToplam)},
        '{Sql(mdl.Aciklama)}', '', '', '',
        0, '', {evrakNo}, 'TOP', '{Sql(mdl.BelgeNo)}');");

            foreach (var h in hareket) {
                sb.AppendLine($@"    INSERT INTO SiparisHareket (SipHrGuid, SipGuid, StokKodu, StokAdi, StokBirim, BirimPntr,
        Miktar, Fiyat, BrutTutar, Iskonto1, Iskonto2, Iskonto3, AraTutar, Kdv, Tutar,
        Doviz, Aciklama1, Aciklama2, ProjeKodu, ProjeAdi, SomKodu, SomAdi, KdvDahilmi, KdvTutar,
        En, Boy, Pozisyon, Adet, EkUcret)
    VALUES ('{h.Id}', '{sipId}',
        '{Sql(h.StokKodu)}', '{Sql(h.StokAdi)}', 'm²', 1,
        {Dec(h.ToplamAlan)}, {Dec(h.Fiyat)}, {Dec(h.Tutar)},
        0, 0, 0, {Dec(h.Tutar)}, {Dec(h.Kdv)}, {Dec(h.NetTutar)},
        'TL', '{Sql(h.Aciklama)}', '', '', '', '', '',
        0, {Dec(h.KdvTutar)},
        {Dec(h.En)}, {Dec(h.Boy)}, {h.Pozisyon}, {h.Adet}, {Dec(h.EkUcret)});");
            }
            sb.AppendLine("END");
            return sb.ToString();
        }

        // ── Mikro SIPARISLER INSERT (UzakSql) ───────────────────────────────────
        private async Task<IDataResult<bool>> SiparisMikroKaydet(SatisSiparis mdl, List<SatisSiparisHareket> hareket) {
            try {
                using var con = _mikroSqlConn.Create();
                if (con.State == ConnectionState.Closed) con.Open();

                // Sonraki evrak sırasını al
                int evrakSira;
                using (var sCmd = con.CreateCommand()) {
                    sCmd.CommandText = $@"SELECT ISNULL(MAX(sip_evrakno_sira),0)+1
                                          FROM SIPARISLER WITH(NOLOCK)
                                          WHERE sip_evrakno_seri='{_siparisEvrakSeri}'
                                          AND sip_tip=1 AND sip_evraktip=5 AND sip_iptal=0";
                    var scResult = sCmd.ExecuteScalar();
                    evrakSira = scResult == null || scResult == DBNull.Value ? 1 : Convert.ToInt32(scResult);
                }

                static string Sql(string? s) => s?.Replace("'", "''") ?? "";
                static string Dec(double d) => d.ToString(CultureInfo.InvariantCulture);

                int satirNo = 0;
                foreach (var h in hareket) {
                    satirNo++;
                    var teslimTarih = mdl.TeslimTarihi ?? mdl.Tarih.AddDays(1);
                    using var cmd = con.CreateCommand();
                    cmd.CommandText = $@"INSERT INTO SIPARISLER (
                        sip_Guid,sip_DBCno,sip_SpecRECno,sip_iptal,sip_fileid,
                        sip_hidden,sip_kilitli,sip_degisti,sip_CheckSum,
                        sip_create_user,sip_create_date,sip_lastup_user,sip_lastup_date,
                        sip_special1,sip_special2,sip_special3,
                        sip_firmano,sip_subeno,
                        sip_tarih,sip_teslim_tarih,
                        sip_tip,sip_evraktip,
                        sip_evrakno_seri,sip_evrakno_sira,sip_satirno,
                        sip_belge_no,sip_belge_tarihi,
                        sip_musteri_kod,sip_stok_kod,
                        sip_birim_pntr,sip_b_fiyat,
                        sip_miktar,sip_tutar,sip_vergi_pntr,sip_vergi,
                        sip_doviz_cinsi,sip_doviz_kuru,sip_alt_doviz_kuru,
                        sip_stok_doviz_cinsi,sip_stok_doviz_kuru,
                        sip_kapat_fl,sip_aciklama,sip_aciklama2,
                        sip_iskonto1,sip_iskonto2,sip_iskonto3,
                        sip_iskonto4,sip_iskonto5,sip_iskonto6
                    ) VALUES (
                        NEWID(),0,0,0,20,
                        0,0,0,0,
                        99,GETDATE(),99,GETDATE(),
                        '','','AKT',
                        1,1,
                        '{mdl.Tarih:yyyy-MM-dd}','{teslimTarih:yyyy-MM-dd}',
                        1,5,
                        '{Sql(_siparisEvrakSeri)}',{evrakSira},{satirNo},
                        '','{mdl.Tarih:yyyy-MM-dd}',
                        '{Sql(mdl.CariKodu)}','{Sql(h.StokKodu)}',
                        1,{Dec(h.Fiyat)},
                        {Dec(h.ToplamAlan)},{Dec(h.Tutar)},1,{Dec(h.KdvTutar)},
                        0,1,1,0,1,
                        0,'{Sql(h.Aciklama)}','',
                        0,0,0,0,0,0)";
                    cmd.ExecuteNonQuery();
                }

                // Evrak bilgisini local DB'ye yaz
                mdl.MikroEvrakSeri = _siparisEvrakSeri;
                mdl.MikroEvrakSira = evrakSira;
                List<ExecuteTransactionModel> upd = new();
                upd.Add(new ExecuteTransactionModel(
                    $"UPDATE SatisSiparis SET MikroEvrakSeri='{_siparisEvrakSeri}', MikroEvrakSira={evrakSira} WHERE Id='{mdl.Id}'", null));
                await _srvSiparis.ExecuteTransactionAync(upd);

                return await Task.FromResult(new SuccessDataResult<bool>(true));
            } catch (Exception ex) {
                return new ErrorDataResult<bool>(ex.Message);
            }
        }

        // ── Faturaya Çevir: Site Plasiyer.Fatura tablosuna yaz (V17 aktarimi yapacak) ──
        public async Task<IDataResult<string>> FaturayaCevir(Guid sipId, string kullanici = "", string faturaEvrakSeri = "") {
            try {
                var sipRs = await _srvSiparis.GetById(sipId);
                if (!sipRs.Success) return new ErrorDataResult<string>(sipRs.Message);
                var mdl = sipRs.Data;

                var hrRs = await _srvHareket.GetBySipId(sipId);
                if (!hrRs.Success || hrRs.Data == null)
                    return new ErrorDataResult<string>("Sipariş kalemler bulunamadı.");

                var hareket = hrRs.Data.ToList();

                // SipNo "SIP-00001" -> FaturaNo "FAT-00001"
                string faturaNo = (mdl.SipNo ?? "").Replace("SIP-", "FAT-");
                if (string.IsNullOrEmpty(faturaNo)) faturaNo = "FAT-" + DateTime.Now.ToString("yyyyMMddHHmm");

                Guid fatGuid = Guid.NewGuid();

                static string Sql(string? s) => (s ?? "").Replace("'", "''");
                static string Dec(double d) => d.ToString(CultureInfo.InvariantCulture);

                List<ExecuteTransactionModel> txList = new();

                // Eger ayni siparis icin Ent=0 fatura varsa eski kaydi sil (yeniden olusturma)
                txList.Add(new ExecuteTransactionModel(
                    $@"DELETE FROM FaturaHareket WHERE FatGuid IN (SELECT FatGuid FROM Fatura WHERE KaynakSipGuid='{sipId}' AND COALESCE(Ent,0)=0);
                       DELETE FROM Fatura WHERE KaynakSipGuid='{sipId}' AND COALESCE(Ent,0)=0;", null));

                // Fatura basligi — Ent=0 (aktarima hazir), Silindi=0 (aktif).
                // Tekrar faturalastirmada yeni kayit her zaman aktif olusur; aktarim
                // programi (PlasiyerWebConnect) Ent=0 AND Silindi=0 olanlari Mikro'ya yansitir.
                txList.Add(new ExecuteTransactionModel($@"
INSERT INTO Fatura (FatGuid, FaturaNo, EvrakSeri, EvrakSira, CariKodu, CariUnvan, Tarih,
    BelgeNo, ProjeKodu, SomKodu, DepoKodu, PerKodu,
    BrutToplam, IskontoToplam, AraToplam, KdvToplam, GenelToplam,
    Aciklama1, Aciklama2, KaynakSipGuid, KaynakSipNo, Ent, EntCode,
    FaturaTuru, KdvDahilmi, KayitEden, KayitTarihi, Silindi, SilenKullanici, SilmeTarihi)
VALUES ('{fatGuid}', '{Sql(faturaNo)}', '{Sql(faturaEvrakSeri)}', 0,
    '{Sql(mdl.CariKodu)}', '{Sql(mdl.CariUnvan)}', '{mdl.Tarih:yyyy-MM-dd HH:mm:ss}',
    '{Sql(mdl.SipNo)}', '', '', '', '',
    {Dec(mdl.AraToplam)}, 0, {Dec(mdl.AraToplam)}, {Dec(mdl.ToplamKdv)}, {Dec(mdl.GenelToplam)},
    '{Sql(mdl.Aciklama)}', '', '{sipId}', '{Sql(mdl.SipNo)}', 0, '',
    'Satis', 0, '{Sql(kullanici)}', GETDATE(), 0, NULL, NULL);", null));

                // Hareketler
                foreach (var h in hareket) {
                    txList.Add(new ExecuteTransactionModel($@"
INSERT INTO FaturaHareket (FatHrGuid, FatGuid, StokKodu, StokAdi, StokBirim, BirimPntr,
    Miktar, Fiyat, BrutTutar, Iskonto1, Iskonto2, Iskonto3, AraTutar, Kdv, KdvTutar, Tutar,
    Doviz, Aciklama1, Aciklama2, ProjeKodu, SomKodu, KdvDahilmi, EkUcret)
VALUES ('{Guid.NewGuid()}', '{fatGuid}',
    '{Sql(h.StokKodu)}', '{Sql(h.StokAdi)}', 'm²', 1,
    {Dec(h.ToplamAlan)}, {Dec(h.Fiyat)}, {Dec(h.Tutar)},
    0, 0, 0, {Dec(h.Tutar)}, {Dec(h.Kdv)}, {Dec(h.KdvTutar)}, {Dec(h.NetTutar)},
    'TL', '{Sql(h.Aciklama)}', '', '', '', 0, {Dec(h.EkUcret)});", null));
                }

                // SatisSiparis durumunu Faturalandi yap
                txList.Add(new ExecuteTransactionModel(
                    $@"UPDATE SatisSiparis SET Durum='Faturalandi',
                       FaturaEden='{Sql(kullanici)}', FaturaTarihi=GETDATE(),
                       GuncellemeTarihi=GETDATE(), Guncelleyen='{Sql(kullanici)}'
                       WHERE Id='{sipId}'", null));

                var rs = await _srvSiparis.ExecuteTransactionAync(txList);
                if (!rs.Success) return new ErrorDataResult<string>(rs.Message);

                return new SuccessDataResult<string>(faturaNo, $"Fatura '{faturaNo}' oluşturuldu, aktarım programı Mikro'ya yansıtacak.");
            } catch (Exception ex) {
                return new ErrorDataResult<string>(ex.Message);
            }
        }

        // ── Durum güncelle ────────────────────────────────────────────────────────
        public async Task<IDataResult<bool>> DurumGuncelle(Guid sipId, string yeniDurum, string kullanici) {
            try {
                List<ExecuteTransactionModel> upd = new();
                upd.Add(new ExecuteTransactionModel(
                    $"UPDATE SatisSiparis SET Durum='{yeniDurum}', Guncelleyen='{kullanici}', GuncellemeTarihi=GETDATE() WHERE Id='{sipId}'", null));
                return await _srvSiparis.ExecuteTransactionAync(upd);
            } catch (Exception ex) {
                return new ErrorDataResult<bool>(ex.Message);
            }
        }

        // ── Sipariş soft delete (fiziksel silme yapilmaz) ──────────────────────
        public async Task<IDataResult<bool>> SiparisSil(Guid sipId, string kullanici = "") {
            try {
                var safe = (kullanici ?? "").Replace("'", "''");
                List<ExecuteTransactionModel> txList = new();
                txList.Add(new ExecuteTransactionModel(
                    $@"UPDATE SatisSiparis
                       SET Silindi=1,
                           SilenKullanici='{safe}',
                           SilmeTarihi=GETDATE(),
                           Guncelleyen='{safe}',
                           GuncellemeTarihi=GETDATE()
                       WHERE Id='{sipId}'", null));
                return await _srvSiparis.ExecuteTransactionAync(txList);
            } catch (Exception ex) {
                return new ErrorDataResult<bool>(ex.Message);
            }
        }

        // ── Silinen siparişi geri yükle ────────────────────────────────────────
        public async Task<IDataResult<bool>> SiparisGeriYukle(Guid sipId, string kullanici = "") {
            try {
                var safe = (kullanici ?? "").Replace("'", "''");
                List<ExecuteTransactionModel> txList = new();
                txList.Add(new ExecuteTransactionModel(
                    $@"UPDATE SatisSiparis
                       SET Silindi=0,
                           SilenKullanici=NULL,
                           SilmeTarihi=NULL,
                           Guncelleyen='{safe}',
                           GuncellemeTarihi=GETDATE()
                       WHERE Id='{sipId}'", null));
                return await _srvSiparis.ExecuteTransactionAync(txList);
            } catch (Exception ex) {
                return new ErrorDataResult<bool>(ex.Message);
            }
        }

        // ── Sonraki SipNo üret ────────────────────────────────────────────────────
        public async Task<string> YeniSipNo() {
            try {
                var rs = await _srvSiparis.GetListByWhere("WHERE SipNo LIKE 'SIP-%'");
                if (!rs.Success || rs.Data == null) return "SIP-00001";
                int max = rs.Data
                    .Select(s => {
                        if (int.TryParse(s.SipNo.Replace("SIP-", ""), out int n)) return n;
                        return 0;
                    })
                    .DefaultIfEmpty(0).Max();
                return $"SIP-{(max + 1):D5}";
            } catch {
                return $"SIP-{DateTime.Now:yyyyMMddHHmm}";
            }
        }
    }
}
