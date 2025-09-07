using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UserService.Models;
using UserService.Services;

namespace UserService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;
        public UsersController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterRequest request)
        {
            var user = await _userService.RegisterAsync(request);
            if (user == null) return BadRequest("Username or email already exists.");
            return Ok(new { user.Username, user.Email, user.FullName });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginRequest request)
        {
            var token = await _userService.LoginAsync(request);
            if (token == null) return Unauthorized();
            return Ok(new { token });
        }

        [Authorize]
        [HttpGet("profile")]
        public async Task<IActionResult> Profile()
        {
            var username = User.Identity?.Name ?? User.FindFirst("sub")?.Value;
            if (username == null) return Unauthorized();
            var profile = await _userService.GetProfileAsync(username);
            if (profile == null) return NotFound();
            return Ok(profile);
        }
    }
}