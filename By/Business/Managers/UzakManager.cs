using By.Business.Faturalar;
using By.DataAccess;
using By.Entities.Sysmond;
using Dapper;
using System.Data;


namespace By.Business.Managers {
    public class UzakManager {
     
        IFaturaRaporService _srvFaturaRapor;
        private readonly IMikroSqlConnectionFactory _mikroSqlConnectionFactory;
        public UzakManager(IMikroSqlConnectionFactory mikroSqlConnectionFactory, IFaturaRaporService srvFaturaRapor) {
            _srvFaturaRapor= srvFaturaRapor;
            _mikroSqlConnectionFactory = mikroSqlConnectionFactory;
            }

        public async Task<List<FaturaRapor>> GetFaturaRaporList(string andWhere) {
            using var con = _mikroSqlConnectionFactory.Create();
            if (con.State==ConnectionState.Closed) {
                con.Open();
                }
            var sql = $@"
;WITH HareketBase AS
(
    SELECT
        sh.sth_Guid,
        sh.sth_sip_uid,
        sh.sth_evrakno_seri,
        sh.sth_evrakno_sira,
        sh.sth_tarih,
        sh.sth_cari_kodu,
        sh.sth_belge_no,
        sh.sth_miktar,
        sh.sth_stok_kod,
        sh.sth_tutar,
        sh.sth_aciklama
    FROM STOK_HAREKETLERI sh WITH (NOLOCK)
    WHERE sh.sth_evraktip = 4
      AND sh.sth_tip = 1
     {andWhere}
),
CariTekil AS
(
    SELECT DISTINCT sth_cari_kodu,
        dbo.fn_CarininIsminiBul(0, sth_cari_kodu) AS CariIsim
    FROM HareketBase
),
SipBilgi AS
(
    SELECT
        hb.sth_evrakno_seri,
        hb.sth_evrakno_sira,
        hb.sth_stok_kod,
        STUFF((
            SELECT DISTINCT ', ' +
                CASE WHEN ISNULL(LTRIM(RTRIM(s.sip_evrakno_seri)), '') = ''
                    THEN CAST(ISNULL(s.sip_evrakno_sira, 0) AS VARCHAR(20))
                    ELSE LTRIM(RTRIM(s.sip_evrakno_seri)) + '-' + CAST(ISNULL(s.sip_evrakno_sira, 0) AS VARCHAR(20))
                END
            FROM SIPARISLER s WITH (NOLOCK)
            WHERE s.sip_Guid = hb.sth_sip_uid AND s.sip_Guid IS NOT NULL
            FOR XML PATH(''), TYPE
        ).value('.', 'NVARCHAR(MAX)'), 1, 2, '') AS SiparisNo,
        STUFF((
            SELECT DISTINCT ' | ' + LTRIM(RTRIM(ISNULL(s2.sip_aciklama2, '')))
            FROM SIPARISLER s2 WITH (NOLOCK)
            WHERE s2.sip_Guid = hb.sth_sip_uid
              AND LTRIM(RTRIM(ISNULL(s2.sip_aciklama2, ''))) <> ''
            FOR XML PATH(''), TYPE
        ).value('.', 'NVARCHAR(MAX)'), 1, 3, '') AS SiparisAciklama2
    FROM HareketBase hb
    GROUP BY hb.sth_evrakno_seri, hb.sth_evrakno_sira, hb.sth_stok_kod, hb.sth_sip_uid
),
StokTekil AS
(
    SELECT
        s.sto_kod,
        MAX(s.sto_isim) AS sto_isim,
        MAX(ISNULL(s.sto_birim1_ad, '')) AS sto_birim1_ad,
        MAX(ISNULL(szn.ysn_ismi, ISNULL(s.sto_sezon_kodu, ''))) AS SezonAdi,
        MAX(ISNULL(mdl.[msg_S_0070], ISNULL(s.sto_model_kodu, ''))) AS ModelAdi,
        MAX(ISNULL(ryn.[msg_S_1080], ISNULL(s.sto_reyon_kodu, ''))) AS ReyonAdi,
        MAX(ISNULL(alg.[msg_S_0136], ISNULL(s.sto_altgrup_kod, ''))) AS AltGrupAdi,
        MAX(ISNULL(ang.san_isim, ISNULL(s.sto_anagrup_kod, ''))) AS AnaGrupAdi,
        MAX(ISNULL(urt.urt_ismi, ISNULL(s.sto_uretici_kodu, ''))) AS UreticiAdi,
        MAX(ISNULL(ahm.ahm_ismi, ISNULL(s.sto_hammadde_kodu, ''))) AS AnaHammaddeAdi,
        MAX(ISNULL(ktg.ktg_isim, ISNULL(s.sto_kategori_kodu, ''))) AS KategoriAdi
    FROM STOKLAR s WITH (NOLOCK)
    LEFT JOIN STOK_YILSEZON_TANIMLARI szn WITH (NOLOCK) ON s.sto_sezon_kodu = szn.ysn_kodu
    LEFT JOIN STOK_MODEL_TANIMLARI_CHOOSE_2 mdl ON s.sto_model_kodu = mdl.msg_S_0078
    LEFT JOIN STOK_REYONLARI_CHOOSE_2 ryn ON s.sto_reyon_kodu = ryn.msg_S_0020
    LEFT JOIN STOK_ALT_GRUPLARI_CHOOSE_2 alg ON s.sto_altgrup_kod = alg.msg_S_0135
    LEFT JOIN STOK_ANA_GRUPLARI ang WITH (NOLOCK) ON s.sto_anagrup_kod = ang.san_kod
    LEFT JOIN STOK_URETICILERI urt WITH (NOLOCK) ON s.sto_uretici_kodu = urt.urt_kod
    LEFT JOIN STOK_ANAHAMMADDELERI ahm WITH (NOLOCK) ON s.sto_hammadde_kodu = ahm.ahm_kodu
    LEFT JOIN STOK_KATEGORILERI ktg WITH (NOLOCK) ON s.sto_kategori_kodu = ktg.ktg_kod
    WHERE s.sto_kod IN (SELECT DISTINCT sth_stok_kod FROM HareketBase)
    GROUP BY s.sto_kod
)
SELECT
    hb.sth_Guid AS StokHareketGuid,

    CAST('Taslak' AS NVARCHAR(20)) AS RaporDurumu,
    GETDATE() AS RaporTarihi,
    CAST('' AS NVARCHAR(50)) AS RaporNo,

    hb.sth_tarih AS EvrakTarihi,
    hb.sth_evrakno_seri AS EvrakSeri,
    hb.sth_evrakno_sira AS EvrakSira,
    hb.sth_evrakno_seri + '-' + CAST(hb.sth_evrakno_sira AS VARCHAR(20)) AS EvrakNo,

    CAST('' AS NVARCHAR(50)) AS MusteriIrsaliyeNo,
    CAST('' AS NVARCHAR(50)) AS MusteriUretimTakipNo,

    hb.sth_cari_kodu AS MusteriNo,
    ISNULL(cr.CariIsim, '') AS MusteriAdi,

    ISNULL(sip.SiparisNo, '') AS SiparisNo,
    ISNULL(sip.SiparisAciklama2, '') AS SiparisAciklama2,

    hb.sth_cari_kodu AS CariKodu,
    ISNULL(cr.CariIsim, '') AS CariUnvan,

    hb.sth_evrakno_seri + '-' + CAST(hb.sth_evrakno_sira AS VARCHAR(20)) AS CevikFaturaNo,
    ISNULL(hb.sth_belge_no, '') AS BelgeNo,

    hb.sth_miktar AS Miktar,
    hb.sth_miktar AS SatisMiktari,
    ISNULL(hb.sth_tutar, 0) AS Tutar,
    ISNULL(st.sto_birim1_ad, '') AS Birim1,

    hb.sth_stok_kod AS UrunReferansNo,
    ISNULL(st.sto_isim, '') AS UrunReferansAdi,
    CAST('' AS NVARCHAR(50)) AS PartNo,

    hb.sth_stok_kod AS StokKodu,
    ISNULL(st.sto_isim, '') AS StokIsmi,

    CAST('' AS NVARCHAR(20)) AS LakDurumu,
    CAST('' AS NVARCHAR(50)) AS KaplamaKalinligi,
    CAST('' AS NVARCHAR(100)) AS ProsesAdi,
    CAST('' AS NVARCHAR(100)) AS PasivasyonRengi,
    CAST('' AS NVARCHAR(200)) AS ReferansNormStandart,

    ISNULL(st.SezonAdi, '') AS SezonAdi,
    ISNULL(st.ModelAdi, '') AS ModelAdi,
    ISNULL(st.ReyonAdi, '') AS ReyonAdi,
    ISNULL(st.AltGrupAdi, '') AS AltGrupAdi,
    ISNULL(st.AnaGrupAdi, '') AS AnaGrupAdi,
    ISNULL(st.UreticiAdi, '') AS UreticiAdi,
    ISNULL(st.AnaHammaddeAdi, '') AS AnaHammaddeAdi,
    ISNULL(st.KategoriAdi, '') AS KategoriAdi,

    ISNULL(hb.sth_aciklama, '') AS Aciklama

FROM HareketBase hb
LEFT JOIN StokTekil st ON hb.sth_stok_kod = st.sto_kod
LEFT JOIN CariTekil cr ON hb.sth_cari_kodu = cr.sth_cari_kodu
LEFT JOIN SipBilgi sip ON hb.sth_evrakno_seri = sip.sth_evrakno_seri
    AND hb.sth_evrakno_sira = sip.sth_evrakno_sira
    AND hb.sth_stok_kod = sip.sth_stok_kod

ORDER BY hb.sth_Guid;";
            var result = new List<FaturaRapor>();

            using var cmd = con.CreateCommand();
            cmd.CommandText = sql;
            cmd.CommandType = CommandType.Text;
            cmd.CommandTimeout = 120;

            using var reader = cmd.ExecuteReader();

            while (reader.Read()) {
                var item = new FaturaRapor {
                    StokHareketGuid = GetValue<Guid>(reader, "StokHareketGuid"),
                    RaporDurumu = GetValue<string>(reader, "RaporDurumu"),
                    RaporTarihi = GetValue<DateTime>(reader, "RaporTarihi"),
                    RaporNo = GetValue<string>(reader, "RaporNo"),

                    EvrakTarihi = GetValue<DateTime>(reader, "EvrakTarihi"),
                    EvrakSeri = GetValue<string>(reader, "EvrakSeri"),
                    EvrakSira = GetValue<int>(reader, "EvrakSira"),
                    EvrakNo = GetValue<string>(reader, "EvrakNo"),

                    MusteriIrsaliyeNo = GetValue<string>(reader, "MusteriIrsaliyeNo"),
                    MusteriUretimTakipNo = GetValue<string>(reader, "MusteriUretimTakipNo"),

                    MusteriNo = GetValue<string>(reader, "MusteriNo"),
                    MusteriAdi = GetValue<string>(reader, "MusteriAdi"),

                    SiparisNo = GetValue<string>(reader, "SiparisNo"),
                    SiparisAciklama2 = GetValue<string>(reader, "SiparisAciklama2"),

                    CariKodu = GetValue<string>(reader, "CariKodu"),
                    CariUnvan = GetValue<string>(reader, "CariUnvan"),

                    CevikFaturaNo = GetValue<string>(reader, "CevikFaturaNo"),
                    BelgeNo = GetValue<string>(reader, "BelgeNo"),

                    Miktar = GetValue<decimal>(reader, "Miktar"),
                    SatisMiktari = GetValue<decimal>(reader, "SatisMiktari"),
                    Tutar = GetValue<decimal>(reader, "Tutar"),
                    Birim1 = GetValue<string>(reader, "Birim1"),

                    UrunReferansNo = GetValue<string>(reader, "UrunReferansNo"),
                    UrunReferansAdi = GetValue<string>(reader, "UrunReferansAdi"),
                    PartNo = GetValue<string>(reader, "PartNo"),

                    StokKodu = GetValue<string>(reader, "StokKodu"),
                    StokIsmi = GetValue<string>(reader, "StokIsmi"),

                    LakDurumu = GetValue<string>(reader, "LakDurumu"),
                    KaplamaKalinligi = GetValue<string>(reader, "KaplamaKalinligi"),
                    ProsesAdi = GetValue<string>(reader, "ProsesAdi"),
                    PasivasyonRengi = GetValue<string>(reader, "PasivasyonRengi"),
                    ReferansNormStandart = GetValue<string>(reader, "ReferansNormStandart"),

                    SezonAdi = GetValue<string>(reader, "SezonAdi"),
                    ModelAdi = GetValue<string>(reader, "ModelAdi"),
                    ReyonAdi = GetValue<string>(reader, "ReyonAdi"),
                    AltGrupAdi = GetValue<string>(reader, "AltGrupAdi"),
                    AnaGrupAdi = GetValue<string>(reader, "AnaGrupAdi"),
                    UreticiAdi = GetValue<string>(reader, "UreticiAdi"),
                    AnaHammaddeAdi = GetValue<string>(reader, "AnaHammaddeAdi"),
                    KategoriAdi = GetValue<string>(reader, "KategoriAdi"),

                    Aciklama = GetValue<string>(reader, "Aciklama")
                    };

                result.Add(item);
                }

            return result;

            }

