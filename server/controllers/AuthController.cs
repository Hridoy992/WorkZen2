using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using MongoDB.Driver;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using WorkZenApi.Models;
using WorkZenApi.Services;

namespace WorkZenApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly MongoDbService _mongo;
        private readonly IConfiguration _config;

        public AuthController(MongoDbService mongo, IConfiguration config)
        {
            _mongo = mongo;
            _config = config;
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginRequest req)
        {
            var user = _mongo.Users.Find(u => u.Email == req.Email).FirstOrDefault();
            if (user == null || user.Password != req.Password)
                return BadRequest(new { success = false, error = "Invalid credentials" });

            var token = GenerateJwt(user);
            return Ok(new { success = true, user, token });
        }

        [HttpGet("verify")]
        [Microsoft.AspNetCore.Authorization.Authorize]
        public IActionResult Verify()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null) return Unauthorized(new { success = false, error = "Invalid token" });
            var user = _mongo.Users.Find(u => u.Id == userIdClaim.Value).FirstOrDefault();
            if (user == null) return Unauthorized(new { success = false, error = "User not found" });
            return Ok(new { success = true, user });
        }

        private string GenerateJwt(User user)
        {
            var jwtSection = _config.GetSection("Jwt");
            var key = jwtSection.GetValue<string>("Key");
            var issuer = jwtSection.GetValue<string>("Issuer");
            var audience = jwtSection.GetValue<string>("Audience");

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id ?? ""),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Name, user.Name),
                new Claim(ClaimTypes.Role, user.Role)
            };

            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key ?? string.Empty));
            var creds = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);
            var token = new JwtSecurityToken(issuer, audience, claims, expires: DateTime.Now.AddMinutes(1440), signingCredentials: creds);
            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        public class LoginRequest { public string Email { get; set; } = null!; public string Password { get; set; } = null!; }
    }
}
