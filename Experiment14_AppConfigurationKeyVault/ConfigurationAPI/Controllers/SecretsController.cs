using Microsoft.AspNetCore.Mvc;

namespace ConfigurationAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SecretsController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly IWebHostEnvironment _environment;

        public SecretsController(
            IConfiguration configuration,
            IWebHostEnvironment environment)
        {
            _configuration = configuration;
            _environment = environment;
        }

        [HttpGet("status")]
        public IActionResult GetSecretStatus()
        {
            if (!_environment.IsDevelopment())
            {
                return NotFound();
            }

            string? connectionString = _configuration
                .GetConnectionString("DefaultConnection");

            string? apiKey = _configuration["ExternalAPI:ApiKey"];

            return Ok(new
            {
                DatabaseConnectionConfigured =
                    !string.IsNullOrWhiteSpace(connectionString),

                ApiKeyConfigured =
                    !string.IsNullOrWhiteSpace(apiKey),

                Message = "Secret configuration verified without exposing values."
            });
        }
    }
}