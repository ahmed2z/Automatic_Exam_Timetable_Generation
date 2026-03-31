using Automatic_Exam_Timetable_Generation.Data;
using Microsoft.Identity.Client;

namespace Automatic_Exam_Timetable_Generation.TestPlaces
{
    public class StudentClassroom
    {
        private readonly AppDbContext _context;
        private readonly Random _random;

        public StudentClassroom(AppDbContext context)
        {
            _context = context;
            _random = new Random();
        }

        public async Task <bool> AssignClassToStudent()
        {
            try
            {

                List<string> places = new List<string>() { "A1", "A1", "A3", "B1", "B2", "B3", "C1", "C2", "C3" };

                var shuffeldList = places.OrderBy(p => _random.Next()).ToList();

                var reservedPlaces = new List<string>();

                foreach (var course in _context.Courses)
                {
                    if (places.Count == 0)
                    {

                        var temp = new string[reservedPlaces.Count()];
                        reservedPlaces.CopyTo(temp);
                        places = temp.ToList();
                        reservedPlaces.Clear();


                    }

                    var r = _random.Next(places.Count());
                    var place = places[r];

                    course.Classroom = place;

                    reservedPlaces.Add(places[r]);
                    places.RemoveAt(r);

                }

                await _context.SaveChangesAsync();

                return true;




            }
            catch (Exception ex)
            {
                return false;
            }

          
        }
           
        
    
    }
}
