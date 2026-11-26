using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infra.Dto
{
    public class ChangePasswordDto
    {
        [Required(ErrorMessage = "Old Password Required")]
        [DataType(DataType.Password)]
        public string OldPassword { get; set; }

        [Required(ErrorMessage = "New Password Required")]
        [DataType(DataType.Password)]
        public string NewPassword { get; set; }

        [Required(ErrorMessage = "Retype Password Required")]
        [DataType(DataType.Password)]
        [Compare("NewPassword", ErrorMessage = "Password and Retype passsword are not Same!")]
        public string RetypePassword { get; set; }
    }
}
