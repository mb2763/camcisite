using By.Entities.Personeller;
using DevExpress.Blazor;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;

namespace ByUI.Pages.Personeller;

public  partial  class Pag_PersonelListesi {
    private async Task BaglaData() {
        loadPanelGoster = true;
        var sor = SorguAyarla();
        var rs = await service.SelectListWhereAsync(sor);
        if (!rs.Success) {
            MesajHataToast(rs.Message);
            loadPanelGoster = false;
            return;
        }
        hareketList?.Clear();
        hareketList = null;
        RamTemizle(this);
        hareketList = rs.Data.ToList();
        kayitSayisi = hareketList.Count;
        await Task.Delay(100);
        IsLoaded = false;
        loadPanelGoster = false;
        this.StateHasChanged();
    }
   
    private bool disposedValue;
    protected override void Dispose(bool disposing) {
        if (!disposedValue) {
            if (disposing) {
                hareketList.Clear();
                hareketList = new();
            }
            disposedValue = true;
        }
    }
    private string SorguAyarla() {
        string sql = $" where  1 =  1  ";
        string orderby = $" ORDER BY {nameof(Personel.AdiSoyadi)}  Asc ";
        return sql + SorguAyarlaGenel() + " " + SorguAyarlaTarih() + " " + orderby;
    }
    private string SorguAyarlaGenel() {
        string sql = "";
        if (Ara != null && !string.IsNullOrEmpty(Ara)) {
            sql = sql + $" and ({nameof(Personel.AdiSoyadi)} Like('%{Ara}%') or {nameof(Personel.TcNo)} Like('%{Ara}%')   )";
        }
        if (sorAktif) {
            sql = sql + $" and {nameof(Personel.Aktif)} = 1 ";
        } else {
            sql = sql + $" and {nameof(Personel.Aktif)} = 0 ";
        }
       

        return sql;
    }
    private string SorguAyarlaTarih() {
        string sql = "";
        //if (sorguTrh1 != null) {
        //    string? t = Tarih1?.ToString("yyyy-MM-dd");
        //    sql = sql + $" and Cast(FT.TARIHI as Date) >='{t}'";
        //}
        //if (sorguTrh2 != null) {
        //    string? t = Tarih2?.ToString("yyyy-MM-dd");
        //    sql = sql + $" and Cast(FT.TARIHI  as Date) <='{t}'";
        //}
        return sql;
    }

    private void Grid_FocusedRowChanged(GridFocusedRowChangedEventArgs e) {
        if (e.DataItem != null) {
            aktifModel = (Personel)e.DataItem;
        } else {

        }
    }
    private async void BtnAra_Click() {
        await BaglaData();
    }
    private async void TxtAra_KeyDown(KeyboardEventArgs e) {
        if (e.Key == "Enter" || e.Key == "F2") {
            await BaglaData();
        }
    }
    private void Grid_RowClick(GridRowClickEventArgs e) {
        Row_Click();
    }
    private void Grid_CustomizeElement(GridCustomizeElementEventArgs e) {

    }
    private void Grid_RowDoubleClick(GridRowClickEventArgs e) {
        BtnDuzenle_Click();
    }

    /**/
    #region Sabit
    DateTime? sonClick = null;
    TimeSpan? msec; double? fark = 0;
    private void Row_Click() {
        if (sonClick != null) {
            msec = DateTime.Now - sonClick;
            fark = msec?.TotalMilliseconds; sonClick = DateTime.Now;
            if (fark > 100 && fark < 700) {
                BtnDuzenle_Click();
            }
        } else { sonClick = DateTime.Now; }
    }

    [Parameter]
    public string Sorgu { get; set; } = "";

    [Parameter]
    public EventCallback<bool> ShowPopupChanged { get; set; }

    [Parameter]
    public bool ShowPopup {
        get => _ShowPopup;
        set {
            if (_ShowPopup == value) return;
            _ShowPopup = value;
            ShowPopupChanged.InvokeAsync(value);
        }
    }
    private bool _ShowPopup;

    #endregion
}
