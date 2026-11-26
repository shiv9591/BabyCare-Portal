using Shared;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core
{
    [Table("ProductOrderPaymentTbl")]
    public class ProductOrderPayment
    {
        [Key]
        public Int64 ProductOrderPaymentID { get; set; }
        [ForeignKey("ProductOrder")]
        public Int64 ProductOrderID { get; set; }
        public virtual ProductOrder ProductOrder { get; set; }
        public PaymentModeEnum PaymentMode { get; set; }
        public DateTime PaymentDate { get; set; }
        public decimal PaymentAmount { get; set; }

    }
}
