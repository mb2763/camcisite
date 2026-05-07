namespace ByUI.Pages.BarkodOkuma {
    public partial class Pop_BarkodOku {
        public async Task ShowForm() {
            AcilisBitti = false;
            ShowPopup = true;
            Barkod = "";
            await Task.Delay(300); 
            AcilisBitti = true;
            this.StateHasChanged();
        }
    }
}
