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
    public class Course
    {
        //        •	CourseId(PK, int, identity).
        [Key]
        public int CourseId { get; set; }
        //•	Title(nvarchar(200), required).
        [MaxLength(200, ErrorMessage = "Title Must Be Less Than 200 char")]
        [Required]
        public string Title { get; set; } = null!;
        //•	Credits(int, required, >0).
        [Required]
        public int Credits { get; set; }
       
        #region A Student can enroll in multiple Courses.
        public ICollection<Enrollment> Enrollments { get;set; }= new HashSet<Enrollment>();
        #endregion
        #region Exams have one course course have many exam.
        public ICollection<Exam> Exam { get; set; } = new HashSet<Exam>();
        #endregion
        #region Assignment belong to a Course and course have many assignments. 
        public ICollection<Assignments> Assignments { get; set; } = new HashSet<Assignments>();
        #endregion
        #region Each schedule links a Course, Instructor, and Classroom
        public ICollection<CourseSchedule> CourseSchedules { get; set; } = new HashSet<CourseSchedule>();
        #endregion
        //•DepartmentId(FK → Departments).
        #region One Course belongs to one Department have many courses.
        public int DepartmentId { get; set; }
        public Department Department { get; set; } = null!;
        #endregion
    }
}
