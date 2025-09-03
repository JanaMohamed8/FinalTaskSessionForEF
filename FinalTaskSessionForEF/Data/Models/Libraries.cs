using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;

namespace FinalTaskSessionForEF.Data.Models
{
    public class Libraries
    {
        //        •	LibraryId(PK, int, identity).
        [Key]
        public int LibraryId { get; set; }
        //•	Name(nvarchar(200), required).
        [MaxLength(200, ErrorMessage = "Name Must Be Less Than 200 char")]
        [Required]
        public string Name { get; set; } = null!;
        //•	Location(nvarchar(200), required).
        [MaxLength(200, ErrorMessage = "Location Must Be Less Than 200 char")]
        [Required]
        public string Location { get; set; } = null!;

        #region A Book belongs to one Library.
     
        public ICollection<Books> Books { get; set; } = new HashSet<Books>();
        #endregion

    }
}
