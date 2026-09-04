using By.Entities.Ayarlar;
using By.Entities.CamSiparis;
using By.Entities.Etiketler;
using By.Entities.Fatura;
using By.Entities.FaturaEslestirme;
using By.Entities.Geneller;
using By.Entities.Kullanicilar;
using By.Entities.Personeller;
using By.Entities.Plasiyer;
using By.QueryBuilder.Data;
using By.QueryBuilder.Data.Creates;
using By.QueryBuilder.Result;
using Microsoft.Data.SqlClient;

namespace By.DataAccess;
public class DatabaseOlustur {
    DatabaseCreate dbCreate;
    TableCreate tableCreate;
    public string ConStr { get; set; }

    public DatabaseOlustur(string constr) {
        ConStr = constr;
        dbCreate = new DatabaseCreate(DatabaseTuru.MsSql, constr);
        tableCreate = new TableCreate(DatabaseTuru.MsSql, constr); 
    }
    public IDataResult<string> CreateDb(string dbName) {
        var rs = dbCreate.DatabaseOlustur(dbName);
        if (!rs.Success || !string.IsNullOrEmpty(rs.Message)) {
            return new ErrorDataResult<string>(rs.Message);
        }
        return new SuccessDataResult<string>("Ok");
    }
    public IDataResult<string> CreateTable() {
        var rs = tableCreate.CreateTable<Ayar>();
        if (!rs.Success || !string.IsNullOrEmpty(rs.Message)) {
            return new ErrorDataResult<string>(rs.Message);
        }
        rs = tableCreate.CreateTable<Kullanici>();
        if (!rs.Success || !string.IsNullOrEmpty(rs.Message)) {
            return new ErrorDataResult<string>(rs.Message);
        }
        rs = tableCreate.CreateTable<KullaniciIzin>();
        if (!rs.Success || !string.IsNullOrEmpty(rs.Message)) {
            return new ErrorDataResult<string>(rs.Message);
        }

        rs = tableCreate.CreateTable<YetkiAdi>();
        if (!rs.Success || !string.IsNullOrEmpty(rs.Message)) {
            return new ErrorDataResult<string>(rs.Message);
        }

        //rs = tableCreate.CreateTable<MailAyar>();
        //if (!rs.Success || !string.IsNullOrEmpty(rs.Message)) {
        //    return new ErrorDataResult<string>(rs.Message);
        //}
        //rs = tableCreate.CreateTable<SmsAyar>();
        //if (!rs.Success || !string.IsNullOrEmpty(rs.Message)) {
        //    return new ErrorDataResult<string>(rs.Message);
        //} 
        rs = tableCreate.CreateTable<Sube>();
        if (!rs.Success || !string.IsNullOrEmpty(rs.Message)) {
            return new ErrorDataResult<string>(rs.Message);
        }
 
         
        rs = tableCreate.CreateTable<Personel>();
        if (!rs.Success || !string.IsNullOrEmpty(rs.Message)) {
            return new ErrorDataResult<string>(rs.Message);
        }
        

   //     rs = tableCreate.CreateTable<Etiket>();
   //     if (!rs.Success || !string.IsNullOrEmpty(rs.Message)) {
   //         return new ErrorDataResult<string>(rs.Message);
   //     }
        
   //rs = tableCreate.CreateTable<EtiketHareket>();
   //     if (!rs.Success || !string.IsNullOrEmpty(rs.Message)) {
   //         return new ErrorDataResult<string>(rs.Message);
   //     }


        //rs = tableCreate.CreateTable<Fatura>();
        //if (!rs.Success || !string.IsNullOrEmpty(rs.Message)) {
        //    return new ErrorDataResult<string>(rs.Message);
        //    }

        //rs = tableCreate.CreateTable<FaturaHareket>();
        //if (!rs.Success || !string.IsNullOrEmpty(rs.Message)) {
        //    return new ErrorDataResult<string>(rs.Message);
        //    }

        rs = tableCreate.CreateTable<FaturaRapor>();
        if (!rs.Success || !string.IsNullOrEmpty(rs.Message)) {
            return new ErrorDataResult<string>(rs.Message);
            }

        rs = tableCreate.CreateTable<SatisSiparis>();
        if (!rs.Success || !string.IsNullOrEmpty(rs.Message)) {
            return new ErrorDataResult<string>(rs.Message);
            }

        // Yeni kolonları mevcut tabloya ekle (yoksa)
        var alterSqls = new[] {
            "IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('SatisSiparis') AND name='FaturaEden') ALTER TABLE SatisSiparis ADD FaturaEden NVARCHAR(200) NULL",
            "IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('SatisSiparis') AND name='FaturaTarihi') ALTER TABLE SatisSiparis ADD FaturaTarihi DATETIME NULL",
            "IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('SatisSiparis') AND name='BelgeNo') ALTER TABLE SatisSiparis ADD BelgeNo NVARCHAR(100) NULL",
            "IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('SatisSiparis') AND name='Silindi') ALTER TABLE SatisSiparis ADD Silindi BIT NOT NULL DEFAULT 0 WITH VALUES",
            "IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('SatisSiparis') AND name='SilenKullanici') ALTER TABLE SatisSiparis ADD SilenKullanici NVARCHAR(100) NULL",
            "IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('SatisSiparis') AND name='SilmeTarihi') ALTER TABLE SatisSiparis ADD SilmeTarihi DATETIME NULL",
            // Kolon eski sekilde NULL kalmis olabilir -> 0'a cek (Silindi kolonu yukarida eklendi)
            "UPDATE SatisSiparis SET Silindi=0 WHERE Silindi IS NULL",
            // Silindi=1 ama SilmeTarihi NULL (gercek soft-delete metodundan gecmemis) -> 0'a cek
            // Gercek silinen kayitlar SilmeTarihi'ne sahiptir, onlara dokunmayiz.
            "UPDATE SatisSiparis SET Silindi=0, SilenKullanici=NULL WHERE Silindi=1 AND SilmeTarihi IS NULL"
        };
        foreach (var sql in alterSqls) {
            var rsAlter = tableCreate.Query<string>(sql, null);
            if (!rsAlter.Success || !string.IsNullOrEmpty(rsAlter.Message))
                return new ErrorDataResult<string>(rsAlter.Message);
        }

        rs = tableCreate.CreateTable<SatisSiparisHareket>();
        if (!rs.Success || !string.IsNullOrEmpty(rs.Message)) {
            return new ErrorDataResult<string>(rs.Message);
            }

        // === YazdirmaDizayni tablosu ===
        // QueryBuilder.CreateTable<T> bu entity icin truncate hatasi veriyor (kolon tipini
        // hesaplarken yanlis defaultlar uretiyor). Tabloyu/kolonlari tamamen kendimiz yonetiyoruz.
        var dizaynMsg = EnsureYazdirmaDizayniTable();
        if (!string.IsNullOrEmpty(dizaynMsg))
            return new ErrorDataResult<string>("YazdirmaDizayni migration: " + dizaynMsg);

        // === Tek seferlik reset: SatisSiparis.Silindi sutunu mevcut kayitlarda yanlis isaretlenmis
        // olabilir (ALTER TABLE ADD ile DEFAULT 0 mevcut satirlara uygulanmamis durumda).
        // Ayar tablosuna 'Migration / SatisSiparis_Silindi_Reset_v1' flag'i koyarak SADECE BIR KEZ calistir.
        var resetMsg = ResetSatisSiparisSilindiOnce();
        if (!string.IsNullOrEmpty(resetMsg))
            return new ErrorDataResult<string>("SatisSiparis Silindi reset: " + resetMsg);

        // === Plasiyer (Mikro <-> Site) entegrasyon tablolari ===
        // CariHesap, Stok, Depo: Mikro -> Site yonu (PlasiyerWebConnect dolduracak)
        // Siparis, SiparisHareket: Site -> Mikro yonu (CamciProje dolduracak, PlasiyerWebConnect okuyacak)

        rs = tableCreate.CreateTable<Cari>();
        if (!rs.Success || !string.IsNullOrEmpty(rs.Message)) {
            return new ErrorDataResult<string>(rs.Message);
        }

        // Mevcut CariHesap tablosuna eksik kolonları ekle (geriye dönük uyum + Site→Mikro aktarim takibi)
        var cariAlterSqls = new[] {
            "IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('CariHesap') AND name='DovizCinsi') ALTER TABLE CariHesap ADD DovizCinsi INT NOT NULL DEFAULT 0",
            "IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('CariHesap') AND name='Ent') ALTER TABLE CariHesap ADD Ent SMALLINT NOT NULL DEFAULT 0",
            "IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('CariHesap') AND name='EntCode') ALTER TABLE CariHesap ADD EntCode NVARCHAR(100) NULL",
            "IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('CariHesap') AND name='EntDate') ALTER TABLE CariHesap ADD EntDate DATETIME NULL",
            "IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('CariHesap') AND name='KayitEden') ALTER TABLE CariHesap ADD KayitEden NVARCHAR(100) NULL",
            "IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('CariHesap') AND name='KayitTarihi') ALTER TABLE CariHesap ADD KayitTarihi DATETIME NOT NULL DEFAULT GETDATE() WITH VALUES"
        };
        foreach (var sql in cariAlterSqls) {
            var rsAlter = tableCreate.Query<string>(sql, null);
            if (!rsAlter.Success || !string.IsNullOrEmpty(rsAlter.Message))
                return new ErrorDataResult<string>(rsAlter.Message);
        }

        rs = tableCreate.CreateTable<CariBakiye>();
        if (!rs.Success || !string.IsNullOrEmpty(rs.Message)) {
            return new ErrorDataResult<string>(rs.Message);
        }

        rs = tableCreate.CreateTable<Stok>();
        if (!rs.Success || !string.IsNullOrEmpty(rs.Message)) {
            return new ErrorDataResult<string>(rs.Message);
        }

        // Mevcut Stok tablosuna SaticiKodu / DepoMiktar kolonlari yoksa ekle (geriye dönük uyum)
        var stokAlterSqls = new[] {
            "IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('Stok') AND name='SaticiKodu') ALTER TABLE Stok ADD SaticiKodu NVARCHAR(50) NULL",
            "IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('Stok') AND name='DepoMiktar') ALTER TABLE Stok ADD DepoMiktar FLOAT NOT NULL DEFAULT 0"
        };
        foreach (var sql in stokAlterSqls) {
            var rsAlter = tableCreate.Query<string>(sql, null);
            if (!rsAlter.Success || !string.IsNullOrEmpty(rsAlter.Message))
                return new ErrorDataResult<string>(rsAlter.Message);
        }

        rs = tableCreate.CreateTable<StokFiyat>();
        if (!rs.Success || !string.IsNullOrEmpty(rs.Message)) {
            return new ErrorDataResult<string>(rs.Message);
        }

        rs = tableCreate.CreateTable<StokMiktar>();
        if (!rs.Success || !string.IsNullOrEmpty(rs.Message)) {
            return new ErrorDataResult<string>(rs.Message);
        }

        rs = tableCreate.CreateTable<Depo>();
        if (!rs.Success || !string.IsNullOrEmpty(rs.Message)) {
            return new ErrorDataResult<string>(rs.Message);
        }

        rs = tableCreate.CreateTable<Siparis>();
        if (!rs.Success || !string.IsNullOrEmpty(rs.Message)) {
            return new ErrorDataResult<string>(rs.Message);
        }

        // Mevcut Siparis tablosuna eksik kolonlari ekle (geriye dönük uyum, V17 PlasiyerWebConnect aktarimi icin)
        var siparisAlterSqls = new[] {
            "IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('Siparis') AND name='Taslak') ALTER TABLE Siparis ADD Taslak BIT NOT NULL DEFAULT 1",
            "IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('Siparis') AND name='Ent') ALTER TABLE Siparis ADD Ent SMALLINT NOT NULL DEFAULT 0",
            "IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('Siparis') AND name='EntCode') ALTER TABLE Siparis ADD EntCode NVARCHAR(100) NULL",
            "IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('Siparis') AND name='EntDate') ALTER TABLE Siparis ADD EntDate DATETIME NULL",
            "IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('Siparis') AND name='EvrakNo') ALTER TABLE Siparis ADD EvrakNo INT NOT NULL DEFAULT 0",
            "IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('Siparis') AND name='SipTuru') ALTER TABLE Siparis ADD SipTuru NVARCHAR(20) NULL",
            "IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('Siparis') AND name='Aciklama2') ALTER TABLE Siparis ADD Aciklama2 NVARCHAR(500) NULL",
            "IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('Siparis') AND name='PerKodu') ALTER TABLE Siparis ADD PerKodu NVARCHAR(50) NULL",
            "IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('Siparis') AND name='SevkKodu') ALTER TABLE Siparis ADD SevkKodu NVARCHAR(50) NULL",
            "IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('Siparis') AND name='BelgeNo') ALTER TABLE Siparis ADD BelgeNo NVARCHAR(100) NULL"
        };
        foreach (var sql in siparisAlterSqls) {
            var rsAlter = tableCreate.Query<string>(sql, null);
            if (!rsAlter.Success || !string.IsNullOrEmpty(rsAlter.Message))
                return new ErrorDataResult<string>(rsAlter.Message);
        }

        rs = tableCreate.CreateTable<SiparisHareket>();
        if (!rs.Success || !string.IsNullOrEmpty(rs.Message)) {
            return new ErrorDataResult<string>(rs.Message);
        }

        // Mevcut SiparisHareket tablosuna cam olculeri / pozisyon / adet kolonlarini ekle
        // (PlasiyerWebConnect bunlari Mikro sip_HareketGrupKodu1/2 + adet alanlarina yazacak)
        var sipHareketAlterSqls = new[] {
            "IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('SiparisHareket') AND name='En')       ALTER TABLE SiparisHareket ADD En FLOAT NOT NULL DEFAULT 0",
            "IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('SiparisHareket') AND name='Boy')      ALTER TABLE SiparisHareket ADD Boy FLOAT NOT NULL DEFAULT 0",
            "IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('SiparisHareket') AND name='Pozisyon') ALTER TABLE SiparisHareket ADD Pozisyon INT NOT NULL DEFAULT 0",
            "IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('SiparisHareket') AND name='Adet')     ALTER TABLE SiparisHareket ADD Adet INT NOT NULL DEFAULT 1",
            "IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('SiparisHareket') AND name='EkUcret')  ALTER TABLE SiparisHareket ADD EkUcret FLOAT NOT NULL DEFAULT 0",
            // SatisSiparisHareket (lokal cam hareketi) tablosuna EkUcret eklensin
            "IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('SatisSiparisHareket') AND name='EkUcret') ALTER TABLE SatisSiparisHareket ADD EkUcret FLOAT NOT NULL DEFAULT 0",
            // FaturaHareket tablosuna EkUcret eklensin (faturalama sirasinda satirdan kopyalanir)
            "IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('FaturaHareket') AND name='EkUcret')   ALTER TABLE FaturaHareket ADD EkUcret FLOAT NOT NULL DEFAULT 0"
        };
        foreach (var sql in sipHareketAlterSqls) {
            var rsAlter = tableCreate.Query<string>(sql, null);
            if (!rsAlter.Success || !string.IsNullOrEmpty(rsAlter.Message))
                return new ErrorDataResult<string>(rsAlter.Message);
        }

        rs = tableCreate.CreateTable<CariSevkiyat>();
        if (!rs.Success || !string.IsNullOrEmpty(rs.Message)) {
            return new ErrorDataResult<string>(rs.Message);
        }

        rs = tableCreate.CreateTable<Banka>();
        if (!rs.Success || !string.IsNullOrEmpty(rs.Message)) {
            return new ErrorDataResult<string>(rs.Message);
        }

        rs = tableCreate.CreateTable<Kasa>();
        if (!rs.Success || !string.IsNullOrEmpty(rs.Message)) {
            return new ErrorDataResult<string>(rs.Message);
        }

        rs = tableCreate.CreateTable<Teklif>();
        if (!rs.Success || !string.IsNullOrEmpty(rs.Message)) {
            return new ErrorDataResult<string>(rs.Message);
        }

        rs = tableCreate.CreateTable<By.Entities.Plasiyer.Fatura>();
        if (!rs.Success || !string.IsNullOrEmpty(rs.Message)) {
            return new ErrorDataResult<string>(rs.Message);
        }

        // Mevcut Fatura tablosuna soft-delete kolonlari yoksa ekle (geriye donuk uyum)
        var faturaAlterSqls = new[] {
            "IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('Fatura') AND name='Silindi') ALTER TABLE Fatura ADD Silindi BIT NOT NULL DEFAULT 0",
            "IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('Fatura') AND name='SilenKullanici') ALTER TABLE Fatura ADD SilenKullanici NVARCHAR(100) NULL",
            "IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('Fatura') AND name='SilmeTarihi') ALTER TABLE Fatura ADD SilmeTarihi DATETIME NULL"
        };
        foreach (var sql in faturaAlterSqls) {
            var rsAlter = tableCreate.Query<string>(sql, null);
            if (!rsAlter.Success || !string.IsNullOrEmpty(rsAlter.Message))
                return new ErrorDataResult<string>(rsAlter.Message);
        }

        rs = tableCreate.CreateTable<By.Entities.Plasiyer.FaturaHareket>();
        if (!rs.Success || !string.IsNullOrEmpty(rs.Message)) {
            return new ErrorDataResult<string>(rs.Message);
        }

        // Mevcut Personel tablosuna PlasiyerWebConnect (Mikro) alanları yoksa ekle (geriye dönük uyum)
        var personelAlterSqls = new[] {
            "IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('Personel') AND name='PerGuid') ALTER TABLE Personel ADD PerGuid UNIQUEIDENTIFIER NULL",
            "IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('Personel') AND name='PerKodu') ALTER TABLE Personel ADD PerKodu NVARCHAR(50) NULL",
            "IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('Personel') AND name='PerAdi') ALTER TABLE Personel ADD PerAdi NVARCHAR(100) NULL",
            "IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('Personel') AND name='PerSoyadi') ALTER TABLE Personel ADD PerSoyadi NVARCHAR(100) NULL",
            "IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('Personel') AND name='PerPas') ALTER TABLE Personel ADD PerPas NVARCHAR(100) NULL",
            "IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('Personel') AND name='PerYetki') ALTER TABLE Personel ADD PerYetki NVARCHAR(50) NULL",
            "IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('Personel') AND name='Admin') ALTER TABLE Personel ADD [Admin] SMALLINT NOT NULL DEFAULT 0"
        };
        foreach (var sql in personelAlterSqls) {
            var rsAlter = tableCreate.Query<string>(sql, null);
            if (!rsAlter.Success || !string.IsNullOrEmpty(rsAlter.Message))
                return new ErrorDataResult<string>(rsAlter.Message);
        }

        //rs = tableCreate.CreateTable<FaturaEslestirme>();
        //if (!rs.Success || !string.IsNullOrEmpty(rs.Message)) {
        //    return new ErrorDataResult<string>(rs.Message);
        //    }



        var list = new List<InsertModel>();
        list = GetKullaniciInserSqlList(list);
      
        list = GetSubeInserSqlList(list);
        list = GetYetkiAdiInserSqlList(list);
         
        var lisSql = list;
        foreach (var itm in lisSql) {
            var rsSql = tableCreate.Query<string>(itm.Sql, null);
            if (!rsSql.Success || !string.IsNullOrEmpty(rsSql.Message)) {
                return new ErrorDataResult<string>(rsSql.Message);
            }
        }


        return new SuccessDataResult<string>("Ok");
    }
    private List<InsertModel> GetKullaniciInserSqlList(List<InsertModel> list) {

        var existSql = "";
        var executeSql = "";

        string tuz = Kullanici.GetTuz();
        string sif = Kullanici.Sifrele64("1234", tuz);
        var mdlKlnc = new Kullanici() { Id = ByGuid.NewGuid(), Adi = "Admin", Soyadi = "", KullaniciAdi = "admin", Rolu = "Admin", Sifre = sif };
        existSql = "select 1 from Kullanici where LOWER(coalesce(KullaniciAdi,'')) ='admin'";
        executeSql = $@" INSERT INTO Kullanici (Id,Adi,Soyadi,KullaniciAdi,Sifre, Admin, Rolu,Aktif) 
         values ('{mdlKlnc.Id}','{mdlKlnc.Adi}','{mdlKlnc.Soyadi}','{mdlKlnc.KullaniciAdi}','{mdlKlnc.Sifre}', '1', 'Admin',1)";
        list.Add(GetCreateInsertSql(existSql, executeSql, mdlKlnc));

        /**/
        var mdlAyr = new Ayar() { Id = ByGuid.NewGuid(), Modul = "Site", Kodu = "SiteAdi", Kontrol = true, Deger1 = "TMG CAM YAPI METAL SAN. TIC. LTD. STI", Deger2 = "", Deger3 = "", Grup = "" };
        existSql = "select 1 from Ayar where coalesce(Modul,'')='Site' and Kodu='SiteAdi'  and Grup='' ";
        executeSql = $@" INSERT INTO Ayar (Id,Modul ,Grup, Kodu , Kontrol,Deger1,Deger2,Deger3 ) 
           values ('{mdlAyr.Id}','{mdlAyr.Modul}','{mdlAyr.Grup}','{mdlAyr.Kodu}','{Convert.ToInt16(mdlAyr.Kontrol)}','{mdlAyr.Deger1}','{mdlAyr.Deger2}','{mdlAyr.Deger3}')";
        list.Add(GetCreateInsertSql(existSql, executeSql, mdlAyr));
        mdlAyr = new Ayar() { Id = ByGuid.NewGuid(), Modul = "Site", Kodu = "ApiAdres", Kontrol = true, Deger1 = "", Deger2 = "", Deger3 = "", Grup = "" };
        existSql = "select 1 from Ayar where coalesce(Modul,'')='Site' and Kodu='ApiAdres'  and Grup='' ";
        executeSql = $@" INSERT INTO Ayar (Id,Modul ,Grup, Kodu , Kontrol,Deger1,Deger2,Deger3 ) 
            values ('{mdlAyr.Id}','{mdlAyr.Modul}','{mdlAyr.Grup}','{mdlAyr.Kodu}','{Convert.ToInt16(mdlAyr.Kontrol)}','{mdlAyr.Deger1}','{mdlAyr.Deger2}','{mdlAyr.Deger3}')";
        list.Add(GetCreateInsertSql(existSql, executeSql, mdlAyr));
        /**/
        /**/
        return list;
    }

   
    private List<InsertModel> GetSubeInserSqlList(List<InsertModel> list) {

        var existSql = "";
        var executeSql = "";
        /**/
        var mdlAyr = new Sube();
        /**/

        mdlAyr = new Sube() { Id = Guid.Parse("08DD020F-DD90-71B9-D678-714850002000"),   Subesi =   "Merkez" };
        existSql = $"select 1 from Sube where coalesce(Subesi,'')='{mdlAyr.Subesi}'  ";
        executeSql = $@" INSERT INTO Sube (Id, Subesi  ,Aktif  )  values ('{mdlAyr.Id}', '{mdlAyr.Subesi}',1 )";
        list.Add(GetCreateInsertSql(existSql, executeSql, mdlAyr));
        /**/
       

        /**/
        /**/
        return list;
    }

