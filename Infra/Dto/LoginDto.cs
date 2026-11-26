using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infra.Dto
{
    public  class LoginDto
    {
        [Required(ErrorMessage ="email Required")]
        [EmailAddress(ErrorMessage ="please enter email address")]
        public string EmailID { get; set; }
        [Required(ErrorMessage = "password is Required")]
        [DataType(DataType.Password)]
        public string Password { get; set; }
    }
}
