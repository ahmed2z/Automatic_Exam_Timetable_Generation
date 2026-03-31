using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Automatic_Exam_Timetable_Generation.Data.Entities
{
    public class Enrollment
    {
        [Key, Column(Order = 1)]
        public int StudentId { get; set; }

        [Key, Column(Order = 2)]
        public int CourseId { get; set; }

        public virtual Student Student { get; set; }

        public virtual Course Course { get; set; }
    }
}
