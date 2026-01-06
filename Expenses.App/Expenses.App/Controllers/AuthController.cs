using Expenses.App.Data;
using Expenses.App.Dtos;
using Expenses.App.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Expenses.App.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [EnableCors("AllowAll")]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly PasswordHasher<User> _passwordHasher;

        public AuthController(AppDbContext context, PasswordHasher<User> passwordHasher)
        {
            _context = context;
            _passwordHasher = passwordHasher;
        }

        [HttpPost("Login")]
        public IActionResult Login([FromBody] LoginUserDto payload)
        {
            var user = _context.Users
                .FirstOrDefault(n=> n.Email == payload.Email);
            if(user == null)
            {
                return Unauthorized("Invalid credentials");
            }

            var result = _passwordHasher.VerifyHashedPassword(user,user.Password,payload.Password);
            if(result == PasswordVerificationResult.Failed)
            {
                return Unauthorized("Invalid credentials");
            }
            
            var token = GenerateJwtToken(user);
            return Ok(new {Token = token});

        }

        [HttpPost("Register")]
        public IActionResult Register([FromBody] PostUserDto payload)
        {
            if (_context.Users.Any(u => u.Email == payload.Email))
            {
                //return BadRequest(payload.Email);
                return BadRequest("This email address is already taken");
            }
            var hashpassword = _passwordHasher.HashPassword(null, payload.Password);
            var newUser = new User()
            {
                Email = payload.Email,
                Password = hashpassword,
                UpdatedAt = DateTime.UtcNow,
                createdAt = DateTime.UtcNow,
            };
            _context.Users.Add(newUser);
            _context.SaveChanges();

            var token = GenerateJwtToken(newUser); 

            return Ok(new { Token = token});
        }

        private string GenerateJwtToken(User user)
        {
            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Email, user.Email),
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("your-very-secure-secret-key-32-chars-long"));

            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            
            var token = new JwtSecurityToken(
                    issuer: "dotenethow.net",
                    audience: "dotenethow.net",
                    claims: claims,
                    expires: DateTime.UtcNow.AddHours(1),
                    signingCredentials:creds
                );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }


    }
}
