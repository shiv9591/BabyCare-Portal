using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infra.Dto
{
    public class LoginUserResultDto
    {
        public Int64 LoggedInUserId { get; set; }
        public string LoggedInName { get; set; }

        public bool IsLoggedIn { get; set; }
        public string Messege { get; set; }
    }
}
