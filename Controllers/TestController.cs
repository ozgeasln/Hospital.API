using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Hospital.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TestController : ControllerBase
    {
        [HttpGet]

        [Authorize]
        public IActionResult GetSecretData()
        {
            return Ok(new
            {
                message = "Token doğrulandı 😎"
            });
        }
    }
}