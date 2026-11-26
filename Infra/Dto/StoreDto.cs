using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infra.Dto
{
 
        public class StoreDto
        {
            [Required(ErrorMessage = "Store Name is required")]
            public string StoreName { get; set; }

            [Required(ErrorMessage = "Contact Person Name is required")]
            public string ContactPersonName { get; set; }

            [Required(ErrorMessage = "Address is required")]
            public string Address { get; set; }

            [Required(ErrorMessage = "Email is required")]
            [EmailAddress(ErrorMessage = "Enter a valid email")]
            public string EmailID { get; set; }

            [Required(ErrorMessage = "Mobile Number is required")]
            public string MobileNo { get; set; }

            [Required(ErrorMessage = "Password is required")]
            [DataType(DataType.Password)]
            public string Password { get; set; }
        }
    }

