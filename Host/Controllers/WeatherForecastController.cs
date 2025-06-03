using Microsoft.AspNetCore.Mvc;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;

namespace Host.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class WeatherForecastController : ControllerBase
    {
        private static readonly string[] Summaries = new[]
        {
            "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
        };

        private readonly ILogger<WeatherForecastController> _logger;

        public WeatherForecastController(ILogger<WeatherForecastController> logger)
        {
            _logger = logger;
        }

        [HttpGet(Name = "GetWeatherForecast")]
        public IEnumerable<WeatherForecast> Get()
        {
            return Enumerable.Range(1, 5).Select(index => new WeatherForecast
            {
                Date = DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
                TemperatureC = Random.Shared.Next(-20, 55),
                Summary = Summaries[Random.Shared.Next(Summaries.Length)]
            })
            .ToArray();
        }
        [HttpPost("Upload")]
        public async Task<IActionResult> Upload([FromForm]  UploadLogoRequest upload)
        {
            var logo = upload.Logo;
            var logoFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images");
            if (!Directory.Exists(logoFolder))
            {
                Directory.CreateDirectory(logoFolder);
            }
            var extension = Path.GetExtension(logo.FileName);

            var fileName = $"{Guid.NewGuid()} {extension}";

            var filePath = Path.Combine(logoFolder, fileName);

            var logoUrl = $"/images/{fileName}";

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await logo.CopyToAsync(stream);
            }
            return Ok(logoUrl);
        }

    }
    public class UploadLogoRequest
    {
        [AllowNull]
        public IFormFile Logo { get; set; }
    }

}
