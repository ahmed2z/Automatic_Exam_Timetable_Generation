using Automatic_Exam_Timetable_Generation.Data;
using Automatic_Exam_Timetable_Generation.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Automatic_Exam_Timetable_Generation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {

        private readonly AppDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly SignInManager<IdentityUser> _signInManager;
        private IConfiguration _config;

        public AccountController(AppDbContext context, UserManager<IdentityUser> userManager
            ,SignInManager<IdentityUser> signInManager , IConfiguration configuration)
        {
            _context = context;
            _userManager = userManager;
            _signInManager = signInManager;
            _config = configuration;

        }






        private async Task<string> GenerateToken(IdentityUser user)
        {
            var securitykey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]));
            var credentials = new SigningCredentials(securitykey, SecurityAlgorithms.HmacSha256);

            // Get user roles
            var roles = await _userManager.GetRolesAsync(user);

            // Create claims for the Username, Id, and Roles
            var claims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.UserName),
                new Claim(JwtRegisteredClaimNames.Jti, user.Id)
            };

            foreach (var role in roles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role));
            }

            var token = new JwtSecurityToken(_config["Jwt:Issuer"], _config["Jwt:Audience"], claims,
                expires: DateTime.UtcNow.AddMinutes(3),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }









        // POST: api/Account/Login
        [HttpPost("login")]
        public async Task<IActionResult> login(UserModel usermodel)
        {
            var user = await _userManager.FindByIdAsync(usermodel.Id);
            if (user != null && user.Email == usermodel.Email)
            {
                var result = await _signInManager.PasswordSignInAsync(user, usermodel.Password, isPersistent: false, lockoutOnFailure: false);
                if (result.Succeeded)
                {

                    var token = await GenerateToken(user);

                    if(await _userManager.IsInRoleAsync(user, "Admin"))
                    {
                        return Ok(new {Token = token, Email = user.Email, Name = user.UserName, NId = user.Id, Role = "Admin" });
                    }
                    else if (await _userManager.IsInRoleAsync(user,"Student"))
                    {
                        var student = await _context.Students
                            .AsNoTracking()
                            .FirstOrDefaultAsync(s => s.UserId == user.Id);
                        if(student != null)
                        {

                            return Ok(new { Token = token, Email = user.Email, Name = user.UserName, RealName = student.Name , ID = student.StudentId,
                                 GPA = student.Gpa, Department = student.Department , Year = student.YearInCollege  , Role = "Student"});
                        }
                    }

                }
            
            
            }
            return Unauthorized();

        }







    }
}
