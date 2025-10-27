
using Microsoft.AspNetCore.Mvc;
using System.Reflection;

namespace MarkaziaUpload.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class HomeController : Controller
    {
        [HttpGet("/AllAPIsList")]
        public async Task<IActionResult> allapislist()
        {
            var controllerTypes = AppDomain.CurrentDomain.GetAssemblies()
                .Where(a => !a.IsDynamic && !string.IsNullOrEmpty(a.Location))
                .SelectMany(a =>
                {
                    try
                    {
                        return a.GetTypes();
                    }
                    catch (ReflectionTypeLoadException ex)
                    {
                        return ex.Types.Where(t => t != null);
                    }
                })
                .Where(t => t.IsClass &&
                            !t.IsAbstract &&
                            typeof(Controller).IsAssignableFrom(t) &&
                            t.Name.EndsWith("Controller", StringComparison.OrdinalIgnoreCase))
                .ToList();

            var controllerNames = controllerTypes
                .Select(t => t.Name.Substring(0, t.Name.Length - "Controller".Length))
                .ToList();

            return Ok(controllerNames);
        }
    }
}