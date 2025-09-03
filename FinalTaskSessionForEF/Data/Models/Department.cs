using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.SqlTypes;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;

namespace FinalTaskSessionForEF.Data.Models
{
    public class Department
    {
        //•	DepartmentId(PK, int, identity).
        [Key]
        public int DepartmentId { get; set; }


        //•	Name(nvarchar(200), required, unique).
        [MaxLength(200, ErrorMessage = "Name Must Be Less Than 200 char")]
        [Required]
        public string Name { get; set; } = null!;


        //•	OfficeLocation(nvarchar(100), optional).
        [MaxLength(200, ErrorMessage = "Office Location Must Be Less Than 200 char")]
        public string? OfficeLocation { get; set; }


        
        #region Each student belongs to one Department.
        public ICollection<Student> Students { get; set; } = new HashSet<Student>();
        #endregion

        //•	HeadOfDepartmentId(FK → Instructors, nullable).
        #region HeadOfDepartmentId (FK → Instructors, nullable).//???????????
        [ForeignKey(nameof(HeadOfDepartment))]   
        public int HeadOfDepartmentId { get; set; }
        public Instructor? HeadOfDepartment { get; set; }
        #endregion

        #region One Instructor belongs to one Department have many Instructor.
        public ICollection<Instructor> Instructors { get; set; } = new HashSet<Instructor>();
        #endregion

        #region One Course belongs to one Department have many courses.
        public ICollection<Course> Courses { get; set; } = new HashSet<Course>();
        #endregion
    }
}
