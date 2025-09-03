using FinalTaskSessionForEF.Data.Configrations;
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
    public class BookLoans
    {
        //        •	LoanId(PK, int, identity).
        [Key]
        public int LoanId { get; set; }

      

        //•	LoanDate(datetime, required).
        [Required]
        [Column(TypeName = "datetime")]
        public DateTime LoanDate { get; set; }


        //•	ReturnDate(datetime, optional).
      
        [Column(TypeName = "datetime")]
        public DateTime? ReturnDate { get; set; }
        //•	BookId(FK → Books).
        //•	StudentId(FK → Students).

        #region A BookId
        [ForeignKey(nameof(Student))]
        public int StudentId { get; set; }
        [ForeignKey(nameof(Books))]
        public int BookId{ get; set; }
        public Student Student { get; set; }
        public Books Books { get; set; }
        #endregion
    }
}
