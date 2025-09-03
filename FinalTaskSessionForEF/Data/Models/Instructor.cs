using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace FinalTaskSessionForEF.Data.Models
{
    public class Instructor
    {
        //        •	InstructorId(PK, int, identity).
        [Key]
        public int InstructorId { get; set; }


        //•	FullName(nvarchar(200), required).
        [MaxLength(200, ErrorMessage = "Name Must Be Less Than 200 char")]
        [Required]
        public string FullName { get; set; } = null!;


        //•	Email(nvarchar(150), required, unique).

        [EmailAddress]
        [Required]
        [MaxLength(150, ErrorMessage = "Email Must Be Less Than 150 char")]
        public string Email { get; set; } = null!;


        //•	Phone(nvarchar(20), optional).
        [Phone]
        [MaxLength(20, ErrorMessage = "Phone Must Be Less Than 20 char")]
        public string? Phone { get; set; }

        //•	HireDate(date, required).
        [Required]
        [Column(TypeName = "date")]
        public DateTime HireDate { get; set; }

      
        #region One Instructor can be Head of a Department. //???????????
        public Department? Manage { get; set; }
        #endregion
        #region Each schedule links a Course, Instructor, and Classroom
        public ICollection<CourseSchedule> CourseSchedules { get; set; } = new HashSet<CourseSchedule>();
        #endregion
        //•	DepartmentId(FK → Departments).
        #region  One Instructor belongs to one Department have many Instructor..
        [ForeignKey(nameof(Department))]
        public int DepartmentId { get; set; }
        public Department Department { get; set; }
        #endregion
    }
}
