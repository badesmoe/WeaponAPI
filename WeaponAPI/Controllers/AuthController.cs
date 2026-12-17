using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using WeaponAPI.Models;
using WeaponAPI.Repositories;

namespace WeaponAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IConfiguration _config;
        private readonly UserRepository _userRepository;
        public AuthController(IConfiguration configuration, UserRepository userRepository)
        {
            _config = configuration;
            _userRepository = userRepository;
        }

        [HttpPost("register")]
        public IActionResult Register([FromBody] LoginDto request)
        {
            try
            {
                var user = new User(request.Username, request.Password);
                _userRepository.Add(user);
                return Created("", new { user.Id, user.Username, user.Role });
            }
            catch (ArgumentException ex)
            {
                return Conflict(ex.Message);
            }
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginDto request)
        {
            User? user = _userRepository.ValidateUser(request.Username, request.Password);
            if (user == null) return Unauthorized();

            var claims = new[]
            {
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.Role, user.Role.ToString())
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));
            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddHours(1),
                signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256));

            return Ok(new
            {
                token = new JwtSecurityTokenHandler().WriteToken(token),
                role = user.Role.ToString()
            });
        }

        public record LoginDto(string Username, string Password);
    }
}
