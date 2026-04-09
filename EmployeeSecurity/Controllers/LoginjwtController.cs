using Dapper;
using EmployeeSecurity.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace EmployeeSecurity.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoginjwtController : ControllerBase
    {
        private readonly DapperContext _context;
        private readonly IConfiguration _confi;

        public LoginjwtController(DapperContext context, IConfiguration config)
        {
            _context = context;
            _confi = config;
        }
        
        [HttpPost]
        public IActionResult Login(Login login)
        {
            using (var conn = _context.Getconn())
            {
                var result = conn.QueryFirstOrDefault<Login>(
                    @"SELECT * FROM users 
                      WHERE username = @Username 
                      AND password = @Password", login);

                if (result == null)
                    return Unauthorized("Invalid Username or Password");

                var token = GenerateToken(result);
                var refreshToken = GenerateRefreshToken();

                var query = @"INSERT INTO refresh_tokens(username, token, expiry_date, is_active)
              VALUES(@Username, @Token, @ExpiryDate, @IsActive)";

                conn.Execute(query, new
                {
                    Username = result.Username,
                    Token = refreshToken,
                    ExpiryDate = DateTime.Now.AddDays(7),
                    IsActive = true
                });

                return Ok(new
                {
                    Token = token,
                    RefreshToken = refreshToken,
                    Role = result.Role
                });

            }
        }

    
        private string GenerateToken(Login user)
        {
            var jwt = _confi.GetSection("Jwt");

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwt["Key"]));

            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.Role, user.Role)
            };

            var token = new JwtSecurityToken(
                issuer: jwt["Issuer"],
                audience: jwt["Audience"],
                claims: claims,
                expires: DateTime.Now.AddHours(1),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }


        private string GenerateRefreshToken()
        {
            var randomBytes = new byte[64];
            using (var rng = System.Security.Cryptography.RandomNumberGenerator.Create())
            {
                rng.GetBytes(randomBytes);
                return Convert.ToBase64String(randomBytes);
            }
        }
    }
}