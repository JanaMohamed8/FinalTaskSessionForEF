using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;

namespace FinalTaskSessionForEF.Data.Models
{
   public class Classroom
    {
        //•	ClassroomId(PK, int, identity).
        [Key]
        public int ClassroomId { get; set; }


        //•	Building(nvarchar(100), required).
        [MaxLength(100, ErrorMessage = "Building Must Be Less Than 200 char")]
        [Required]
        public string Building { get; set; } = null!;

        //•	RoomNumber(nvarchar(50), required).
        [MaxLength(50, ErrorMessage = "RoomNumber Must Be Less Than 200 char")]
        [Required]
        public string RoomNumber { get; set; } = null!;

        //•	Capacity(int, required, >0).
        [Required]
        public int Capacity { get; set; }

        #region Each schedule links a Course, Instructor, and Classroom
        public ICollection<CourseSchedule> CourseSchedules { get; set; } = new HashSet<CourseSchedule>();
        #endregion

    }
}
