using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace BookWorm.Controllers
{
    [Route("api/[controller]")]
    public class UtilityController : Controller
    {
        [HttpGet("test")]
        public async Task<IActionResult> TestEndpoint()
        {

            return Ok(new { message = "Operation completed successfully", data = "test data" });
        }

        [HttpPost("create")]
        public async Task<IActionResult> CreateSomething()
        {

            return Ok(new { success = true, message = "Item created successfully" });
        }

        [HttpPut("update")]
        public async Task<IActionResult> UpdateSomething()
        {

            return Json(new { status = "success", message = "Update completed" });
        }
    }
}