using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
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
        //•	DepartmentId(FK → Departments).
        #region A Student can enroll in multiple Courses.
        public ICollection<Enrollment> Enrollments { get;set; }= new HashSet<Enrollment>();
        #endregion
    }
}
