using Microsoft.AspNetCore.Mvc;
using WorkZenApi.Models;
using WorkZenApi.Services;
using MongoDB.Driver;
using System.Linq;

namespace WorkZenApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartmentController : ControllerBase
    {
        private readonly MongoDbService _mongo;
        public DepartmentController(MongoDbService mongo) { _mongo = mongo; }

        [HttpGet]
        public IActionResult GetAll()
        {
            var deps = _mongo.Departments.Find(_ => true).ToList();
            return Ok(new { success = true, departments = deps });
        }

        [HttpGet("{id}")]
        public IActionResult Get(string id)
        {
            var dep = _mongo.Departments.Find(d => d.Id == id).FirstOrDefault();
            if (dep == null) return NotFound(new { success = false, error = "Not found" });
            return Ok(new { success = true, department = dep });
        }

        [HttpPost("add")]
        public IActionResult Add([FromBody] Department dep)
        {
            _mongo.Departments.InsertOne(dep);
            return Ok(new { success = true, department = dep });
        }

        [HttpPut("{id}")]
        public IActionResult Update(string id, [FromBody] Department dep)
        {
            dep.Id = id;
            var res = _mongo.Departments.ReplaceOne(d => d.Id == id, dep);
            return Ok(new { success = true });
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(string id)
        {
            var res = _mongo.Departments.DeleteOne(d => d.Id == id);
            return Ok(new { success = true });
        }
    }
}
