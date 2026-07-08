using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce_System.Models
{
    public class Order
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public  int OrderId { get; set; } // system generated 

        [Required]
        public  int UserId { get; set; } // foreign key 

        [Required]
        public  DateTime OrderDate { get; set; } // system generated 

        [Required]
        [Range(0.0, double.MaxValue)]
        public  decimal TotalAmount { get; set; } // calculated 

        [Required]
        [MaxLength(30)]
        public  string Status { get; set; } = "Pending"; // default value 

        [Required]
        [MaxLength(300)]
        public string ShippingAddress { get; set; } // user input 

        [Required]
        [MaxLength(50)]
        public virtual string PaymentMethod { get; set; } // from list / user input 

        [ForeignKey("UserId")]
        public virtual User User { get; set; } // foreign key 

        public virtual ICollection<OrderProduct> OrderProducts { get; set; } = new List<OrderProduct>(); // from list 
    }
}
    
