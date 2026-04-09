using Dapper;
using EmployeeSecurity.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Collections;
using System.Data;
using System.Net;
using System.Reflection;
using System.Xml.Linq;

namespace EmployeeSecurity.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    public class PatientsController : ControllerBase
    {
        private readonly DapperContext _context;
        public PatientsController(DapperContext context)
        {
            _context = context;

        }
       
        [HttpGet]
        public IActionResult Get()
        {
            var role = HttpContext.Session.GetString("Role");

            if (role != "User" && role != "Admin")
                return Unauthorized("Access Denied");
            var data = _context.Getconn(); 
            return Ok(data.Query<PatientsDemo>("Select * from patients"));
        }
        
        [HttpPost]
        public IActionResult Post(PatientsDemo patientsDemo)
        {
            var role = HttpContext.Session.GetString("Role");

            if (role != "User")
                return Unauthorized("Only User can insert");
            var data = _context.Getconn();
            return Ok(data.Execute("INSERT INTO patients(name, age, gender, disease, address) VALUES(@name, @age, @gender, @disease, @address)", patientsDemo));
        }
       
        [HttpPut]
        public IActionResult Put(int id,PatientsDemo patientsDemo)
        {
            var role = HttpContext.Session.GetString("Role");

            if (role != "Admin")
                return Unauthorized("Only Admin can insert");
            patientsDemo.Id = id;
            var data = _context.Getconn();

            return Ok(data.Execute("UPDATE patients SET name = @name, age = @age, gender = @gender, disease = @disease, address = @address WHERE id = @id", patientsDemo));
        }
     
        [HttpDelete]
        public IActionResult Delete(int id)
        {
            var role = HttpContext.Session.GetString("Role");

            if (role != "Admin")
                return Unauthorized("Only Admin can insert");

            var data = _context.Getconn();
            return Ok(data.Execute("DELETE FROM patients WHERE id = @id" ,new { Id = id }));
        }
    }
}
