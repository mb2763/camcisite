using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using By.Business.Dosyalar;
using By.Entities.Dosyalar;
using System.Net.Http.Headers;
namespace ByUI.Controllers;
[AllowAnonymous]
[Microsoft.AspNetCore.Mvc.Route("[controller]")]
[ApiController]
[Route("api/[controller]/[action]")]
public class DosyaController : ControllerBase {
    protected string ContentRootPath { get; set; }
    protected IDosyaService srv { get; set; }
    public DosyaController(IWebHostEnvironment hostingEnvironment, IDosyaService _srv) {
        ContentRootPath = hostingEnvironment.WebRootPath;
        srv = _srv;
    }
     
    [AllowAnonymous]
    [HttpGet]
    public async Task<ActionResult> BaglantiTest() {
        var rs = await srv.GetCount();
        if (!rs.Success) {
            return new ObjectResult(rs.Message) { StatusCode = 500 };
        }
        return new OkObjectResult(rs.Data) { StatusCode = 200 };
    } 
    [AllowAnonymous]
    [HttpGet]
    public async Task<ActionResult> DosyaList() {

        var rs = await srv.GetDosyaList();
        if (!rs.Success) {
            return new ObjectResult(rs.Message) { StatusCode = 500 };
        }
        return new OkObjectResult(rs.Data) { StatusCode = 200 };
    }

    [AllowAnonymous]
    [HttpPost]
    public async Task<ActionResult> SaveDosya(Dosya dosya) {
        var rs = await srv.DosyaKaydet(dosya);
        if (!rs.Success) {
            return new ObjectResult(rs.Message) { StatusCode = 500 };
        }
        return new OkObjectResult(rs.Data) { StatusCode = 200 };
    }
    [AllowAnonymous]
    [HttpPost]
    public async Task<ActionResult> SaveDosyaList(List<Dosya> dosyalar) {
        var rs = await srv.DosyaKaydetList(dosyalar);
        if (!rs.Success) {
            return new ObjectResult(rs.Message) { StatusCode = 500 };
        }
        return new OkObjectResult(rs.Data) { StatusCode = 200 };
    }

    //[HttpPost("[action]")]
    [AllowAnonymous]
    [HttpPost]
    public ActionResult UploadFile(IFormFile myFile) {

        try {
            string fileName = myFile.FileName;
            var path = GetOrCreateUploadFolder();
            using (var fileStream = System.IO.File.Create(Path.Combine(path, myFile.FileName))) {
                myFile.CopyTo(fileStream);
            }
        } catch (Exception ex) {
            return new ObjectResult(ex.Message) { StatusCode = 500 };
        }
        return new OkObjectResult("Ok") { StatusCode = 200 };
    }

    public string GetOrCreateUploadFolder() {
        var path = Path.Combine(ContentRootPath, "efatura");
        if (!Directory.Exists(path))
            Directory.CreateDirectory(path);
        return path;
    }

    [AllowAnonymous]
    [HttpPost]
    public async Task<IActionResult> UploadFile2(IFormFile file) {
        if (file == null || file.Length == 0)
            return BadRequest("No file uploaded.");

        var folderName = "Uploads"; //Path.Combine("Uploads", "Files");
        var pathToSave = Path.Combine(Directory.GetCurrentDirectory(), folderName);
        if (file.Length > 0) {
            var t = DateTime.Now;
            var ek = t.Year.ToString() + t.Month.ToString().PadLeft(2, '0') + t.Day.ToString().PadLeft(2, '0') +
                t.Hour.ToString().PadLeft(2, '0') + t.Minute.ToString().PadLeft(2, '0') + t.Second.ToString().PadLeft(2, '0') + t.Millisecond.ToString().PadLeft(4, '0');

            var fname = ContentDispositionHeaderValue.Parse(file.ContentDisposition).FileName.Trim('"');
            System.IO.FileInfo ff = new System.IO.FileInfo(fname);
            string uzanti = ff.Extension;
            var fileName = ek + "_" + fname.Replace(uzanti, "") + uzanti;

            var fullPath = Path.Combine(pathToSave, fileName);
            var dbPath = Path.Combine(folderName, fileName);
            using (var stream = new FileStream(fullPath, FileMode.Create)) {
                await file.CopyToAsync(stream);
            }
 
            return Ok(new { fileName });
        } else {
            return BadRequest();
        }

    }
      
    [HttpGet] 
    public async Task<IActionResult> GetFileList() {
        try {
            var folderName = "Uploads"; // Path.Combine("Uploads", "Files");
            var path = Path.Combine(Directory.GetCurrentDirectory(), folderName);
            var files1 = GetFiles(path);
            var files2 = OrderByCreation(files1);
            return Ok(files2);

        } catch (Exception) {
            return NotFound();
        }
    }

    
    [HttpGet] 
    public async Task<IActionResult> GetFileByName(string name) {
        var folderName = "Uploads"; // Path.Combine("Uploads", "Files");
        var path = Path.Combine(Directory.GetCurrentDirectory(), folderName, name);
        if (System.IO.File.Exists(path)) {
            return File(System.IO.File.OpenRead(path), "application/octet-stream", Path.GetFileName(path));
        }
        return NotFound();
    }

    /*    */
    static List<FileInfo> GetFiles(string path, bool recursive = false) {
        List<FileInfo> files = new List<FileInfo>();
        DirectoryInfo di = new DirectoryInfo(path);
        files.AddRange(di.GetFiles());
        if (recursive) {
            var directories = di.GetDirectories();
            if (directories.Length > 0)
                foreach (var dir in directories)
                    files.AddRange(GetFiles(dir.FullName, true));
        }
        return files;
    }

    static List<string> OrderByCreation(List<FileInfo> files, bool descend = false) {
        IOrderedEnumerable<FileInfo> orderedfiles = null;
        orderedfiles = descend
            ? files.OrderByDescending(item => item.CreationTime)
            : files.OrderBy(item => item.CreationTime);
        return orderedfiles.Select(item => item.Name).ToList();
    }
     
}
