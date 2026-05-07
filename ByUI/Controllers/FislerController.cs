using By.Business.Faturalar;
using By.Entities.Faturalar;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ByUI.Controllers;
[AllowAnonymous]
[Microsoft.AspNetCore.Mvc.Route("[controller]")]
[ApiController]
[Route("api/[controller]/[action]")]
public class FislerController : ControllerBase {
    protected IFisService srv { get; set; }
    public FislerController(IFisService _srv) {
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

        var rs = await srv.GetFisList();
        if (!rs.Success) {
            return new ObjectResult(rs.Message) { StatusCode = 500 };
        }
        return new OkObjectResult(rs.Data) { StatusCode = 200 };
    }
    [AllowAnonymous]
    [HttpGet]
    public async Task<ActionResult> FaturaListByTarih(DateTime? bastarih, DateTime? bittarih) {

        var rs = await srv.GetFisListByTarih(bastarih, bittarih);
        if (!rs.Success) {
            return new ObjectResult(rs.Message) { StatusCode = 500 };
        }
        return new OkObjectResult(rs.Data) { StatusCode = 200 };
    }
    [AllowAnonymous]
    [HttpGet]
    public async Task<ActionResult> SmsGonderilmeyenList(DateTime? bastarih, DateTime? bittarih) {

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
    public async Task<ActionResult> SaveFatura(Fis  fatura) {
        var rs = await srv.FisKaydet(fatura);
        if (!rs.Success) {
            return new ObjectResult(rs.Message) { StatusCode = 500 };
        }
        return new OkObjectResult(rs.Data) { StatusCode = 200 };
    }
    [AllowAnonymous]
    [HttpPost]
    public async Task<ActionResult> SaveFaturaList(List<Fis> faturalar) {
        var rs = await srv.FisKaydetList(faturalar);
        if (!rs.Success) {
            return new ObjectResult(rs.Message) { StatusCode = 500 };
        }
        return new OkObjectResult(rs.Data) { StatusCode = 200 };
    }
    [AllowAnonymous]
    [HttpPost]
    public async Task<ActionResult> SaveFaturaModel(FisModel fatura) {
        var rs = await srv.FisModelKaydet(fatura);
        if (!rs.Success) {
            return new ObjectResult(rs.Message) { StatusCode = 500 };
        }
        return new OkObjectResult(rs.Data) { StatusCode = 200 };
    }
    [AllowAnonymous]
    [HttpPost]
    public async Task<ActionResult> SaveFaturaModelList(List<FisModel> faturalar) {
        var rs = await srv.FisModelKaydetList(faturalar);
        if (!rs.Success) {
            return new ObjectResult(rs.Message) { StatusCode = 500 };
        }
        return new OkObjectResult(rs.Data) { StatusCode = 200 };
    }
    [AllowAnonymous]
    [HttpPost]
    public async Task<ActionResult> SetTumSmsGonderildi() {
        var rs = await srv.SetTumFislerSmsGonderildi();
        if (!rs.Success) {
            return new ObjectResult(rs.Message) { StatusCode = 500 };
        }
        return new OkObjectResult(rs.Data) { StatusCode = 200 };
    }
    [AllowAnonymous]
    [HttpPost]
    public async Task<ActionResult> SetSmsGonderildi(string firma, long blkodu) {
        var rs = await srv.SetFisSmsGonderildi(firma, blkodu);
        if (!rs.Success) {
            return new ObjectResult(rs.Message) { StatusCode = 500 };
        }
        return new OkObjectResult(rs.Data) { StatusCode = 200 };
    }
    [AllowAnonymous]
    [HttpPost]
    public async Task<ActionResult> SetSmsGonderilmedi(string firma, long blkodu) {
        var rs = await srv.SetFisSmsGonderilmedi(firma, blkodu);
        if (!rs.Success) {
            return new ObjectResult(rs.Message) { StatusCode = 500 };
        }
        return new OkObjectResult(rs.Data) { StatusCode = 200 };
    }
}
