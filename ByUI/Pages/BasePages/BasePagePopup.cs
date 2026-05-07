using Microsoft.AspNetCore.Components; 
using By.Blazor.Kontrol;

namespace ByUI.Pages.BasePages {
    public class BasePagePopup:BasePage {
        [Parameter]
        public EventCallback<bool> ShowPopupChanged { get; set; }
        public bool AcilisBitti { get; set; }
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
  
    
        public ByMessageBoxWin? MsgBoxW { get; set; }
        public override async void MesajHata(string mesaj, string baslik = "Hata") {
            if (MsgBoxW == null) return;
            MsgBoxShowCancelButton = false;
            var rs = await MsgBoxW.ShowAsync(mesaj, baslik);
        }
        public override async void MesajBilgi(string mesaj, string baslik = "Bilgi") {
            if (MsgBoxW == null) return;
            MsgBoxShowCancelButton = false;
            var rs = await MsgBoxW.ShowAsync(mesaj, baslik);
        }
        public override async Task<bool> MesajSor(string mesaj, string baslik = "Onay") {
            if (MsgBoxW == null) return false;
            MsgBoxShowCancelButton = true;
            var rs = await MsgBoxW.ShowAsync(mesaj, baslik);
            return rs;
        }
    }
}
