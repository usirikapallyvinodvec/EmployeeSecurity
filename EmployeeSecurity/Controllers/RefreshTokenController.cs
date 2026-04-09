using Dapper;
using EmployeeSecurity.Models;
using Microsoft.AspNetCore.Mvc;
using System.Data;

namespace EmployeeSecurity.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RefreshTokenController : ControllerBase
    {
        private readonly DapperContext _context;
        private readonly IConfiguration _config;

        public RefreshTokenController(DapperContext context, IConfiguration config)
        {
            _context = context;
            _config = config;
        }

        [HttpPost("refresh")]
        public IActionResult Refresh(TokenRequest request)
        {
            using (var conn = _context.Getconn())
            {
                var tokenData = conn.QueryFirstOrDefault<dynamic>(
                    @"SELECT * FROM refresh_tokens 
                      WHERE token = @Token AND is_active = true",
                    new { Token = request.RefreshToken });

                if (tokenData == null)
                    return Unauthorized("Invalid Refresh Token");

                if (tokenData.expiry_date < DateTime.Now)
                    return Unauthorized("Token Expired");

                var user = new Login
                {
                    Username = request.Username,
                    Role = request.Role
                };

                var newAccessToken = GenerateToken(user);

                return Ok(new
                {
                    AccessToken = newAccessToken
                });
            }
        }

        // 🔑 Generate JWT Token
        private string GenerateToken(Login user)
        {
            var jwt = _config.GetSection("Jwt");

            var key = new Microsoft.IdentityModel.Tokens.SymmetricSecurityKey(
                System.Text.Encoding.UTF8.GetBytes(jwt["Key"]));

            var creds = new Microsoft.IdentityModel.Tokens.SigningCredentials(
                key, Microsoft.IdentityModel.Tokens.SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new System.Security.Claims.Claim(System.Security.Claims.ClaimTypes.Name, user.Username),
                new System.Security.Claims.Claim(System.Security.Claims.ClaimTypes.Role, user.Role)
            };

            var token = new System.IdentityModel.Tokens.Jwt.JwtSecurityToken(
                issuer: jwt["Issuer"],
                audience: jwt["Audience"],
                claims: claims,
                expires: DateTime.Now.AddMinutes(30),
                signingCredentials: creds
            );

            return new System.IdentityModel.Tokens.Jwt.JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}