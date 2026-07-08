using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce_System.Models
{
    public class Product
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ProductId { get; set; } // system generated

        [Required]
        [MaxLength(150)]
        public string ProductName { get; set; } // user input 

        [MaxLength(1000)]
        public string Description { get; set; } // user input 

        [Required]
        [Range(0.01, double.MaxValue)]
        public decimal Price { get; set; } // user input

        [Required]
        [Range(0, int.MaxValue)]
        public int StockQuantity { get; set; } = 0; // default value

        [MaxLength(300)]
        public string ImageUrl { get; set; } // user input 

        [Required]
        public int CategoryId { get; set; } // foreign key 

        [Required]
        public DateTime CreatedAt { get; set; } // system generated 

        public bool IsAvailable { get; set; } = true; // default value 

       
        [ForeignKey("CategoryId")]
        public virtual Category Category { get; set; } // foreign key 

        public virtual ICollection<Review> Reviews { get; set; } = new List<Review>(); // from list 

        
        public virtual ICollection<OrderProduct> OrderProducts { get; set; } = new List<OrderProduct>(); // from list 
    }
}
    
