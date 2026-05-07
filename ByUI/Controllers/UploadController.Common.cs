using Microsoft.AspNetCore.Mvc;

namespace ByUI.Controllers;

public partial class UploadController : ControllerBase
{
    [HttpPost("[action]")]
    public ActionResult UploadFile(IFormFile myFile)
    {
        try
        {
            string fileName = Request.Form["FileName"];
            var path = GetOrCreateUploadFolder();
            using (var fileStream = System.IO.File.Create(Path.Combine(path, myFile.FileName)))
            {
                myFile.CopyTo(fileStream);
            }
        }
        catch
        {
            Response.StatusCode = 400;
        }
        return   Ok("Okeydir");
    }
}
