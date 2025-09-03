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


        //•	CourseId(FK → Courses).
        //•	InstructorId(FK → Instructors).
        //•	ClassroomId(FK → Classrooms).

       
        [ForeignKey(nameof(Course))]
        public int CourseId { get; set; }
        public Course Course { get; set; }


        [ForeignKey(nameof(Instructor))]
        public int InstructorId { get; set; }
        public Instructor Instructor { get; set; }

        [ForeignKey(nameof(Classroom))]
        public int ClassroomId { get; set; }
        public Classroom Classroom { get; set; }

    }
}
