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
    public class ExamResults
    {
        //        •	ExamResultId(PK, int, identity).
        [Key]
        public int ExamResultId { get; set; }

        // •	Score(decimal(5,2), required).
        [Required]
        [Column(TypeName = "decimal(5,2)")]
        public decimal Score { get; set; }
        //•	ExamId(FK → Exams).
        //•	StudentId(FK → Students).
        [ForeignKey(nameof(Student))]
        public int StudentId { get; set; }
        [ForeignKey(nameof(Exam))]
        public int ExamId { get; set; }
        public Student Student { get; set; }
        public Exam Exam { get; set; }

    }
}
