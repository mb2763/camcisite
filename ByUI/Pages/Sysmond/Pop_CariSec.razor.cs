using By.Business.Plasiyer;
using By.Entities.Sysmond;
using DevExpress.Blazor;
using DevExpress.CodeParser;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using System.Threading.Tasks;
namespace ByUI.Pages.Sysmond {


    public partial class Pop_CariSec {
        [Inject] ICariService CariSrv { get; set; }

        public async Task ShowForm(string sorguEk = "") {
            SorguEk = sorguEk.Trim();
            AcilisBitti = false;
            ShowPopup = true;
            Ara = "";
            GetYetkiler();

            await Task.Delay(300);
            AcilisBitti = true;
            this.StateHasChanged();
            }
        // Local FaturaRaporDB CariHesap tablosundan arama.
        // PlasiyerWebConnect Mikro'dan veriyi local'e aktarir.
        private async Task BaglaData() {
            LoadPanelGoster = true;
            try {
                hareketList?.Clear();
                hareketList = null;
                RamTemizle(this);
                hareketList = await CariSrv.AraCariModelList(Ara, 100);
                kayitSayisi = hareketList.Count;
            }
            catch (Exception ex) {
                MesajHataToast("Cari yüklenemedi: " + ex.Message);
            }
            finally {
                await Task.Delay(100);
                IsLoaded = false;
                LoadPanelGoster = false;
                this.StateHasChanged();
            }
            }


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
        private string SorguAyarla() {
            string sql = SorguAyarlaGenel();
            string orderby = $" ORDER BY  CARI_UNVAN  Asc ";
            return sql +" " + orderby;
            }
        private string SorguAyarlaGenel() {
            string sql = "";
            if (Ara != null && !string.IsNullOrEmpty(Ara)) {
                sql = sql + $" and (CARI_KODU Like('%{Ara}%') or CARI_UNVAN Like('%{Ara}%')     )";
                }
        
            return sql + " " +   SorguEk;
            }
        private string SorguAyarlaTarih() {
            string sql = "";
            //if (sorguTrh1 != null) {   string? t = Tarih1?.ToString("yyyy-MM-dd"); sql = sql + $" and Cast(FT.TARIHI as Date) >='{t}'"; }
            //if (sorguTrh2 != null) { string? t = Tarih2?.ToString("yyyy-MM-dd"); sql = sql + $" and Cast(FT.TARIHI  as Date) <='{t}'"; }
            return sql;
            }

        private void Grid_FocusedRowChanged(GridFocusedRowChangedEventArgs e) {
            if (e.DataItem != null) {
                aktifModel = (CariModel)e.DataItem;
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
            // ModelSec();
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
        }
    }
