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
        public int ReviewId { get; set; } // system generated 

        [Required]
        public int UserId { get; set; } // foreign key 

        [Required]
        public int ProductId { get; set; } // foreign key 

        [Required]
        [Range(1, 5)]
        public int Rating { get; set; } // user input 

        [MaxLength(1000)]
        public string Comment { get; set; } // user input 

        [Required]
        public DateTime ReviewDate { get; set; } // system generated 

        [ForeignKey("UserId")]
        public virtual User User { get; set; } // foreign key 

        [ForeignKey("ProductId")]
        public virtual Product Product { get; set; } // foreign key 
    }
}
   