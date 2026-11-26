using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core
{
    [Table("ProductOrderDetailTbl")]
    public class ProductOrderDetail
    {
        [Key]
        public Int64 ProductOrderDetID { get; set; }
        [ForeignKey("ProductOrder")]
        public Int64 ProductOrderID { get; set; }
        public virtual ProductOrder ProductOrder { get; set; }
        [ForeignKey("Product")]
        public Int64 ProductID { get; set; }
        public virtual Product Product { get; set; }
        public Int64 Qty { get; set; }
        public decimal Price { get; set; }

        public virtual List<ProductOrderOffer> ProductOrderOffers { get; set; }


    }
}
