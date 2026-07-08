using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce_System.Models
{
    public class OrderProduct
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public virtual int OrderProductId { get; set; } // system generated 

        [Required]
        public virtual int OrderId { get; set; } // foreign key 

        [Required]
        public virtual int ProductId { get; set; } // foreign key 

        [Required]
        [Range(1, 999)]
        public virtual int Quantity { get; set; } // user input 

         
        [ForeignKey("OrderId")]
        public virtual Order Order { get; set; } // foreign key 

        [ForeignKey("ProductId")]
        public virtual Product Product { get; set; } // foreign key 
    }
}
   
