using DevExpress.Blazor;
using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;
using Microsoft.JSInterop;

namespace ByUI.Pages.BasePages;

public class GridSettings {
    IJSRuntime JS { get; set; }
    ProtectedLocalStorage LocalStorage { get; set; }
    public GridSettings(ProtectedLocalStorage _LocalStorage, IJSRuntime _JS, string _GridKayitAdi, string _GridExportDosyaName = "") {
        GridKayitAdi = "Grid-Data-" + _GridKayitAdi;
        if (string.IsNullOrEmpty(_GridExportDosyaName)) {
            GridExportDosyaName = _GridKayitAdi;
        } else {
            GridExportDosyaName = _GridExportDosyaName;
        }
        LocalStorage = _LocalStorage;
        JS = _JS;
        Grid?.AutoFitColumnWidths();
    }
    public IGrid? Grid { get; set; }
    public string GridKayitAdi { get; set; }
    public string GridExportDosyaName { get; set; } = "Dosya";
    public async Task ExportXlsxItm_Click() {
        if (Grid != null) {
            await ((IGrid)Grid).ExportToXlsxAsync(GridExportDosyaName + ".xlsx");
        }
    }
    public async Task ExportXlsItem_Click() {
        if (Grid != null) {
            await ((IGrid)Grid).ExportToXlsAsync(GridExportDosyaName + ".xls");
        }
    }
    public async Task ExportCsvItem_Click() {
        if (Grid != null) {
            await ((IGrid)Grid).ExportToCsvAsync(GridExportDosyaName + ".csv");
        }
    }
    public void SutunOtoSigdir_Click() {
        if (Grid != null) {
            try {
                Grid.AutoFitColumnWidths();
            } catch   { } 
        }
    }
    public void ColumnChooserItem_Click(ToolbarItemClickEventArgs e) {
        Grid?.ShowColumnChooser();
    }
    public async Task ReloadsPageButton_Click() {
        if (JS != null) {
            await ((IJSRuntime)JS).InvokeVoidAsync("location.reload");
        }
    }
    public async Task ResetLayoutButton_Click() {
        try {
            await LocalStorage.DeleteAsync(GridKayitAdi);
            //if (JS != null) {   await ((IJSRuntime)JS).InvokeVoidAsync("location.reload"); }
        } catch { }
    }
    public async Task Grid_LayoutAutoLoading(GridPersistentLayoutEventArgs e) {
        try {
            var json = await LocalStorage.GetAsync<GridPersistentLayout>(GridKayitAdi);
            e.Layout = json.Value;
        } catch { }
    }
    public async Task Grid_LayoutAutoSaving(GridPersistentLayoutEventArgs e) {
        try {
            await LocalStorage.SetAsync(GridKayitAdi, e.Layout);
        } catch {
            // Mute exceptions
        }
    }
    }

