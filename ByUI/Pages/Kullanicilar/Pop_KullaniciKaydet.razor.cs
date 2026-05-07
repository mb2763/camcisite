using By.Entities.Geneller;
using By.Entities.Kullanicilar;
using By.QueryBuilder.Data;

namespace ByUI.Pages.Kullanicilar;

public partial class Pop_KullaniciKaydet {

    public async Task ShowForm(string kullaniciAdi = "") {
        Sifre = "";
        SifreGoster = false;
        IsKayitEdiliyor = false;
        AcilisBitti = false;
        IsLoaded = true;
        ShowPopup = true;
        StateHasChanged();

        if (kullaniciAdi.ToLower() == "admin" || kullaniciAdi.ToLower() == "admın") {
            showDeleteButton = false;
            adminDegil = false;
        } else {
            showDeleteButton = true;
            adminDegil = true;
        }

        UserName = await AuthTask.GetUserName();
        AdiSoyadi = await AuthTask.GetAdiSoyadi();

        await BaglaSube();

        if (string.IsNullOrEmpty(kullaniciAdi)) {
            Model = new Kullanici();
        } else {
            await GetKullanici(kullaniciAdi);
        }

        AcilisBitti = true;
        IsLoaded = false;
        StateHasChanged();
    }

    private async Task GetKullanici(string kullaniciAdi) {
        var rs = await service.GetKullaniciByKodu(kullaniciAdi);
        if (!rs.Success) {
            MesajHata(rs.Message ?? "Kullanıcı yüklenemedi.", "Hata");
            return;
        }
        Model = rs.Data;
    }

    private async Task BaglaSube() {
        var rs = await serviceSube.GetGrupAdiList("Subesi", "where 1=1 and Aktif=1");
        if (!rs.Success) {
            subeler = new List<string> { "" };
            return;
        }
        subeler = rs.Data?.ToList() ?? new();
        if (!subeler.Contains("")) subeler.Insert(0, "");
        StateHasChanged();
    }

    private async Task<bool> KullaniciKaydet() {
        if (string.IsNullOrWhiteSpace(Model.Adi)) {
            MesajHata("Adı alanı boş olamaz.", "Doğrulama Hatası");
            return false;
        }
        if (string.IsNullOrWhiteSpace(Model.KullaniciAdi)) {
            MesajHata("Kullanıcı adı boş olamaz.", "Doğrulama Hatası");
            return false;
        }

        bool isYeni = Model.Id == null || Model.Id == Guid.Empty;

        if (isYeni && string.IsNullOrWhiteSpace(Sifre)) {
            MesajHata("Yeni kullanıcı için şifre girilmesi zorunludur.", "Doğrulama Hatası");
            return false;
        }

        if (!string.IsNullOrEmpty(Sifre)) {
            Model.Sifre = Kullanici.Sifrele64(Sifre, Kullanici.GetTuz());
        }

        if (isYeni) {
            Model.Id = ByGuid.NewGuid();
        }

        var rs = await service.SaveKullanici(Model, !isYeni);
        if (!rs.Success) {
            if (isYeni) Model.Id = Guid.Empty;
            MesajHata(rs.Message ?? "Kayıt hatası.", "Hata");
            return false;
        }

        MesajBilgiToast(isYeni ? "Kullanıcı oluşturuldu." : "Kullanıcı güncellendi.", "Başarılı");
        Sifre = "";
        await RefreshBasePage.InvokeAsync();
        return true;
    }

    private async Task<bool> KullaniciSil() {
        if (Model.Id == null || Model.Id == Guid.Empty) return true;

        var rs = await service.DeleteAsync(Model);
        if (!rs.Success) {
            MesajHata(rs.Message ?? "Silme hatası.", "Hata");
            return false;
        }

        MesajBilgiToast("Kullanıcı silindi.", "Başarılı");
        await RefreshBasePage.InvokeAsync();
        return true;
    }
}