    private List<InsertModel> GetYetkiAdiInserSqlList(List<InsertModel> list) {

        var existSql = "";
        var executeSql = "";
        /**/
        var mdlAyr = new YetkiAdi();
        /**/
        /**/
        mdlAyr = new YetkiAdi() { Id = Guid.Parse("08DD02E9-E120-F27A-D678-71BC70010001"), Modul = "Ayarlar", Kodu = "KullaniciKartlari", Aciklama = "" };
        existSql = "select 1 from YetkiAdi where  Id= '" + mdlAyr.Id + "'   ";
        executeSql = $@" INSERT INTO YetkiAdi (Id,Modul,Kodu,Aciklama  )  values ('{mdlAyr.Id}','{mdlAyr.Modul}','{mdlAyr.Kodu}','{mdlAyr.Aciklama}')";
        list.Add(GetCreateInsertSql(existSql, executeSql, mdlAyr));
        /**/ 
        mdlAyr = new YetkiAdi() { Id = Guid.Parse("08DD02E9-E120-F27A-D678-71BC70010003"), Modul = "Ayarlar", Kodu = "SubeKartlari", Aciklama = "" };
        existSql = "select 1 from YetkiAdi where  Id= '" + mdlAyr.Id + "'   ";
        executeSql = $@" INSERT INTO YetkiAdi (Id,Modul,Kodu,Aciklama  )  values ('{mdlAyr.Id}','{mdlAyr.Modul}','{mdlAyr.Kodu}','{mdlAyr.Aciklama}')";
        list.Add(GetCreateInsertSql(existSql, executeSql, mdlAyr));
        
        /**/
        mdlAyr = new YetkiAdi() { Id = Guid.Parse("08DD02E9-E120-F27A-D678-71BC70020001"), Modul = "Personel", Kodu = "PersonelKartlari", Aciklama = "" };
        existSql = "select 1 from YetkiAdi where  Id= '" + mdlAyr.Id + "'   ";
        executeSql = $@" INSERT INTO YetkiAdi (Id,Modul,Kodu,Aciklama  )  values ('{mdlAyr.Id}','{mdlAyr.Modul}','{mdlAyr.Kodu}','{mdlAyr.Aciklama}')";
        list.Add(GetCreateInsertSql(existSql, executeSql, mdlAyr));
       





       

        /**/
        return list;
    }