        // ── Mikro Stok Arama (UzakSQL) ───────────────────────────────────────────
        public async Task<List<SysmondStokFiyatGor>> StokAra(string ara, int fiyatListeNo = 1, int limit = 100) {
            using var con = _mikroSqlConnectionFactory.Create();
            if (con.State == ConnectionState.Closed) con.Open();

            string araTrim = ara?.Trim().Replace("'", "''") ?? "";
            string araKosul = string.IsNullOrWhiteSpace(araTrim) ? "" :
                $"AND (sto_kod LIKE '%{araTrim}%' OR sto_isim LIKE '%{araTrim}%')";

            string sql = $@"SELECT TOP {limit}
                sto_kod                                          AS STOK_KODU,
                sto_isim                                         AS STOK_ADI,
                ISNULL(sto_yabanci_isim,'')                      AS STOK_YABANCI_ISIM,
                ISNULL(sto_birim1_ad,'')                         AS STOK_BIRIMI,
                ISNULL((SELECT TOP 1 bar_kodu
                        FROM BARKOD_TANIMLARI WITH(NOLOCK)
                        WHERE bar_stokkodu=sto_kod),'')           AS BARKODU,
                CASE WHEN sto_perakende_vergi=4 THEN 18
                     WHEN sto_perakende_vergi=3 THEN 8
                     WHEN sto_perakende_vergi=2 THEN 1
                     ELSE 0 END                                   AS KDV,
                ISNULL((SELECT TOP 1 sfiyat_fiyati
                        FROM STOK_SATIS_FIYAT_LISTELERI WITH(NOLOCK)
                        WHERE sfiyat_stokkod=sto_kod
                          AND sfiyat_listesirano={fiyatListeNo}),0) AS FIYAT
            FROM STOKLAR WITH(NOLOCK)
            WHERE sto_pasif_fl=0
            {araKosul}
            ORDER BY sto_isim";

            var result = new List<SysmondStokFiyatGor>();
            using var cmd = con.CreateCommand();
            cmd.CommandText = sql;
            cmd.CommandType = CommandType.Text;
            using var reader = cmd.ExecuteReader();
            while (reader.Read()) {
                result.Add(new SysmondStokFiyatGor {
                    STOK_KODU         = reader["STOK_KODU"]?.ToString(),
                    STOK_ADI          = reader["STOK_ADI"]?.ToString(),
                    STOK_YABANCI_ISIM = reader["STOK_YABANCI_ISIM"]?.ToString(),
                    STOK_BIRIMI       = reader["STOK_BIRIMI"]?.ToString(),
                    BARKODU           = reader["BARKODU"]?.ToString(),
                    KDV               = GetValue<double>(reader, "KDV"),
                    FIYAT             = GetValue<double>(reader, "FIYAT")
                    });
                }
            return result;
            }

