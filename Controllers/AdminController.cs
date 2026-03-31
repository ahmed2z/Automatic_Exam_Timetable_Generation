using Automatic_Exam_Timetable_Generation.Algorithms;
using Automatic_Exam_Timetable_Generation.Data;
using Automatic_Exam_Timetable_Generation.Models;
using Automatic_Exam_Timetable_Generation.TestPlaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace Automatic_Exam_Timetable_Generation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class AdminController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly SignInManager<IdentityUser> _signInManager;
        private readonly UserManager<IdentityUser> _userManager;
     
        public AdminController(AppDbContext context, SignInManager<IdentityUser> signInManager, UserManager<IdentityUser> userManager )
        {

            _context = context;
            _signInManager = signInManager;
            _userManager = userManager;
        }






        [HttpGet("AdminData")]
        public async Task<IActionResult> GetAdminData()
        {
            var userCatchId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userCatchId != null)
            {
                var user = await _userManager.FindByIdAsync(userCatchId);
                if (user != null)
                {
                    return Ok(new { Email = user.Email , Name = user.UserName, NId = user.Id,
                        SimpleMessage = $"Hi Admin : {user.UserName}" });
                }
                else
                {
                    return NotFound();
                }
            }
            return BadRequest();
        }





        [HttpGet("GetCourses")]
        public async Task<ActionResult<IEnumerable<object>>> GetAllCourses()
        {
            var courses = await _context.Courses.Include(c => c.Date).OrderBy(c => c.Date.DateTimeValue)
                .Select(c => 
                 new
                 {
                  CourseId = c.Id,
                  CourseName= c.Name,
                  CourseHours= c.CreditHours,
                  DateId= c.DateId,
                  Classroom = c.Classroom != null  ? c.Classroom : "Not Assigned",
                  DateOfExam = c.Date != null ? c.Date.DateTimeValue.ToString("yyyy / MM / dd    HH : mm") : "Not Assigned"
                 }
            
            ).ToListAsync();
            return Ok(courses);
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






        [HttpPost("RunGenetic")]
        public async Task <IActionResult> RunGeneticAlgorithm()
        {
            if(_context.Dates.Any())
            {
                var assignPalces = new StudentClassroom(_context);
               var result = await assignPalces.AssignClassToStudent();

                var algorithm = new GeneticAlgorithm(_context);
                bool isSolutionValid =  algorithm.RunGeneticAlgorithm(40, 200, 0.1);

                if (!isSolutionValid)
                {
                    return BadRequest("This solution is not valid");
                }

                return Ok("Database updated successfully");
            }
            else
            {
                return BadRequest(new {message = "List of Dates is empty , please add some before do that"});
            }
  
        }




        [HttpPost("DeleteExamDates")]
        public IActionResult DeleteDatesFromCourses()
        {
            var courses = _context.Courses.ToList();

            foreach (var course in courses)
            {
                course.DateId = null;
                course.Classroom = null;
            }
            _context.SaveChanges();
            // Instead of RedirectToAction, return a status code indicating success
            return Ok("All dates have been removed from courses");
        }


    }
}
