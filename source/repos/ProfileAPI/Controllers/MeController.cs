using Microsoft.AspNetCore.Mvc;
using ProfileAPI.Interfaces;
using ProfileAPI.Models;

namespace ProfileAPI.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class MeController : ControllerBase
    {
        private readonly ICatFactService _catFactService;
        public MeController(ICatFactService catFactService)
        {
            _catFactService = catFactService;
        }

        [HttpGet]
        public async Task<ActionResult<UserProfileResponse>> GetProfile()
        {
            var fact = await _catFactService.GetRandomCatFactAsync();
            var response = new UserProfileResponse
            {
                Status = "success",
                user = new User
                {
                    Email = "adeoyelukman08@gmail.com",
                    Name = "Lukman Adeoye",
                    Stack = "C# / ASP.NET Core"
                },
                Timestamp = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ss.fffZ"),
                Fact = fact
            };
            return Ok(response);
        }
    }
}
