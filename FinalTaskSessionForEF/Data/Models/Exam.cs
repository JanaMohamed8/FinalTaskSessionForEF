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
    public class Exam
    {
        //        •	ExamId(PK, int, identity).
        [Key]
        public int ExamId { get; set; }


        //•	ExamDate(datetime, required).
        [Required]
        [Column(TypeName = "datetime")]
        public DateTime ExamDate { get; set; }


        //•	Type(nvarchar(50), required: Midterm/Final).
        [Required]
        [MaxLength(50, ErrorMessage = "Type Must Be Less Than 50 char")]
        public string Type { get; set; } = null!;
        #region A Student gets one result per Exam.
        public ICollection<ExamResults> ExamResults { get; set; } = new HashSet<ExamResults>();
        #endregion
        #region Exams have one course course have many exam.
        //•	CourseId(FK → Courses).
        [ForeignKey(nameof(Course))]
        public int CourseId { get; set; }
        public Course Course { get; set; }
        #endregion
    }
}
