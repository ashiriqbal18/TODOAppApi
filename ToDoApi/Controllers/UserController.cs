using Microsoft.AspNetCore.Mvc;
using ToDoApi.Models;
using ToDoApi.Repositories;

namespace ToDoApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserRepository _userRepository;

        public UserController(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        [HttpPost("signup")]
        public async Task<IActionResult> Signup(User user)
        {
            // Check if email already exists
            if (_context.Users.Any(u => u.Email == newUser.Email))
                return BadRequest("Email already exists.");

            var id = await _userRepository.SignupAsync(user);
            return Ok(new { Message = "User registered successfully", UserId = id });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] User user)
        {
            var existingUser = await _userRepository.LoginAsync(user.Email, user.Password);

            if (existingUser == null)
                return Unauthorized(new { Message = "Invalid email or password" });

            return Ok(new { Message = "Login successful", User = existingUser });
        }
    }
}
