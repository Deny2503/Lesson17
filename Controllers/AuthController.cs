using System.Security.Claims;
using System.Text;
using Lesson17.DTOs;
using Lesson17.Models;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Lesson17.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _db;
        private readonly IPasswordHasher<User> _hasher;
        private readonly IConfiguration _config;

        public AuthController(AppDbContext db, IPasswordHasher<User> hasher, IConfiguration config)
        {
            _db = db;
            _hasher = hasher;
            _config = config;
        }

        // POST /register
        [HttpPost("register")]
        public IActionResult Register([FromBody] RegisterDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            if (_db.Users.Any(u => u.Username == dto.Username))
                return BadRequest(new { message = "Username already exists" });

            var role = (dto.Role == "Admin") ? "Admin" : "User";

            var user = new User
            {
                Username = dto.Username,
                Email = dto.Email,
                Role = role
            };
            user.PasswordHash = _hasher.HashPassword(user, dto.Password);

            _db.Users.Add(user);
            _db.SaveChanges();

            return CreatedAtAction(nameof(Register), new { id = user.Id }, new { user.Id, user.Username, user.Email, user.Role });
        }

        // POST /login
        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var user = _db.Users.FirstOrDefault(u => u.Username == dto.Username);
            if (user == null) return Unauthorized(new { message = "Invalid credentials" });

            var result = _hasher.VerifyHashedPassword(user, user.PasswordHash ?? "", dto.Password);
            if (result == PasswordVerificationResult.Failed) return Unauthorized(new { message = "Invalid credentials" });

            // Create JWT
            var jwtKey = _config["Jwt:Key"] ?? "ThisIsASecretKeyForDemoDontUseInProd!";
            var jwtIssuer = _config["Jwt:Issuer"] ?? "LibraryJwtApi";
            var jwtAudience = _config["Jwt:Audience"] ?? "LibraryJwtApiUsers";
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.Role, user.Role)
            };

            var token = new JwtSecurityToken(
                issuer: jwtIssuer,
                audience: jwtAudience,
                claims: claims,
                expires: DateTime.UtcNow.AddHours(3),
                signingCredentials: creds
            );

            var tokenString = new JwtSecurityTokenHandler().WriteToken(token);

            return Ok(new { token = tokenString, expires = token.ValidTo, role = user.Role });
        }
    }
}
