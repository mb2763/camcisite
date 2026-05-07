using Microsoft.JSInterop;
using System.Net.Mail;
using System.Net;
using DevExpress.XtraReports.UI; 
using DevExpress.DataAccess.ObjectBinding;
using DevExpress.DataAccess.Json;

namespace ByUI.Services;

public enum RaporFormat
{
    Pdf,
    Xls,
    Xlsx,
    Csv,
    Docx,
    Html,
    Image,
    Rtf
}
public interface IMyReport
{
    string GetDosyaYolu(string raporAdi, string uzanti = "repx");
    string GetDosyaYoluEfaturaPdf(string raporAdi, string uzanti = "PDF");
    bool GetDosyaKontrol(string raporAdi, string uzanti = "repx");
    void Print(object data, string dosyayolu, string printName = "OneNote");
    Task DownloadAsync(IJSRuntime JsRuntime, RaporFormat format, object data, string dosyayolu, string indirilecekDosyaAdi = "Export");
    XtraReport GetReport(object data, string dosyayolu);
    public void SendMail(XtraReport report, string gonderen, string alicilar, string icerik, string smtpUserName, string smtpUserPassword, string host, int port, bool enablessl);
    Dictionary<string, object> GetDataSource(object data, string name);
    Dictionary<string, object> AddData(Dictionary<string, object> ds, object data, string name);
}

public class MyReport : IMyReport
{
    public MyReport()
    {

    }
    public string GetDosyaYolu(string raporAdi, string uzanti = "repx")
    {
        string yol = Path.Combine(Directory.GetCurrentDirectory(), $@"wwwroot/Reports/{raporAdi}.{uzanti}");
        return yol;
    }
    public string GetDosyaYoluEfaturaPdf(string raporAdi, string uzanti = "PDF") {
        string yol = Path.Combine(Directory.GetCurrentDirectory(), $@"wwwroot/efatura/{raporAdi}.{uzanti}");
        return yol;
    }
    public bool GetDosyaKontrol(string raporAdi, string uzanti = "repx")
    {
        //var path = Path.GetFullPath("wwwroot\\Images\\") + file.FileInfo.Name;
        string yol = Path.Combine(Directory.GetCurrentDirectory(), $@"wwwroot/Reports/{raporAdi}.{uzanti}");
        FileInfo file= new FileInfo(yol);
        if (file.Exists) {
            return true;
        } 
        return false;
    }



    public Dictionary<string, object> GetDataSource(object data, string name)
    {
        Dictionary<string, object> myds = new Dictionary<string, object>();
        var dt = AddData(myds, data, name);
        return dt;

    }
    public Dictionary<string, object> AddData(Dictionary<string, object> ds, object data, string name)
    {
        ObjectDataSource _ds = new ObjectDataSource();
        _ds.RebuildResultSchema();
        _ds.Name = name;
        _ds.DataSource = data;
        ds.Add(name, _ds);
        return ds;
    }

