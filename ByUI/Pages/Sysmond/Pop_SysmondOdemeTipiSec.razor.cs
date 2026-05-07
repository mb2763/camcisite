using By.Entities.Sysmond;
using DevExpress.Blazor;
using Microsoft.AspNetCore.Components.Web;

namespace ByUI.Pages.Sysmond {
    public partial class Pop_SysmondOdemeTipiSec {
        public async Task ShowForm() {

            AcilisBitti = false;
            ShowPopup = true;
            Ara = "";
            await Task.Delay(300);
            AcilisBitti = true;
            this.StateHasChanged();
            }
        private async Task BaglaData() {
            LoadPanelGoster = true;
            hareketList?.Clear();
            hareketList = null;
            RamTemizle(this);
            hareketList = new List<OdemeTipSecModel>();
            hareketList.Add(new OdemeTipSecModel() { OdemeTipi = "Nakit" });
            hareketList.Add(new OdemeTipSecModel() { OdemeTipi = "Kart" });
            hareketList.Add(new OdemeTipSecModel() { OdemeTipi = "Çek" });
             kayitSayisi = hareketList.Count;
            await Task.Delay(100);
            IsLoaded = false;
            LoadPanelGoster = false;
            this.StateHasChanged();
            }

       

        private void Grid_FocusedRowChanged(GridFocusedRowChangedEventArgs e) {
            if (e.DataItem != null) {
                aktifModel = (OdemeTipSecModel)e.DataItem;
                } else {
                }
            }
        private async void BtnAra_Click() {
            await BaglaData();
            }
      

        private async void TxtAra_KeyDown(KeyboardEventArgs e) {
            if (e.Key == "Enter" || e.Key == "F2" || e.Key == "NumpadEnter") {
                await BaglaData();
                }
            }
        private void Grid_RowClick(GridRowClickEventArgs e) {
            Row_Click();
            }
        private void Grid_CustomizeElement(GridCustomizeElementEventArgs e) {
            }
        private void Grid_RowDoubleClick(GridRowClickEventArgs e) {
            //  ModelSec();
            }
        /**/
        #region Sabit
        DateTime? sonClick = null;
        TimeSpan? msec; double? fark = 0;
        private void Row_Click() {
            if (sonClick != null) {
                msec = DateTime.Now - sonClick;
                fark = msec?.TotalMilliseconds;
                sonClick = DateTime.Now;
                if (fark > 100 && fark < 700) {
                    ModelSec();
                    }
                } else { sonClick = DateTime.Now; }
            }
        #endregion
        private bool disposedValue;
        protected override void Dispose(bool disposing) {
            if (!disposedValue) {
                if (disposing) {
                    hareketList?.Clear();
                    hareketList = new();
                    }
                disposedValue = true;
                }
            }
        }
    }
 