    /// <summary>
    /// YazdirmaDizayni tablosunu / kolonlarini tamamen kendimiz yonetiriz.
    /// QueryBuilder.CreateTable<T> bu entity icin truncate ariza veriyor.
    /// Idempotent: var olani bozmaz, eksikleri tamamlar.
    /// </summary>
    string EnsureYazdirmaDizayniTable() {
        try {
            using var conn = new SqlConnection(ConStr);
            conn.Open();

            // 1) Tabloyu yarat (yoksa)
            using (var cmd = conn.CreateCommand()) {
                cmd.CommandText = @"
IF OBJECT_ID('YazdirmaDizayni','U') IS NULL
BEGIN
    CREATE TABLE YazdirmaDizayni (
        Id UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
        Adi NVARCHAR(255) NULL,
        Aciklama NVARCHAR(500) NULL,
        DizaynTipi NVARCHAR(50) NULL,
        DizaynJson NVARCHAR(MAX) NULL,
        VarsayilanMi BIT NOT NULL DEFAULT 0,
        Aktif BIT NOT NULL DEFAULT 1,
        KayitEden NVARCHAR(100) NULL,
        KayitTarihi DATETIME NULL,
        Guncelleyen NVARCHAR(100) NULL,
        GuncellemeTarihi DATETIME NULL
    );
END";
                cmd.ExecuteNonQuery();
            }

            // 2) Eksik kolonlari ekle (geriye donuk uyum)
            var addCols = new[] {
                "Adi NVARCHAR(255) NULL",
                "Aciklama NVARCHAR(500) NULL",
                "DizaynTipi NVARCHAR(50) NULL",
                "DizaynJson NVARCHAR(MAX) NULL",
                "VarsayilanMi BIT NOT NULL CONSTRAINT DF_YazdirmaDizayni_VarsayilanMi DEFAULT 0",
                "Aktif BIT NOT NULL CONSTRAINT DF_YazdirmaDizayni_Aktif DEFAULT 1",
                "KayitEden NVARCHAR(100) NULL",
                "KayitTarihi DATETIME NULL",
                "Guncelleyen NVARCHAR(100) NULL",
                "GuncellemeTarihi DATETIME NULL"
            };
            var colNames = new[] { "Adi", "Aciklama", "DizaynTipi", "DizaynJson",
                "VarsayilanMi", "Aktif", "KayitEden", "KayitTarihi", "Guncelleyen", "GuncellemeTarihi" };
            for (int i = 0; i < colNames.Length; i++) {
                using var cmd = conn.CreateCommand();
                cmd.CommandText = $@"
IF NOT EXISTS (SELECT 1 FROM sys.columns
               WHERE object_id = OBJECT_ID('YazdirmaDizayni')
                 AND name = '{colNames[i]}')
    ALTER TABLE YazdirmaDizayni ADD {addCols[i]}";
                cmd.ExecuteNonQuery();
            }

            // 3) DizaynJson kolonu var ama MAX degilse: bagli DEFAULT constraint'i dusurup MAX'e cek
            int maxLen = 0;
            using (var cmd = conn.CreateCommand()) {
                cmd.CommandText = @"SELECT max_length FROM sys.columns
                                    WHERE object_id = OBJECT_ID('YazdirmaDizayni')
                                      AND name = 'DizaynJson'";
                var v = cmd.ExecuteScalar();
                if (v != null && v != DBNull.Value) maxLen = Convert.ToInt32(v);
            }
            if (maxLen != -1) {
                string? cn = null;
                using (var cmd = conn.CreateCommand()) {
                    cmd.CommandText = @"SELECT dc.name
                                        FROM sys.default_constraints dc
                                        JOIN sys.columns c ON c.object_id = dc.parent_object_id
                                                           AND c.column_id = dc.parent_column_id
                                        WHERE dc.parent_object_id = OBJECT_ID('YazdirmaDizayni')
                                          AND c.name = 'DizaynJson'";
                    var v = cmd.ExecuteScalar();
                    if (v != null && v != DBNull.Value) cn = v.ToString();
                }
                if (!string.IsNullOrEmpty(cn)) {
                    using var cmd = conn.CreateCommand();
                    cmd.CommandText = $"ALTER TABLE YazdirmaDizayni DROP CONSTRAINT [{cn}]";
                    cmd.ExecuteNonQuery();
                }
                using (var cmd = conn.CreateCommand()) {
                    cmd.CommandText = "ALTER TABLE YazdirmaDizayni ALTER COLUMN DizaynJson NVARCHAR(MAX) NULL";
                    cmd.ExecuteNonQuery();
                }
            }

            return "";
        } catch (Exception ex) {
            return $"{ex.GetType().Name}: {ex.Message}";
        }
    }