    public void Print(object data, string dosyayolu, string printName = "")
    {
        XtraReport r = XtraReport.FromFile(dosyayolu);
        r.DataSource = data;
        r.CreateDocument();
        // r.Print("OneNote");
        r.Print(printName);
    }
    public XtraReport GetReport(object data, string dosyayolu)
    {
        XtraReport r = XtraReport.FromFile(dosyayolu);
        r.DataSource = data;
        r.CreateDocument();
        return r;
    }
    public XtraReport GetReport(JsonDataSource data, string dosyayolu)
    {
        XtraReport r = XtraReport.FromFile(dosyayolu);
        r.DataSource = data;
        r.CreateDocument();
        return r;
    }
    public async Task DownloadAsync(IJSRuntime JsRuntime, RaporFormat format, object data, string dosyayolu, string indirilecekDosyaAdi = "Export")
    {
        XtraReport r = XtraReport.FromFile(dosyayolu);
        r.DataSource = data;
        r.CreateDocument();

        using (MemoryStream fs = new MemoryStream())
        {
            if (format == RaporFormat.Pdf)
                r.ExportToPdf(fs);
            else if (format == RaporFormat.Xlsx)
                r.ExportToXlsx(fs);
            else if (format == RaporFormat.Docx)
                r.ExportToDocx(fs);
            else if (format == RaporFormat.Html)
                r.ExportToHtml(fs);
            else if (format == RaporFormat.Xls)
                r.ExportToXls(fs);
            else if (format == RaporFormat.Csv)
                r.ExportToCsv(fs);
            else if (format == RaporFormat.Image)
                r.ExportToImage(fs);
            else if (format == RaporFormat.Docx)
                r.ExportToRtf(fs);
            byte[] exportedFileBytes = fs.ToArray();
            string myExportString = Convert.ToBase64String(exportedFileBytes);
            using var streamRef = new DotNetStreamReference(stream: fs);
            await JsRuntime.InvokeVoidAsync("downloadFileClientSide", myExportString, format.ToString(), "text/plain", indirilecekDosyaAdi + "." + format.ToString());
        }




    }

  
    /// <summary>
    /// 
    /// </summary>
    /// <param name="report"></param>
    /// <param name="gonderen"></param>
    /// <param name="alicilar">"recipient1@example.com, recipient2@example.com, recipient3@example.com"</param>
    /// <param name="smtpUserName"></param>
    /// <param name="smtpUserPassword"></param>
    /// <param name="host"></param>
    /// <param name="port"></param>
    /// <param name="enablessl"></param>
    public void SendMail(XtraReport report, string gonderen, string alicilar, string icerik,
        string smtpUserName, string smtpUserPassword, string host, int port, bool enablessl)
    {
        string SmtpHost = host;
        int SmtpPort = port;
        if (string.IsNullOrEmpty(SmtpHost) || SmtpPort == -1)
        {
            System.Diagnostics.Debug.WriteLine("Please configure the SMTP server settings.");
            return;
        } 
        string SmtpUserName = smtpUserName;
        string SmtpUserPassword = smtpUserPassword;

        using (var smtpClient = new SmtpClient(SmtpHost, SmtpPort))
        {
            smtpClient.DeliveryMethod = SmtpDeliveryMethod.Network;
            smtpClient.EnableSsl = enablessl;

            if (!string.IsNullOrEmpty(SmtpUserName))
            {
                smtpClient.Credentials = new NetworkCredential(SmtpUserName, SmtpUserPassword);
            }
            using (MailMessage message = report.ExportToMail(gonderen, alicilar, icerik))
            {
                smtpClient.Send(message);
            }
        }
    }

}

// program.cs eklenecek
// builder.Services.AddDevExpressServerSideBlazorReportViewer(); 
// app.UseDevExpressServerSideBlazorReportViewer();

//  hosta eklenecek 

//<script>
//    function downloadFileClientSide(file, mycontentType, myfiletype, myfilename)
//{
//    contentType = "application/" + mycontentType;
//    var sliceSize = 1024;
//    var byteCharacters = atob(file);
//    var bytesLength = byteCharacters.length;
//    var slicesCount = Math.ceil(bytesLength / sliceSize);
//    var byteArrays = new Array(slicesCount);

//    for (var sliceIndex = 0; sliceIndex < slicesCount; ++sliceIndex)
//    {
//        var begin = sliceIndex * sliceSize;
//        var end = Math.min(begin + sliceSize, bytesLength);

//        var bytes = new Array(end - begin);
//        for (var offset = begin, i = 0; offset < end; ++i, ++offset)
//        {
//            bytes[i] = byteCharacters[offset].charCodeAt(0);
//        }
//        byteArrays[sliceIndex] = new Uint8Array(bytes);
//    }
//    var blob = new Blob(byteArrays, { type: contentType });
//        var a = window.document.createElement("a");
//a.href = window.URL.createObjectURL(blob, { type: myfiletype  });
//a.download = myfilename;
//document.body.appendChild(a);
//a.click();
//document.body.removeChild(a);
//    }
//    window.downloadFileFromStream = async (fileName, contentStreamReference) => {
//        const arrayBuffer = await contentStreamReference.arrayBuffer();
//        const blob = new Blob([arrayBuffer]);
//        const url = URL.createObjectURL(blob);
//        const anchorElement = document.createElement("a");

//        anchorElement.href = url;
//        anchorElement.download = fileName ?? "";
//        anchorElement.click();
//        anchorElement.remove();
//        URL.revokeObjectURL(url);
//    }
//</ script >
