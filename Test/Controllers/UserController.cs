using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Test.Core.Models;
using Test.Core.Services;

namespace Test.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class UserController : ControllerBase
    {
        private readonly UserService _userService;

        public UserController(UserService userService)
        {
            _userService = userService;
        }

        [HttpPost]
        public async Task<IActionResult> CreateUser([FromBody] User user)
        {
            try
            {
                var createdUser = await _userService.CreateUser(user);

                return StatusCode(201, createdUser);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = "Error al crear el usuario", Detail = ex.Message });
            }

        }
    }

}
