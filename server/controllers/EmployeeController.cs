using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Bson;
using WorkZenApi.Models;
using WorkZenApi.Services;
using MongoDB.Driver;
using System.Linq;

namespace WorkZenApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly MongoDbService _mongo;
        private readonly IWebHostEnvironment _env;
        public EmployeeController(MongoDbService mongo, IWebHostEnvironment env) { _mongo = mongo; _env = env; }

        [HttpGet]
        public IActionResult GetAll()
        {
            var emps = _mongo.Employees.Find(_ => true).ToList();
            var result = emps.Select(e => BuildEmployeeResponse(e)).ToList();
            return Ok(new { success = true, employees = result });
        }

        [HttpGet("{id}")]
        public IActionResult Get(string id)
        {
            var emp = _mongo.Employees.Find(e => e.Id == id).FirstOrDefault();
            if (emp == null) return NotFound(new { success = false, error = "Not found" });
            return Ok(new { success = true, employee = BuildEmployeeResponse(emp) });
        }

        [HttpGet("department/{id}")]
        public IActionResult ByDepartment(string id)
        {
            var emps = _mongo.Employees.Find(e => e.Department == id).ToList();
            var result = emps.Select(e => BuildEmployeeResponse(e, includeUser:false)).ToList();
            return Ok(new { success = true, employees = result });
        }

        [HttpPost("add")]
        [DisableRequestSizeLimit]
        public async Task<IActionResult> Add()
        {
            var form = await Request.ReadFormAsync();
            var name = form["name"].ToString();
            var email = form["email"].ToString();
            var employeeId = form["employeeId"].ToString();
            var dob = form["dob"].ToString();
            var gender = form["gender"].ToString();
            var marital = form["maritalStatus"].ToString();
            var designation = form["designation"].ToString();
            // sanitize salary: allow values like "6000 tk" by removing non-digit/decimal characters
            var rawSalary = form["salary"].ToString();
            double salary = 0;
            if (!string.IsNullOrWhiteSpace(rawSalary))
            {
                var cleaned = new string(rawSalary.Where(c => char.IsDigit(c) || c == '.' || c == ',' || c == '-').ToArray());
                // normalize comma to dot
                cleaned = cleaned.Replace(',', '.');
                if (!double.TryParse(cleaned, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out var s))
                {
                    s = 0;
                }
                salary = s;
            }
            var department = form["department"].ToString();

            string? profilePath = null;
            var file = Request.Form.Files.FirstOrDefault();
            if (file != null && file.Length > 0)
            {
                var uploads = Path.Combine(_env.ContentRootPath, "wwwroot", "uploads");
                if (!Directory.Exists(uploads)) Directory.CreateDirectory(uploads);
                var fileName = ObjectId.GenerateNewId().ToString() + Path.GetExtension(file.FileName);
                var full = Path.Combine(uploads, fileName);
                using (var stream = System.IO.File.Create(full))
                {
                    await file.CopyToAsync(stream);
                }
                profilePath = Path.Combine("uploads", fileName).Replace("\\","/");
            }

            var user = new User { Name = name, Email = email, Password = "password", Role = "employee", ProfileImage = profilePath };
            _mongo.Users.InsertOne(user);
            var emp = new Employee { EmployeeId = employeeId, UserId = user.Id!, Dob = dob, Gender = gender, MaritalStatus = marital, Designation = designation, Salary = salary, Department = department };
            _mongo.Employees.InsertOne(emp);

            var fullEmp = BuildEmployeeResponse(emp);
            return Ok(new { success = true, employee = fullEmp });
        }

        [HttpPut("{id}")]
        public IActionResult Update(string id, [FromBody] Employee updated)
        {
            updated.Id = id;
            _mongo.Employees.ReplaceOne(e => e.Id == id, updated);
            return Ok(new { success = true });
        }

        private object BuildEmployeeResponse(Employee e, bool includeUser = true)
        {
            var user = includeUser ? _mongo.Users.Find(u => u.Id == e.UserId).FirstOrDefault() : null;
            var dep = _mongo.Departments.Find(d => d.Id == e.Department).FirstOrDefault();
            return new {
                _id = e.Id,
                employeeId = e.EmployeeId,
                dob = e.Dob,
                gender = e.Gender,
                maritalStatus = e.MaritalStatus,
                designation = e.Designation,
                salary = e.Salary,
                department = dep != null ? new { _id = dep.Id, dep_name = dep.Dep_name } : null,
                userId = user != null ? new { _id = user.Id, name = user.Name, email = user.Email, profileImage = user.ProfileImage } : null
            };
        }
    }
}
