using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using By.Business.Faturalar;
using By.Entities.Faturalar;

namespace ByUI.Controllers;
[AllowAnonymous]
[Microsoft.AspNetCore.Mvc.Route("[controller]")]
[ApiController]
[Route("api/[controller]/[action]")]
public class FaturaController : ControllerBase {
    protected IFaturaService srv { get; set; }
    public FaturaController(IFaturaService _srv) {
        srv = _srv;
    }
    [AllowAnonymous]
    [HttpGet]
    public async Task<ActionResult> BaglantiTest() {
        var rs = await srv.GetCount();
        if (!rs.Success) {
            return new ObjectResult(rs.Message) { StatusCode = 500 };
        }
        return new OkObjectResult(rs.Data.ToString()) { StatusCode = 200 };
    }

    [AllowAnonymous]
    [HttpGet]
    public async Task<ActionResult> FaturaListAll() {

        var rs = await srv.GetFaturaList();
        if (!rs.Success) {
            return new ObjectResult(rs.Message) { StatusCode = 500 };
        }
        return new OkObjectResult(rs.Data) { StatusCode = 200 };
    }
    [AllowAnonymous]
    [HttpGet]
    public async Task<ActionResult> FaturaListByTarih(DateTime? bastarih, DateTime? bittarih) {

        var rs = await srv.GetFaturaListByTarih(bastarih, bittarih);
        if (!rs.Success) {
            return new ObjectResult(rs.Message) { StatusCode = 500 };
        }
        return new OkObjectResult(rs.Data) { StatusCode = 200 };
    }

    [AllowAnonymous]
    [HttpGet]
    public async Task<ActionResult> SmsGonderilmeyenList(DateTime? bastarih,DateTime? bittarih) {

        var rs = await srv.GetSmsGonderilmeyenList(bastarih, bittarih);
        if (!rs.Success) {
            return new ObjectResult(rs.Message) { StatusCode = 500 };
        }
        return new OkObjectResult(rs.Data) { StatusCode = 200 };
    } 
   [AllowAnonymous]
    [HttpGet]
    public async Task<ActionResult> SmsGonderilenList(DateTime? bastarih, DateTime? bittarih) {

        var rs = await srv.GetSmsGonderilenList(bastarih, bittarih);
        if (!rs.Success) {
            return new ObjectResult(rs.Message) { StatusCode = 500 };
        }
        return new OkObjectResult(rs.Data) { StatusCode = 200 };
    } 
 

    [AllowAnonymous]
    [HttpPost]
    public async Task<ActionResult> SaveFatura(Fatura fatura) {
        var rs = await srv.FaturaKaydet(fatura);
        if (!rs.Success) {
            return new ObjectResult(rs.Message) { StatusCode = 500 };
        }
        return new OkObjectResult(rs.Data) { StatusCode = 200 };
    }
    [AllowAnonymous]
    [HttpPost]
    public async Task<ActionResult> SaveFaturaList(List<Fatura> faturalar) {
        var rs = await srv.FaturaKaydetList(faturalar);
        if (!rs.Success) {
            return new ObjectResult(rs.Message) { StatusCode = 500 };
        }
        return new OkObjectResult(rs.Data) { StatusCode = 200 };
    }
    [AllowAnonymous]
    [HttpPost]
    public async Task<ActionResult> SetTumSmsGonderildi( ) { 
        var rs = await srv.SetTumFaturalarSmsGonderildi();
        if (!rs.Success) {
            return new ObjectResult(rs.Message) { StatusCode = 500 };
        }
        return new OkObjectResult(rs.Data) { StatusCode = 200 };
    }
    [AllowAnonymous]
    [HttpPost]
    public async Task<ActionResult> SetSmsGonderildi(string firma,long blkodu) { 
        var rs = await srv.SetFaturaSmsGonderildi(firma,blkodu);
        if (!rs.Success) {
            return new ObjectResult(rs.Message) { StatusCode = 500 };
        }
        return new OkObjectResult(rs.Data) { StatusCode = 200 };
    }
    [AllowAnonymous]
    [HttpPost]
    public async Task<ActionResult> SetSmsGonderilmedi(string firma, long blkodu) {
        var rs = await srv.SetFaturaSmsGonderilmedi(firma, blkodu);
        if (!rs.Success) {
            return new ObjectResult(rs.Message) { StatusCode = 500 };
        }
        return new OkObjectResult(rs.Data) { StatusCode = 200 };
    }
}
