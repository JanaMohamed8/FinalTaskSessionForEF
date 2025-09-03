using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;

namespace FinalTaskSessionForEF.Data.Models
{
    public class Enrollment
    {
        //•	EnrollmentId(PK, int, identity).
        [Key]
        public int EnrollmentId { get; set; }

        //•	Grade(decimal(5,2), optional).
        [Column(TypeName = "decimal(5,2)")]
        public decimal? Grade { get; set; }
        //•	StudentId(FK → Students).
        //•	CourseId(FK → Courses).
        #region A Student can enroll in multiple Courses
        [ForeignKey(nameof(Student))]
        public int StudentId { get; set; }
        [ForeignKey(nameof(Course))]
        public int CourseId { get; set; }
        public Student Student { get; set; }
        public Course Course { get; set; }
        #endregion

    }
}
