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
        public virtual int UserId { get; set; } // system generated 

        [Required]
        [MaxLength(50)]
        public virtual string Username { get; set; } // user input 

        [Required]
        [MaxLength(150)]
        [EmailAddress]
        public virtual string Email { get; set; } // user input 

        [Required]
        [MaxLength(256)]
        public virtual string PasswordHash { get; set; } // user input / system generated 

        [Required]
        [MaxLength(100)]
        public virtual string FullName { get; set; } // user input 

        [MaxLength(20)]
        public virtual string PhoneNumber { get; set; } // user input 

        [MaxLength(300)]
        public virtual string Address { get; set; } // user input 

        [Required]
        public virtual DateTime RegistrationDate { get; set; } // system generated 

        public virtual bool IsActive { get; set; } = true; // default value 
       
        public virtual ICollection<Review> Reviews { get; set; } = new List<Review>(); // from list
    }
}
