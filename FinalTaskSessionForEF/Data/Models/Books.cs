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
   public class Books
    {
        //        •	BookId(PK, int, identity).
        [Key]
        public int BookId { get; set; }
        //•	Title(nvarchar(200), required).
        [MaxLength(200, ErrorMessage = "Title Must Be Less Than 200 char")]
        [Required]
        public string Title { get; set; } = null!;
        //•	Author(nvarchar(200), required).
        [MaxLength(200, ErrorMessage = "Author Must Be Less Than 200 char")]
        [Required]
        public string Author { get; set; } = null!;
        //•	ISBN(nvarchar(20), required, unique).
        [MaxLength(20, ErrorMessage = "ISBN Must Be Less Than 20 char")]
        [Required]
        public string ISBN { get; set; } = null!;

       
        #region A Student can borrow many Books.
        public ICollection<BookLoans> BookLoans { get; set; } = new HashSet<BookLoans>();
        #endregion
        //LibraryId(FK → Libraries).
        #region A Book belongs to one Library.
        [ForeignKey(nameof(Libraries))]
        public int LibraryId { get; set; }
        public Libraries Libraries { get; set; } = null!;
        #endregion

    }
}
