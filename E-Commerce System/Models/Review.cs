using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce_System.Models
{
    public class Review
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public virtual int ReviewId { get; set; } // system generated 

        [Required]
        public virtual int UserId { get; set; } // foreign key 

        [Required]
        public virtual int ProductId { get; set; } // foreign key 

        [Required]
        [Range(1, 5)]
        public virtual int Rating { get; set; } // user input 

        [MaxLength(1000)]
        public virtual string Comment { get; set; } // user input 

        [Required]
        public virtual DateTime ReviewDate { get; set; } // system generated 

        [ForeignKey("UserId")]
        public virtual User User { get; set; } // foreign key 

        [ForeignKey("ProductId")]
        public virtual Product Product { get; set; } // foreign key 
    }
}
   