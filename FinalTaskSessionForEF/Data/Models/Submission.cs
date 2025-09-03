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
    public class Submission
    {
        //        •	SubmissionId(PK, int, identity).
        [Key]
        public int SubmissionId { get; set; }

        //•	AssignmentId(FK → Assignments).
        //•	StudentId(FK → Students).


        //•	SubmissionDate(datetime, required).
        [Required]
        [Column(TypeName = "datetime")]
        public DateTime SubmissionDate { get; set; }


        //•	Grade(decimal(5,2), optional). 
        [Column(TypeName = "decimal(5,2)")]
        public decimal? Grade { get; set; }

    }
}
