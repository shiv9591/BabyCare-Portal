using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infra.Dto
{
    public class PaymentGatewayDto
    {
        public string CardNo { get; set; }
        public string CCV { get; set; }
        public string ExpiryDate { get; set; }
    }
}
