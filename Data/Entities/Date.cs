using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Automatic_Exam_Timetable_Generation.Data.Entities
{
    public class Date
    {
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        [Key]
        public int Id { get; set; }
        public DateTime DateTimeValue { get; set; }

        public virtual ICollection<Course> Courses { get; set; }
    }
}



