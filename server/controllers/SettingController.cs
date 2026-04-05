using Microsoft.AspNetCore.Mvc;
using WorkZenApi.Services;
using MongoDB.Driver;

namespace WorkZenApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SettingController : ControllerBase
    {
        private readonly MongoDbService _mongo;
        public SettingController(MongoDbService mongo) { _mongo = mongo; }

        [HttpPut("change-password")]
        public IActionResult ChangePassword([FromBody] PasswordChangeRequest req)
        {
            var user = _mongo.Users.Find(u => u.Id == req.UserId).FirstOrDefault();
            if (user == null) return NotFound(new { success = false, error = "User not found" });
            if (user.Password != req.OldPassword) return BadRequest(new { success = false, error = "Old password incorrect" });
            var update = Builders<WorkZenApi.Models.User>.Update.Set(u => u.Password, req.NewPassword);
            _mongo.Users.UpdateOne(u => u.Id == req.UserId, update);
            return Ok(new { success = true });
        }

        public class PasswordChangeRequest { public string UserId { get; set; } = null!; public string OldPassword { get; set; } = null!; public string NewPassword { get; set; } = null!; public string ConfirmPassword { get; set; } = null!; }
    }
}
