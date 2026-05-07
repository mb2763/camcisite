using Microsoft.AspNetCore.Mvc; 
namespace ByUI.Controllers;
[Microsoft.AspNetCore.Mvc.Route("api/[controller]")]
[ApiController]
public partial class UploadController : ControllerBase
{
    protected string ContentRootPath { get; set; }
    public UploadController(IWebHostEnvironment hostingEnvironment)
    {
        ContentRootPath = hostingEnvironment.WebRootPath;
    }
    public string GetOrCreateUploadFolder()
    {
        var path = Path.Combine(ContentRootPath, "Reports");
        if (!Directory.Exists(path))
            Directory.CreateDirectory(path);
        return path;
    }
}
