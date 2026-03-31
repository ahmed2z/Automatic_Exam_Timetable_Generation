using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Automatic_Exam_Timetable_Generation.Data.Entities
{
    public class Student
    {
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        [Key]
        public int StudentId { get; set; }
        public string Name { get; set; }
        public double Gpa { get; set; }

        //public string Email { get; set; }
        public string ? Department { get; set; }
        public int YearInCollege { get; set; }

        //If you plan to link this to an IdentityUser, include a navigation property
        public string UserId { get; set; }
        public IdentityUser User { get; set; }

        public virtual ICollection<Enrollment> Enrollments { get; set; }
    }


}













