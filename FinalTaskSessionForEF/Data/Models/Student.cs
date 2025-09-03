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
    public class Student
    {
        //•StudentId(PK, int, identity) - Unique identifier.
        [Key]
        public int StudentId { get; set; }


        //•	FullName (nvarchar(200), required).
        [MaxLength(200,ErrorMessage ="Name Must Be Less Than 200 char")]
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


        //•	BirthDate(date, required).
        [Required]
        [Column(TypeName = "date")]
        public DateTime BirthDate { get; set; } 
        //•	Address(nvarchar(300), optional).
        [MaxLength(300, ErrorMessage = "Address Must Be Less Than 300 char")]
        public string? Address { get; set; }



        //•	DepartmentId(FK → Departments).
        #region One Department has many Students, Instructors, and Courses
        [ForeignKey(nameof(BelongTo))]
        public int DepartmentId { get; set; }
        public Department BelongTo { get; set; }= null!;
        #endregion
        #region A Student can enroll in multiple Courses.
        public ICollection<Enrollment> Enrollments { get; set; } = new HashSet<Enrollment>();
        #endregion
        #region A Student can borrow many Books.
        public ICollection<BookLoans> BookLoans { get; set; } = new HashSet<BookLoans>();
        #endregion
        #region A Student gets one result per Exam.
        public ICollection<ExamResults> ExamResults { get; set; } = new HashSet<ExamResults>();
        #endregion
        #region A Students Take Assignments.
        public ICollection<Submission> Submissions { get; set; } = new HashSet<Submission>();
        #endregion
    }
}
