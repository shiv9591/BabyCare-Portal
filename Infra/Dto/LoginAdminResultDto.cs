using Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infra.Dto
{
    public class LoginAdminResultDto
    {
        public Int64 LoggedInAdminId { get; set; }
        public string LoggedInAdminName { get; set; }

        public bool IsLoggedIn { get; set; }
        public string Messege { get; set; }
    }
}
