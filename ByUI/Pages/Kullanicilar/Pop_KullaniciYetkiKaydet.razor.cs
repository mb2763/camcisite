using By.Entities.Kullanicilar;
using By.QueryBuilder.Data;

namespace ByUI.Pages.Kullanicilar;

public partial class Pop_KullaniciYetkiKaydet {
    public async Task ShowForm(string kullaniciAdi = "") {
        loadPanelGoster = true;
        AcilisBitti = false;
        UserName = await AuthTask.GetUserName();
        AdiSoyadi = await AuthTask.GetAdiSoyadi();
        if (string.IsNullOrEmpty(kullaniciAdi)) {
            Model = new();
        } else {
            await GetPersonel(kullaniciAdi);
        }
        await GetYetki(kullaniciAdi);
        await Task.Delay(300);
        ShowPopup = true;
        AcilisBitti = true;
        loadPanelGoster = false;
        this.StateHasChanged();
    }
    private async Task GetPersonel(string kullaniciAdi) {
        var perkod = kullaniciAdi;
        var rs = await serviceKullanici.GetKullaniciByKodu(perkod);
        if (!rs.Success) {
            MesajHata(rs.Message, "Hata!");
            return;
        }
        Model = rs.Data;
        this.StateHasChanged();
    }
    private async Task GetYetki(string kullaniciAdi) {
        var perkod = kullaniciAdi;
        var rs = await service.GetKullaniciIzinler(perkod);
        if (!rs.Success) {
            MesajHata(rs.Message, "Hata!");
            return;
        }
        Izinler = rs.Data.ToList();
        this.StateHasChanged();
    }

    private async Task<bool> KullaniciKaydet() {
        bool update = false;
        if (Model.Id == null || Model.Id == Guid.Empty) {
            Model.Id = ByGuid.NewGuid();
        } else {
            update = true;
        }

        foreach (var itm in Izinler) {
            if (itm.Id == null || itm.Id == Guid.Empty) {
                itm.Id = ByGuid.NewGuid();
            }
            itm.KulId = Model.Id;
        }

        var rs = await service.SaveKullaniciIzinler(Izinler);
        if (!rs.Success) {
            if (update) {
                //Yeni Kayıtsa Id yi Boşalt 
                Model.Id = Guid.Empty;
            }
            MesajHata(rs.Message, "Hata!");
            return false;
        } else {
            MesajBilgiToast("Kayıt Edildi", "Başarılı !");
            Sifre = "";
            await RefreshBasePage.InvokeAsync();
            //kaydetButonuGoster = false;
            return true;
        }

    }

}