        public async Task<SysmondStokFiyatGor?> StokBarkodBul(string barkod, int fiyatListeNo = 1) {
            using var con = _mikroSqlConnectionFactory.Create();
            if (con.State == ConnectionState.Closed) con.Open();

            string b = barkod.Trim().Replace("'", "''");
            string sql = $@"SELECT TOP 1
                sto_kod                                          AS STOK_KODU,
                sto_isim                                         AS STOK_ADI,
                ISNULL(sto_yabanci_isim,'')                      AS STOK_YABANCI_ISIM,
                ISNULL(sto_birim1_ad,'')                         AS STOK_BIRIMI,
                '{b}'                                            AS BARKODU,
                CASE WHEN sto_perakende_vergi=4 THEN 18
                     WHEN sto_perakende_vergi=3 THEN 8
                     WHEN sto_perakende_vergi=2 THEN 1
                     ELSE 0 END                                   AS KDV,
                ISNULL((SELECT TOP 1 sfiyat_fiyati
                        FROM STOK_SATIS_FIYAT_LISTELERI WITH(NOLOCK)
                        WHERE sfiyat_stokkod=sto_kod
                          AND sfiyat_listesirano={fiyatListeNo}),0) AS FIYAT
            FROM STOKLAR WITH(NOLOCK)
            INNER JOIN BARKOD_TANIMLARI WITH(NOLOCK)
                ON bar_stokkodu=sto_kod AND bar_kodu='{b}'
            WHERE sto_pasif_fl=0";

            using var cmd = con.CreateCommand();
            cmd.CommandText = sql;
            cmd.CommandType = CommandType.Text;
            using var reader = cmd.ExecuteReader();
            if (!reader.Read()) return null;
            return new SysmondStokFiyatGor {
                STOK_KODU         = reader["STOK_KODU"]?.ToString(),
                STOK_ADI          = reader["STOK_ADI"]?.ToString(),
                STOK_YABANCI_ISIM = reader["STOK_YABANCI_ISIM"]?.ToString(),
                STOK_BIRIMI       = reader["STOK_BIRIMI"]?.ToString(),
                BARKODU           = reader["BARKODU"]?.ToString(),
                KDV               = GetValue<double>(reader, "KDV"),
                FIYAT             = GetValue<double>(reader, "FIYAT")
                };
            }

        private static T GetValue<T>(IDataRecord reader, string columnName) {
            var ordinal = reader.GetOrdinal(columnName);

            if (reader.IsDBNull(ordinal)) {
                if (default(T) == null)
                    return default!;
                return (T)Convert.ChangeType(default(T), typeof(T));
                }

            var value = reader.GetValue(ordinal);

            if (typeof(T) == typeof(Guid))
                return (T)(object)(value is Guid g ? g : Guid.Parse(value.ToString()!));

            if (typeof(T).IsEnum)
                return (T)Enum.ToObject(typeof(T), value);

            return (T)Convert.ChangeType(value, Nullable.GetUnderlyingType(typeof(T)) ?? typeof(T));
            }
        }
    }
