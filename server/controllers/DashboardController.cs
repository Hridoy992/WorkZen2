using Microsoft.AspNetCore.Mvc;
using WorkZenApi.Services;
using MongoDB.Driver;
using System.Linq;

namespace WorkZenApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DashboardController : ControllerBase
    {
        private readonly MongoDbService _mongo;
        public DashboardController(MongoDbService mongo) { _mongo = mongo; }

        [HttpGet("summary")]
        public IActionResult Summary()
        {
            var totalEmployees = _mongo.Employees.CountDocuments(_ => true);
            var totalDepartments = _mongo.Departments.CountDocuments(_ => true);
            var totalSalary = _mongo.Salaries.Find(_ => true).ToList().Sum(s => s.NetSalary);
            var leaves = _mongo.Leaves.Find(_ => true).ToList();
            var leaveSummary = new {
                appliedFor = leaves.Count,
                approved = leaves.Count(l => l.Status == "Approved"),
                pending = leaves.Count(l => l.Status == "Pending"),
                rejected = leaves.Count(l => l.Status == "Rejected")
            };
            return Ok(new { totalEmployees, totalDepartments, totalSalary, leaveSummary });
        }
    }
}
