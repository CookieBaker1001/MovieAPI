using Asp.Versioning;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace MovieAPI.Controllers
{
    /// <summary>
    /// Controller for handling authentication requests
    /// </summary>
    [Route("api/v{version:ApiVersion}/[controller]")]
    [ApiController]
    [ApiVersion("1.0")]
    [ApiVersion("2.0")]
    public class AuthController : ControllerBase
    {
        private readonly IConfiguration _configuration;

        public AuthController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        /// <summary>
        /// Endpoint for fetching a new JWT bearer token. 
        /// </summary>
        /// <param name="model">Login form</param>
        /// <returns>A new JWT token</returns>
        [HttpPost("login")]
        [MapToApiVersion("1.0")]
        public IActionResult Login([FromBody] LoginModel model)
        {
            if (model.Username != "admin" || model.Password != "hemligt")
            {
                return Unauthorized("Ogiltiga inloggningsuppgifter");
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, model.Username),
                new Claim(ClaimTypes.Role, "Admin")
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["JwtSettings:Secret"] ?? string.Empty));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            //var token = new JwtSecurityToken(
            //    issuer: _configuration["JwtSettings:Issuer"],
            //    audience: _configuration["JwtSettings:Audience"],
            //    claims: claims,
            //    expires: DateTime.Now.AddMinutes(30),
            //    signingCredentials: creds
            //    );

            //return Ok(new { Token = new JwtSecurityTokenHandler().WriteToken(token) });

            var descriptor = new SecurityTokenDescriptor { 
                Issuer = _configuration["JwtSettings:Issuer"],
                Audience = _configuration["JwtSettings:Audience"],
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.Now.AddMinutes(30),
                SigningCredentials = creds
            };

            var token = new JsonWebTokenHandler().CreateToken(descriptor);

            return Ok(new { Token = token } );
        }
    }

    public class LoginModel
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
}
