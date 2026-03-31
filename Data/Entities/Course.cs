using static System.Runtime.InteropServices.JavaScript.JSType;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Automatic_Exam_Timetable_Generation.Data.Entities
{
    public class Course
    {
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        [Key]
        public int Id { get; set; }

        [MaxLength(40)]
        public string Name { get; set; }

        [Range(1, 3, ErrorMessage = "Hours of any course must be between 1 and 3")]
        public int CreditHours { get; set; }

        public string ? Classroom { get; set; }

        public int? DateId { get; set; }

        public virtual Date Date { get; set; }

        public virtual ICollection<Enrollment> Enrollments { get; set; }
    }
}


