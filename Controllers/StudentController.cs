using Automatic_Exam_Timetable_Generation.Data;
using Automatic_Exam_Timetable_Generation.Data.Entities;
using Automatic_Exam_Timetable_Generation.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace Automatic_Exam_Timetable_Generation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles ="Student")]
    public class StudentController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly SignInManager<IdentityUser> _signInManager;

        public StudentController(AppDbContext context, UserManager<IdentityUser> userManager, SignInManager<IdentityUser> signInManager)
        {
            _context = context;
            _userManager = userManager;
            _signInManager = signInManager;
        }







        [HttpGet("StudentData")]
        public async Task<IActionResult> GetStudentData()
        {
            var userCatchId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userCatchId != null)
            {
                var user = await _userManager.FindByIdAsync(userCatchId);
                var student = await _context.Students.FirstOrDefaultAsync(s => s.UserId == userCatchId);
                if (user != null  && student != null)
                {
                    return Ok(new { Email = user.Email, Name = student.Name, Id = student.StudentId, year = student.YearInCollege,
                        GPA = student.Gpa, Department = student.Department , SimpleMessage = $"Hi Student : {student.Name}" });


                }
                else
                {
                    return NotFound();
                }

            }
            return BadRequest();
        }







        // GET: api/Student/MyCourses
        [HttpGet("MyCourses")]
        public async Task<ActionResult<IEnumerable<object>>> ShowMyCourses()
        {
            var identity = HttpContext.User.Identity as ClaimsIdentity;
            IList<Claim> claims = identity.Claims.ToList();

            foreach (var claim in claims)
            {
                Console.WriteLine($"Claim Type: {claim.Type}, Claim Value: {claim.Value}");
            }

            var userCatchId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            //var userId = User.FindFirstValue(JwtRegisteredClaimNames.Jti);
            //var userId = User.FindFirstValue(ClaimTypes.Name);

            Console.WriteLine("******************************");
            Console.WriteLine("******************************");
            Console.WriteLine("******************************");
            Console.WriteLine("******************************");
            Console.WriteLine("this is user id " + userCatchId);

            var student = await _context.Students.FirstOrDefaultAsync(s => s.UserId == userCatchId);

            if(student == null)
            {
                return NotFound();
            }

            var studentCourses = await _context.Enrollments
              .Include(e => e.Course)
              .ThenInclude(c => c.Date)
              .Where(e => e.StudentId == student.StudentId)
              .Select(e => e.Course).OrderBy(c => c.Date.DateTimeValue).Select(c => new 
              {
                  CourseId = c.Id,
                  CourseName = c.Name,
                  CourseHours= c.CreditHours,
                  DateId = c.DateId, 
                  Classroom = c.Classroom != null  ? c.Classroom : "Not Assigned",
                  DateOfExam = c.Date != null ? c.Date.DateTimeValue.ToString("yyyy / MM / dd    HH : mm") : "Not Assigned"
              })
              .ToListAsync();

            return Ok(studentCourses);
        }





        [HttpPost("ChangePassword")]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return NotFound($"Unable to load user with ID '{_userManager.GetUserId(User)}'.");
            }

            var changePasswordResult = await _userManager.ChangePasswordAsync(user, model.OldPassword, model.NewPassword);
            if (!changePasswordResult.Succeeded)
            {
                var errors = changePasswordResult.Errors.Select(x => x.Description);
                return BadRequest(new { errors });
            }

            await _signInManager.SignOutAsync();
            return Ok(new { message = "Password changed successfully" });
        }


        [HttpPost("Logout")]
        public async Task<IActionResult> Logout()
        {
            // Sign out the user from the server side
            await _signInManager.SignOutAsync();

            // Return a response indicating the user is logged out
            return Ok(new { message = "Logged out successfully" });
        }







    }
}
