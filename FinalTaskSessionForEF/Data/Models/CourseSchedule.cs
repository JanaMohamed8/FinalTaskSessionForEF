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
    public class CourseSchedule
    {
        //        •	ScheduleId(PK, int, identity).
        [Key]
        public int ScheduleId { get; set; }

        //•	CourseId(FK → Courses).
        //•	InstructorId(FK → Instructors).
        //•	ClassroomId(FK → Classrooms).


        //•	DayOfWeek(nvarchar(20), required).
        [MaxLength(20, ErrorMessage = "DayOfWeek Must Be Less Than 20 char")]
        [Required]
        public string DayOfWeek { get; set; } = null!;


        [Required]
        [Column(TypeName = "time")]
        public TimeOnly StartTime { get; set; }

        [Required]
        [Column(TypeName = "time")]
        public TimeOnly EndTime { get; set; }

    }
}
