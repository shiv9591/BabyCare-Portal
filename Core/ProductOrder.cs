using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core
{
    [Table("ProductOrderTbl")]
    public class ProductOrder
    {
        [Key]
        public Int64 ProductOrderID { get; set; }
        public bool IsPaid { get; set; }
        public DateTime OrderDate { get; set; }
        [ForeignKey("User")]
        public Int64 UserID { get; set; }

        public virtual User Users { get; set; }

        public virtual List<ProductOrderDetail> ProductOrderDetails { get; set; }
        public virtual List<OrderDispatch> OrderDispatches { get; set; }
        public virtual List<OrderComplaint> OrderComplaints { get; set; }
        public virtual List<ProductOrderPayment> ProductOrderPayments { get; set; }

        public ProductOrder()
        {
            ProductOrderDetails = new List<ProductOrderDetail>();
            ProductOrderPayments =new List<ProductOrderPayment>();

        }

    }

}
