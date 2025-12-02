using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Test.Core.Models;
using Test.Core.Services;

namespace Test.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly UserService _userService;
        private readonly AuthService _authService;

        public AuthController(UserService userService, AuthService authService)
        {
            _userService = userService;
            _authService = authService;
        }

        [HttpPost("login")]

        public async Task<IActionResult> Login([FromBody] Login model)
        {
            var user = await _userService.Authenticate(model.Email, model.Password);

            if (user == null)
            {

                return Unauthorized(new { Message = "Credenciales inválidas" });
            }

            var token = _authService.GenerateJwtToken(user);
            return Ok(new
            {
                Token = token,
                Message = "Inicio de sesión exitoso"
            });
        }
    }
}
