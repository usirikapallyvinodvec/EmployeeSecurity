using Dapper;
using EmployeeSecurity.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeSecurity.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoginController : ControllerBase
    {
        private readonly DapperContext _context;

        public LoginController(DapperContext context)
        {
            _context = context;
        }

        [HttpPost]
        public IActionResult Login(Login login)
        {
            var conn = _context.Getconn();
            var result = conn.QueryFirstOrDefault<Login>(@"SELECT * FROM users 
                      WHERE username = @Username 
                      AND password = @Password", login);
            if (result == null)
                return Unauthorized("Invalid Username or Password");

            HttpContext.Session.SetString("Role", result.Role);
            return Ok();
            
        }
    }
}
