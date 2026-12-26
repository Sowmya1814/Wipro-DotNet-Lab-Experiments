using Microsoft.AspNetCore.Mvc;

namespace ConfigurationAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FeaturesController : ControllerBase
    {
        private readonly IConfiguration _configuration;

        public FeaturesController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        [HttpGet("status")]
        public IActionResult GetFeatureStatus()
        {
            bool isEnabled = _configuration
                .GetValue<bool>("FeatureFlags:PremiumReports");

            return Ok(new
            {
                Feature = "PremiumReports",
                Enabled = isEnabled,
                Status = isEnabled ? "ON" : "OFF"
            });
        }

        [HttpGet("premium-report")]
        public IActionResult GetPremiumReport()
        {
            bool isEnabled = _configuration
                .GetValue<bool>("FeatureFlags:PremiumReports");

            if (!isEnabled)
            {
                return StatusCode(403, new
                {
                    Message = "Premium Reports feature is disabled."
                });
            }

            return Ok(new
            {
                Message = "Premium Reports feature is enabled.",
                Report = new
                {
                    TotalProducts = 150,
                    TotalOrders = 85,
                    Revenue = 125000
                }
            });
        }
    }
}