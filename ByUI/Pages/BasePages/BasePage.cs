
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.JSInterop;
using By.Business.Managers;
using DevExpress.Blazor;
using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;
using By.Blazor.Kontrol;
namespace ByUI.Pages.BasePages;

public class BasePage : ComponentBase {
    public bool AcilisBitti { get; set; } = false;
    public bool DetayliArama { get; set; } = false;
    [Parameter]
    [SupplyParameterFromQuery(Name = "RefreshPage")]
    public bool RefreshPage { get; set; }
    public bool LoadPanelGoster { get; set; } = false;
    [Inject]
    public IJSRuntime JS  { get; set; }
    [Inject] IToastNotificationService Toast { get; set; }
    [Inject] public NavigationManager Nav { get; set; }
    [CascadingParameter] public Task<AuthenticationState> AuthTask { get; set; }
    [Inject] public AuthenticationStateProvider AuthState { get; set; }
    [Inject] public HttpClient Http { get; set; }
    [Inject] public SiteAyarManager AyarManager { get; set; } 
    [Inject] public ProtectedLocalStorage LocalStorage { get; set; }
    [Inject] public ProtectedLocalStorage SessionStorage { get; set; }
    public ByMessageBoxPop? MsgBoxP { get; set; }
    public bool MsgBoxShowCancelButton { get; set; } = false;
    public bool IsMobile { get; set; } = false; 
    public bool IsLarge { get; set; } = false; 
    public bool IsLoaded { get; set; } = true;
    public void MesajHataToast(string mesaj, string baslik = "Hata") {
        Toast.ShowToast(new ToastOptions {
            ProviderName = "ByToast",
            Title = baslik,
            Text = mesaj,
            ThemeMode = ToastThemeMode.Pastel,
            RenderStyle = ToastRenderStyle.Danger,

        });
    }

    public void MesajBilgiToast(string mesaj, string baslik = "Bilgi") {
        Toast.ShowToast(new ToastOptions {
            ProviderName = "ByToast",
            Title = baslik,
            Text = mesaj,
            ThemeMode = ToastThemeMode.Pastel,
            RenderStyle = ToastRenderStyle.Info,
        });
    }
    public void MesajOnayToast(string mesaj, string baslik = "Onay") {
        Toast.ShowToast(new ToastOptions {
            ProviderName = "ByToast",
            Title = baslik,
            Text = mesaj,
            ThemeMode = ToastThemeMode.Pastel,
            RenderStyle = ToastRenderStyle.Success,
        });
    }
    public virtual async void MesajHata(string mesaj, string baslik = "Hata") {
        if (MsgBoxP == null) return;
        MsgBoxShowCancelButton = false;
        var rs = await MsgBoxP.ShowAsync(mesaj, baslik);
    }
    public virtual async void MesajBilgi(string mesaj, string baslik = "Bilgi") {
        if (MsgBoxP == null) return;
        MsgBoxShowCancelButton = false;
        var rs = await MsgBoxP.ShowAsync(mesaj, baslik);
    }
    public virtual async Task<bool> MesajSor(string mesaj, string baslik = "Onay") {
        if (MsgBoxP == null) return false;
        MsgBoxShowCancelButton = true;
        var rs = await MsgBoxP.ShowAsync(mesaj, baslik);
        return rs;
    }

    public void AnaSayfayaGit() {
        Nav.NavigateTo("/", false);

        this.StateHasChanged();
    }
    public async void GoBack() {
        await JS.InvokeVoidAsync("history.back");
    }
     
    public static string[] RowHeights(params string[] rowHeights) {
        return rowHeights;
    }
    public static string[] ColumnWidths(params string[] columnWidths) {
        return columnWidths;
    }
    public async Task<bool> LocalStorageKaydet<T>(string user, string storageKey, T data) {
        try {
            await LocalStorage.SetAsync(user + storageKey, data);
            return true;
        } catch {
            return false;
        }
    }
    public async Task<T?> LocalStorageYukle<T>(string user, string storageKey) {
        try {
            var json = await LocalStorage.GetAsync<T>(user + storageKey);
            return json.Value;
        } catch {
            return default;
        }
    }
    public async Task<bool> LocalStorageSil(string user, string storageKey) {
        try {
            await LocalStorage.DeleteAsync(user + storageKey);
            return true;
        } catch {
            return false;
        }
    }
    public async Task<bool> SessionStorageKaydet<T>(string user, string storageKey, T data) {
        try {
            await SessionStorage.SetAsync(user + storageKey, data);
            return true;
        } catch {
            return false;
        }
    }
    public async Task<T?> SessionStorageYukle<T>(string user, string storageKey) {
        try {
            var json = await SessionStorage.GetAsync<T>(user + storageKey);
            return json.Value;
        } catch {
            return default;
        }
    }
    public async Task<bool> SessionStorageSil(string user, string storageKey) {
        try {
            await SessionStorage.DeleteAsync(user + storageKey);
            return true;
        } catch {
            return false;
        }
    }

    public void RamTemizle(object obj) {
        GC.Collect();
        GC.SuppressFinalize(obj);
    }
    private bool disposedValue;
    protected virtual void Dispose(bool disposing) {
        if (!disposedValue) {
            if (disposing) {
                // TODO: dispose managed state (managed objects)
            }
            // TODO: free unmanaged resources (unmanaged objects) and override finalizer   // TODO: set large fields to null
            disposedValue = true;
        }
    }

    public virtual void Dispose() {
        // Do not change this code. Put cleanup code in 'Dispose(bool disposing)' method
        Dispose(disposing: true);
        GC.Collect();
        GC.SuppressFinalize(this);
    }


}
