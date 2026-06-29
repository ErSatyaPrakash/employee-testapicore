using employee_testapicore.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;

namespace employee_testapicore.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ValuesController : ControllerBase
    {
        private readonly MongoDbContext _db;

        public ValuesController(MongoDbContext mongoDbContext)
        {
            _db= mongoDbContext;

        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            try
            {
                var data = await _db.Employees.Find(_ => true).ToListAsync();
                return Ok(data);
            }
            catch (Exception ex)
            {
                return Ok(ex.ToString());
            }
        }

        [HttpPost]
        public async Task<IActionResult> Post(Employee employee)
        {
            try
            {
                await _db.Employees.InsertOneAsync(employee);
                return Ok(employee);
            }
            catch (Exception ex)
            {
                return Ok(ex.ToString());
            }
            
        }



    }
}
