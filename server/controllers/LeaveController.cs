using Microsoft.AspNetCore.Mvc;
using WorkZenApi.Models;
using WorkZenApi.Services;
using MongoDB.Driver;
using System.Linq;

namespace WorkZenApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LeaveController : ControllerBase
    {
        private readonly MongoDbService _mongo;
        public LeaveController(MongoDbService mongo) { _mongo = mongo; }

        [HttpPost("add")]
        public IActionResult Add([FromBody] Leave leave)
        {
            _mongo.Leaves.InsertOne(leave);
            return Ok(new { success = true, leave });
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var leaves = _mongo.Leaves.Find(_ => true).ToList();
            return Ok(new { success = true, leaves });
        }

        [HttpGet("{id}/{role}")]
        public IActionResult ByUserOrAll(string id, string role)
        {
            if (role == "employee")
            {
                var leaves = _mongo.Leaves.Find(l => l.EmployeeId == id).ToList();
                return Ok(new { success = true, leaves });
            }
            var all = _mongo.Leaves.Find(_ => true).ToList();
            return Ok(new { success = true, leaves = all });
        }

        [HttpGet("detail/{id}")]
        public IActionResult Detail(string id)
        {
            var leave = _mongo.Leaves.Find(l => l.Id == id).FirstOrDefault();
            if (leave == null) return NotFound(new { success = false, error = "Not found" });
            // populate employee
            var emp = _mongo.Employees.Find(e => e.Id == leave.EmployeeId).FirstOrDefault();
            var user = emp != null ? _mongo.Users.Find(u => u.Id == emp.UserId).FirstOrDefault() : null;
            return Ok(new { success = true, leave = new { _id = leave.Id, employeeId = emp != null ? new { _id = emp.Id, employeeId = emp.EmployeeId, userId = user } : null, leave.LeaveType, leave.StartDate, leave.EndDate, leave.Reason, leave.Status } });
        }

        [HttpPut("{id}")]
        public IActionResult UpdateStatus(string id, [FromBody] StatusRequest req)
        {
            var update = Builders<Leave>.Update.Set(l => l.Status, req.Status);
            _mongo.Leaves.UpdateOne(l => l.Id == id, update);
            return Ok(new { success = true });
        }

        public class StatusRequest { public string Status { get; set; } = null!; }
    }
}
