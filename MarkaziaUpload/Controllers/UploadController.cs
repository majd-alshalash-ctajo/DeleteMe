using MarkaziaUpload.Services;
using Microsoft.AspNetCore.Mvc;

namespace MarkaziaUpload.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class UploadController : Controller
    {
        private readonly IUpload _upload;

        public UploadController(IUpload upload)
        {
            _upload = upload;
        }
        public class UploadRequest
        {
            [FromForm(Name = "File")]
            public IFormFile File { get; set; }

            [FromForm(Name = "Path")]
            public string Path { get; set; }
            [FromForm(Name = "Name")]
            public string Name { get; set; }
        }

        [HttpPost]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> Upload([FromForm] UploadRequest request)
        {
            //await authentication.AuthenticateAsync("", "", "", Action: "CanAdd", PathUpload: request.Path);//auth here 
            if (request.File == null || request.File.Length == 0)
                return BadRequest("File not provided");

            var tempPath = Path.GetTempFileName();
            await using (var stream = new FileStream(tempPath, FileMode.Create))
            {
                await request.File.CopyToAsync(stream);
            }

            var url = await _upload.UploadAsync(tempPath, request.Name, request.Path, request.File.ContentType);

            System.IO.File.Delete(tempPath);

            return Ok(new { url });
        }
    }
}
