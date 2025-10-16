using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace Comapny.Models
{
    public class CNR
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Required(ErrorMessage ="This field is required")]
        public string CompanyName { get; set; }
        [Required(ErrorMessage = "This field is required")]

        public string CompanyRegistrationNo { get; set; }

        // address
         public string Type { get; set; }

        public int HouseNo { get; set; }
        public string Street { get; set; }
        public string Landmark { get; set; }
        public string City { get; set; }

        public string State { get; set; }
        public string Country { get; set; }
        public int zipcode { get; set; }

        // hr details
       
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }
        public string UserName { get; set; }
        public string Gender { get; set; }
      
        public DateTime DateOfBirth { get; set; }
        public string Email { get; set; }
    }
}