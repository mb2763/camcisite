using By.QueryBuilder.Data;

namespace ByUI.Pages.Personeller;

public partial class Pop_PersonelKaydet {
    public async Task ShowForm(Guid? id = null) {
        if (id == null || id == Guid.Empty) {
            showDeleteButton = false;
        } else {
            showDeleteButton = true;
        }
        AcilisBitti = false;
        ShowPopup = true;
        GetYetkiler();
        
        BaglaSube();
        //  UserName = await AuthTask.GetUserName();
        // AdiSoyadi = await AuthTask.GetAdiSoyadi();
        if (id == null || id == Guid.Empty) {
            Model = new(); 
        } else {
            var dt = (Guid)id;
            GetData(dt);
            
        }
        await Task.Delay(300);
        AcilisBitti = true;
        this.StateHasChanged();
    }
    private async void GetData(Guid id) {

        var rs = await service.SelectFirstAsync(c => c.Id == id);
        if (!rs.Success) {
            MesajHata(rs.Message, "Hata!");
            return;
        }
        Model = rs.Data;
        this.StateHasChanged();
    }
   
    private async void BaglaSube( ) {

        var rs = await serviceSube.GetGrupAdiList("Subesi", "where 1 = 1 and Aktif = 1  ");
        if (!rs.Success) {
            MesajHata(rs.Message, "Hata!");
            return;
        }
        subeler = new List<string>();
        subeler.Add("");
        if (rs.Data == null) {
            return;
        }

        if (rs.Data != null) {
            subeler = rs.Data.ToList();
            subeler.Insert(0, "");
        }
        this.StateHasChanged();
    }
    
    

    private async Task<bool> ModelKaydet() {

        bool update = false;
        if (Model.Id == null || Model.Id == Guid.Empty) {
            Model.Id = ByGuid.NewGuid();
        } else {
            update = true;
        }
        var rs = await service.SavePersonel(Model, update);
        if (!rs.Success) {
            if (update) {
                //Yeni Kayıtsa Id yi Boşalt 
                Model.Id = Guid.Empty;
            }
            MesajHata(rs.Message, "Hata!");
            return false;
        } else {
            MesajBilgiToast("Kayıt Edildi", "Başarılı !");

            await RefreshBasePage.InvokeAsync();
            //kaydetButonuGoster = false;
            return true;
        }

    }
    private async Task<bool> ModelSil() {

        if (Model.Id == null || Model.Id == Guid.Empty) {
            return true;
        }
        var rs = await service.DeleteAsync(Model);
        if (!rs.Success) {
            MesajHata(rs.Message, "Hata!");
            return false;
        } else {
            MesajBilgiToast("Kayıt Edildi", "Başarılı !");

            await RefreshBasePage.InvokeAsync();
            return true;
        }

    }
}
