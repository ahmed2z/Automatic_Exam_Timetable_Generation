using Automatic_Exam_Timetable_Generation.Data;
using Automatic_Exam_Timetable_Generation.Data.Entities;
using Automatic_Exam_Timetable_Generation.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Automatic_Exam_Timetable_Generation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles ="Admin")]
    public class DatesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public DatesController(AppDbContext context)
        {
            _context = context;
        }





        [HttpPost("AddDates")]
        public async Task<IActionResult> AddDates([FromBody] DateRangeModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            string timeSelected = model.TimeSelection.ToLower();

            if (string.IsNullOrEmpty(timeSelected))
            {
                return BadRequest(new { message = "Please, Choose time" });

            }

            // Check for existing dates
            if (_context.Dates.Any())
            {
                return Conflict(new { message = "Existing dates are present. Please delete them before adding a new range." });
            }

            // New validation for start and end dates
            if (model.StartDate > model.EndDate)
            {
                return BadRequest(new { message = "Start Date cannot be after End Date." });
            }



            int currentId = 1; // Starting point for your Id assignment (adjust as needed)


            for (var currentDate = model.StartDate.Date; currentDate <= model.EndDate.Date; currentDate = currentDate.AddDays(1))
            {

                // Skip Fridays
                if (currentDate.DayOfWeek == DayOfWeek.Friday)
                {
                    continue;
                }


                if (timeSelected == "9:00")
                {
                    _context.Dates.Add(new Date
                    {
                        Id = currentId++, // Assign unique Id before adding
                        DateTimeValue = new DateTime(currentDate.Year, currentDate.Month, currentDate.Day, 9, 0, 0)
                    });
                }
                else if (timeSelected == "12:00")
                {
                    _context.Dates.Add(new Date
                    {
                        Id = currentId++, // Assign unique Id before adding
                        DateTimeValue = new DateTime(currentDate.Year, currentDate.Month, currentDate.Day, 12, 0, 0)
                    });
                }
                else if (timeSelected == "both")
                {
                    // Add two entries for both times
                    _context.Dates.Add(new Date
                    {
                        Id = currentId++, // Assign unique Id before adding
                        DateTimeValue = new DateTime(currentDate.Year, currentDate.Month, currentDate.Day, 9, 0, 0)
                    });
                    _context.Dates.Add(new Date
                    {
                        Id = currentId++, // Assign unique Id before adding
                        DateTimeValue = new DateTime(currentDate.Year, currentDate.Month, currentDate.Day, 12, 0, 0)
                    });
                }
            }


            await _context.SaveChangesAsync();
            return Ok(new { message = "Dates added successfully" });

        }






        [HttpGet("GetDates")]
        public async Task<ActionResult<IEnumerable<object>>> GetDates()
        {

            if (await _context.Dates.AnyAsync() == false)
            {
                return NotFound(new { massage = "Dates list is empty" });
            }

            var dates = await _context.Dates.Select(d =>

               new
               {
                   dateId = d.Id,
                   AllDate = d.DateTimeValue.ToString("yyyy / MM / dd    HH : mm")
               }

            ).ToListAsync();

            return Ok(dates);
        }






        [HttpDelete("DeleteDate/{dateId}")]
        public async Task<IActionResult> DeleteDate(int dateId)
        {
            // Find the date by ID
            var dateToDelete = await _context.Dates.FindAsync(dateId);
            if (dateToDelete != null)
            {
                _context.Dates.Remove(dateToDelete);
                await _context.SaveChangesAsync();
                // Return a success message
                return Ok(new { message = "Date deleted successfully" });
            }
            else
            {
                // Handle case where date is not found
                return NotFound(new { message = "Date not found" });
            }
        }






        [HttpDelete("DeleteAllDates")]
        public async Task<IActionResult> DeleteAllDates()
        {
            // Delete all records from the Dates table
            _context.Dates.RemoveRange(_context.Dates);
            await _context.SaveChangesAsync();

            // Return a success message
            return Ok(new { message = "All dates have been deleted successfully" });
        }



    }
}
