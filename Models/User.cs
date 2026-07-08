using E_Commerce_System.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce_System.Models
{
    public class User
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int UserId { get; set; } // system generated 

        [Required]
        [MaxLength(50)]
        public string Username { get; set; } // user input 

        [Required]
        [MaxLength(150)]
        [EmailAddress]
        public string Email { get; set; } // user input 

        [Required]
        [MaxLength(256)]
        public string PasswordHash { get; set; } // user input / system generated 

        [Required]
        [MaxLength(100)]
        public string FullName { get; set; } // user input 

        [MaxLength(20)]
        public string PhoneNumber { get; set; } // user input 

        [MaxLength(300)]
        public string Address { get; set; } // user input 

        [Required]
        public DateTime RegistrationDate { get; set; } // system generated 

        public bool IsActive { get; set; } = true; // default value 

        
        public virtual ICollection<Order> Orders { get; set; } = new List<Order>(); // from list 
        public virtual ICollection<Review> Reviews { get; set; } = new List<Review>(); // from list
    }
}
