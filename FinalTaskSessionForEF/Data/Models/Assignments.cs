using Microsoft.Extensions.Options;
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
    public class Assignments
    {
        //        •	AssignmentId(PK, int, identity).
        [Key]
        public int AssignmentId { get; set; }


        //•	CourseId(FK → Courses).

        //•	Title(nvarchar(200), required).
        [MaxLength(200, ErrorMessage = "Title Must Be Less Than 200 char")]
        [Required]
        public string Title { get; set; } = null!;
        //•	Description(nvarchar(max), optional).
        [Column(TypeName = "nvarchar(max)")]
        public string? Description { get; set; }

        //•	DueDate(datetime, required).
        [Required]
        [Column(TypeName = "datetime")]
        public DateTime DueDate { get; set; }
        #region A Students Take Assignments.
        public ICollection<Submission> Submissions { get; set; } = new HashSet<Submission>();
        #endregion
        #region Assignment belong to a Course and course have many assignments. 
        public Course Course { get; set; } = null!;
        #endregion
    }
}