    /// <summary>
    /// SatisSiparis.Silindi/SilmeTarihi/SilenKullanici alanlari mevcut kayitlarda yanlis durumda olabilir.
    /// Tek seferlik reset: Ayar tablosunda flag yoksa tum kayitlari Silindi=0 NULL/NULL'a cek + flag'i ekle.
    /// Sonraki Db Guncelle'lerde bu blok atlanir, gercek soft-delete'lere dokunmaz.
    /// </summary>
    string ResetSatisSiparisSilindiOnce() {
        try {
            using var conn = new SqlConnection(ConStr);
            conn.Open();

            // Ayar tablosu var mi?
            using (var c = conn.CreateCommand()) {
                c.CommandText = "SELECT OBJECT_ID('Ayar','U')";
                var v = c.ExecuteScalar();
                if (v == null || v == DBNull.Value) return "";
            }

            // Flag zaten var mi?
            const string flagModul = "Migration";
            const string flagKodu = "SatisSiparis_Silindi_Reset_v1";
            using (var c = conn.CreateCommand()) {
                c.CommandText = $@"SELECT COUNT(*) FROM Ayar
                                   WHERE Modul='{flagModul}' AND Kodu='{flagKodu}'";
                var v = c.ExecuteScalar();
                if (v != null && v != DBNull.Value && Convert.ToInt32(v) > 0) return ""; // zaten yapilmis
            }

            // SatisSiparis tablosu / Silindi kolonu yoksa atla
            using (var c = conn.CreateCommand()) {
                c.CommandText = "SELECT COUNT(*) FROM sys.columns WHERE object_id=OBJECT_ID('SatisSiparis') AND name='Silindi'";
                var v = c.ExecuteScalar();
                if (v == null || Convert.ToInt32(v) == 0) return "";
            }

            // Reset: tum mevcut kayitlari geri yukle (test verisinden kaynakli yanlis flag'leri temizler)
            using (var c = conn.CreateCommand()) {
                c.CommandText = @"UPDATE SatisSiparis
                                  SET Silindi = 0,
                                      SilenKullanici = NULL,
                                      SilmeTarihi = NULL";
                c.ExecuteNonQuery();
            }

            // Flag'i ekle ki bir daha calismasin
            using (var c = conn.CreateCommand()) {
                c.CommandText = $@"INSERT INTO Ayar (Id, Modul, Grup, Kodu, Kontrol, Deger1, Deger2, Deger3)
                                   VALUES (NEWID(), '{flagModul}', '', '{flagKodu}', 1,
                                           CONVERT(NVARCHAR(30), GETDATE(), 120), '', '')";
                c.ExecuteNonQuery();
            }
            return "";
        } catch (Exception ex) {
            return $"{ex.GetType().Name}: {ex.Message}";
        }
    }

    InsertModel GetCreateInsertSql(string existSql, string executeSql, object mdl) {
        // var SqlMasterFb = $@"EXECUTE BLOCK   AS      BEGIN   if (not exists( {existSql})) then   begin    {executeSql} ;      end     END";
        // var SqlMasterMs =  $@"IF NOT EXISTS ({existSql} ) BEGIN   {executeSql} END";
        var SqlMaster = $@"IF NOT EXISTS ({existSql} ) BEGIN   {executeSql} END";

        var insertModel = new InsertModel(existSql, executeSql, SqlMaster);
        return insertModel;
    }
    class InsertModel {
        public InsertModel(string existSql, string executeSql, string sql) {
            ExistSql = existSql;
            ExecuteSql = executeSql;
            Sql = sql;
            //  Model = model;
        }
        public string ExistSql { get; set; }
        public string ExecuteSql { get; set; }
        public string Sql { get; set; }
        //   public object Model { get; set; }

    }
}
