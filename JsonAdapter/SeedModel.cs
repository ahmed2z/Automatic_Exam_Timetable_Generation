using Automatic_Exam_Timetable_Generation.Data.Entities;


namespace Automatic_Exam_Timetable_Generation.JsonAdapter
{
    public class SeedModel
    {
        public List<UserModel1> Users { get; set; }
        public List<Student> Students { get; set; }
        public List<Course> Courses { get; set; }
        public List<Enrollment> Enrollments { get; set; }
    }
}
