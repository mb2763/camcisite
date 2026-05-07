using By.Entities.Kullanicilar;

namespace ByUI.Pages.Kullanicilar;

public  partial class Pop_KullaniciSifreDegis {
    public async Task ShowForm( ) {
        AcilisBitti = false; 
        ShowPopup = true;
        UserName = await AuthTask.GetUserName();
        AdiSoyadi = await AuthTask.GetAdiSoyadi();
        GetPersonel( );
        await Task.Delay(300);
        AcilisBitti = true;
        this.StateHasChanged();
    }
    private async void GetPersonel( ) {
        var perkod = UserName;
        var rs = await personelService.GetKullaniciByKodu(perkod );
        if (!rs.Success) {
            MesajHata(rs.Message, "Hata!");
            return;
        }
        Model = rs.Data;
        this.StateHasChanged();
    }

    private async Task<bool> KullaniciSifreGuncelle() {
        if (string.IsNullOrEmpty(yeniSifre)) {
            MesajHata("Yeni Şifre Boş Olamaz", "Hata!");
            return false;
        }
        var hasheski = Kullanici.Sifrele64(eskiSifre, Kullanici.GetTuz());

        if (hasheski != Model.Sifre) {
            MesajHata("Eski Şifreyi Hatalı Girdiniz", "Hata!");
            return false;
        }

        if (yeniSifre != yeniSifreDogrula) {
            MesajHata("Girdiğiniz Yeni Şifreler Birbiriyle Uyuşmamaktadır", "Hata!");
            return false;
        }
        string hashyeni = Kullanici.Sifrele64(yeniSifre, Kullanici.GetTuz());
        Model.Sifre = hashyeni;
        var rs = await personelService.SavePassword(Model);
        if (!rs.Success) {
            MesajHata(rs.Message, "Hata!");
            return false;
        } else {
            MesajBilgiToast("Şifreniz Başarıyla Değiştirildi", "Başarılı !");
            kaydetButonuGoster = false;
            return true;
        }

    }
}
