using Dapper;
using EmployeeSecurity.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeSecurity.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PatientjwtController : ControllerBase
    {
        private readonly DapperContext _context;
        public PatientjwtController(DapperContext context)
        {
            _context = context;

        }
        [Authorize(Roles = "Admin")]
        [HttpGet]
        public IActionResult Get()
        {
            var data = _context.Getconn();
            return Ok(data.Query<PatientsDemo>("Select * from patients"));
        }
        [Authorize(Policy = "AdminOnly")]
        [HttpPost]
        public IActionResult Post(PatientsDemo patientsDemo)
        {
           
            var data = _context.Getconn();
            return Ok(data.Execute("INSERT INTO patients(name, age, gender, disease, address) VALUES(@name, @age, @gender, @disease, @address)", patientsDemo));
        }
        [Authorize]
        [HttpPut]
        public IActionResult Put(int id, PatientsDemo patientsDemo)
        {
            
            patientsDemo.Id = id;
            var data = _context.Getconn();

            return Ok(data.Execute("UPDATE patients SET name = @name, age = @age, gender = @gender, disease = @disease, address = @address WHERE id = @id", patientsDemo));
        }
        [Authorize]
        [HttpDelete]
        public IActionResult Delete(int id)
        {
            

            var data = _context.Getconn();
            return Ok(data.Execute("DELETE FROM patients WHERE id = @id", new { Id = id }));
        }
    
}
}
