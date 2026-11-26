using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infra.Dto
{
    public class LoginStoreResultDto
    {
        public Int64 LoggedInStoreId { get; set; }
        public string LoggedInName { get; set; }
      
        public bool IsLoggedIn { get; set; }
        public string Messege { get; set; }
    }
}
