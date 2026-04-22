using BuildMeta.Api.Models;
using Microsoft.AspNetCore.Mvc;

namespace BuildMeta.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BuildingController : ControllerBase
    {

        [HttpGet("info")]
        public ActionResult<BuildingDto> GetINfo()
        {
            var result = new BuildingDto
            {
                Age = 3,
                StartDate = DateTime.UtcNow
            };

            return Ok(result);
        }

        [HttpPost("calc")]
        public ActionResult<decimal> Calc([FromBody] decimal weightInGram)
        {
            var unitPrice = 1234567m;
            var total = unitPrice * weightInGram;
            return Ok(total);
        }
    }
}
