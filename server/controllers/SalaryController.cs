using Microsoft.AspNetCore.Mvc;
using WorkZenApi.Models;
using WorkZenApi.Services;
using MongoDB.Driver;
using System.Linq;

namespace WorkZenApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SalaryController : ControllerBase
    {
        private readonly MongoDbService _mongo;
        public SalaryController(MongoDbService mongo) { _mongo = mongo; }

        [HttpPost("add")]
        public IActionResult Add([FromBody] Salary s)
        {
            s.NetSalary = s.BasicSalary + s.Allowances - s.Deductions;
            _mongo.Salaries.InsertOne(s);
            return Ok(new { success = true, salary = s });
        }

        [HttpGet("{id}/{role}")]
        public IActionResult ByUserOrAll(string id, string role)
        {
            if (role == "employee")
            {
                var salaries = _mongo.Salaries.Find(s => s.EmployeeId == id).ToList();
                return Ok(new { success = true, salary = salaries });
            }
            var all = _mongo.Salaries.Find(_ => true).ToList();
            return Ok(new { success = true, salary = all });
        }
    }
}
