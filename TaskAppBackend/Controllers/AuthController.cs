using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Globalization;
using System.ComponentModel.Design;
using TaskAppBackend.Data;
using TaskAppBackend.Models;
using Microsoft.VisualBasic;

namespace TaskAppBackend.Controllers
{

    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly DatabaseContext _context;

        public AuthController(DatabaseContext context)
        {
            _context = context;
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginRequest request)
        {
            var user = _context.Users.SingleOrDefault(u => u.Username == request.Username && u.Password == request.Password);
            if (user == null)
            {
                return Unauthorized(new { success = false, message = "Неправильный ник или пароль." });
            }
            DateTime dateTime = DateTime.Now;
            DateOnly date = DateOnly.FromDateTime(dateTime);
            return Ok(new { success = true, token = "mock-token", userId = user.UserId, username = user.Username, selectedDate = date });
        }

        [HttpPost("register")]
        public IActionResult Register([FromBody] RegisterRequest request)
        {
            if (_context.Users.Any(u => u.Username == request.Username))
            {
                return BadRequest(new { success = false, message = "Пользователь уже существует." });
            }
            var newUser = new User {Username = request.Username, Password = request.Password };
            _context.Users.Add(newUser);
            _context.SaveChanges();

            return Ok(new { success = true });
        }
    }

    public class LoginRequest
    {
        public string Username { get; set; }
        public string Password { get; set; }
    }

    public class RegisterRequest
    {
        public string Username { get; set; }
        public string Password { get; set; }
    }

}
