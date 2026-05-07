
using By.Entities.Sysmond;
using DevExpress.Blazor;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using By.Entities.Fatura;
namespace ByUI.Pages.Faturalar {
    public partial class Pag_AlisFaturaList {

        private async Task BaglaData() {
            LoadPanelGoster = true;
            string sql = Fatura.fatListSql;
            var sor =" " + SorguAyarla();
            sql += sor;
            var rs = await ApiDb.GetDbDataListZip<Fatura>(sql);
            if (!rs.Success) {
                MesajHataToast(rs.Message);
                LoadPanelGoster = false;
                return;
            }
            hareketList?.Clear();
            hareketList = null;
            RamTemizle(this);
            hareketList = rs.Data.ToList();
            kayitSayisi = hareketList.Count;

        
            await Task.Delay(100);
            IsLoaded = false;
            LoadPanelGoster = false;
            this.StateHasChanged();
        }

        private string SorguAyarla() {
            string sql = $"  ";
            return sql + SorguAyarlaGenel() + " " + SorguAyarlaTarih() + " ";
        }
        private string SorguAyarlaGenel() {
            string sql = "";
            if (Ara != null && !string.IsNullOrEmpty(Ara)) {
                sql = sql + $" and (ACTNAME Like('%{Ara}%') or DEPOTNAME Like('%{Ara}%') or ACTNO = '{Ara}'   or RECEIPTNO = '{Ara}'     )";
            }
            return sql;
        }
        private string SorguAyarlaTarih() {
            string sql = "";
            if (Tarih1 != null) {
                string? t = Tarih1?.ToString("yyyy-MM-dd");
                sql = sql + $" and Cast(TRANSDATE as Date) >='{t}'";
            }
            if (Tarih2 != null) {
                string? t = Tarih2?.ToString("yyyy-MM-dd");
                sql = sql + $" and Cast(TRANSDATE  as Date) <='{t}'";
            }
            return sql;
        }
        private void Grid_FocusedRowChanged(GridFocusedRowChangedEventArgs e) {
            if (e.DataItem != null) {
                aktifModel = (Fatura)e.DataItem;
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
            Nav.NavigateTo("Alis-Fatura-Ekle?EvrakId=" + aktifModel.FisId, false);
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
                    //BtnDuzenle_Click();
                }
            } else { sonClick = DateTime.Now; }
        }
        [Parameter]
        public string Sorgu { get; set; } = "";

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
        #endregion
    }
}
