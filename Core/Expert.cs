using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Core
{
    [Table("ExpertTbl")]
    public class Expert
    {
        [Key]
        public Int64 ExpertID { get; set; }

        [Required(ErrorMessage = "First Name is required")]
        [StringLength(50)]
        public string FirstName { get; set; }

        [Required(ErrorMessage = "Last Name is required")]
        [StringLength(50)]
        public string LastName { get; set; }


        [Required(ErrorMessage = "Address is required")]
        public string Address { get; set; }


        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Enter a valid email address")]
        public string EmailID { get; set; }


        [Required(ErrorMessage = "Mobile Number is required")]
        [Phone(ErrorMessage = "Enter a valid mobile number")]
        public string MobileNo { get; set; }


        [Required(ErrorMessage = "Password is required")]
        [MinLength(6, ErrorMessage = "Password must be at least 6 characters")]
        public string Password { get; set; }


        [Required(ErrorMessage = "Profile Description is required")]
        public string ProfileDescription { get; set; }

        // Expert photo get
        public string Expertphoto { get; set; }

        [NotMapped]
        public IFormFile PhotoFile { get; set; }

        public bool IsActive { get; set; }


        public virtual List<Article> Articles { get; set; }

        public virtual List<QuerySolution> QuerySolutions { get; set; } = new List<QuerySolution>();
    }
}