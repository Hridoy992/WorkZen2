using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;
using WorkZenApi.Models;
using WorkZenApi.Services;

namespace WorkZenApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AttendanceController : ControllerBase
    {
        private readonly MongoDbService _mongo;
        public AttendanceController(MongoDbService mongo) { _mongo = mongo; }

        [HttpGet]
        public IActionResult GetAll()
        {
            var attendance = _mongo.Attendance.Find(_ => true).ToList();
            var list = attendance.Select(a => new {
                _id = a.Id,
                employeeId = _mongo.Employees.Find(e => e.Id == a.EmployeeId).FirstOrDefault()?.EmployeeId,
                status = a.Status
            }).ToList();
            return Ok(new { success = true, attendance = attendance });
        }

        [HttpPut("update/{employeeId}")]
        public IActionResult UpdateByEmployeeId(string employeeId, [FromBody] StatusRequest req)
        {
            var emp = _mongo.Employees.Find(e => e.EmployeeId == employeeId).FirstOrDefault();
            if (emp == null) return NotFound(new { success = false, error = "Employee not found" });
            var today = DateTime.UtcNow.Date;
            var existing = _mongo.Attendance.Find(a => a.EmployeeId == emp.Id && a.Date == today).FirstOrDefault();
            if (existing != null)
            {
                var update = Builders<Attendance>.Update.Set(a => a.Status, req.Status);
                _mongo.Attendance.UpdateOne(a => a.Id == existing.Id, update);
            }
            else
            {
                var att = new Attendance { EmployeeId = emp.Id, Date = today, Status = req.Status };
                _mongo.Attendance.InsertOne(att);
            }
            return Ok(new { success = true });
        }

        [HttpGet("report")]
        public IActionResult Report(int limit = 5, int skip = 0, string? date = null)
        {
            var query = _mongo.Attendance.Find(_ => true);
            if (!string.IsNullOrEmpty(date))
            {
                if (DateTime.TryParse(date, out var target))
                {
                    query = _mongo.Attendance.Find(a => a.Date == target.Date);
                }
            }
            var list = query.Skip(skip).Limit(limit).ToList();
            var grouped = list.GroupBy(a => a.Date.ToString("yyyy-MM-dd")).ToDictionary(
                g => g.Key,
                g => g.Select(a => {
                    var emp = _mongo.Employees.Find(e => e.Id == a.EmployeeId).FirstOrDefault();
                    var user = emp != null ? _mongo.Users.Find(u => u.Id == emp.UserId).FirstOrDefault() : null;
                    var dep = emp != null ? _mongo.Departments.Find(d => d.Id == emp.Department).FirstOrDefault() : null;
                    return new {
                        employeeId = emp?.EmployeeId,
                        employeeName = user?.Name,
                        departmentName = dep?.Dep_name,
                        status = a.Status
                    };
                }).ToList()
            );
            return Ok(new { success = true, groupData = grouped });
        }

        public class StatusRequest { public string Status { get; set; } = null!; }
    }
}
