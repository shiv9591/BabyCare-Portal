using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core
{
    [Table("CartTbl")]
    public class Cart
    {
        [Key]
        public Int64 CartID { get; set; }
        public DateTime CartDate { get; set; }

        [ForeignKey("Product")]
        public Int64 ProductID { get; set; }
        public virtual Product Product { get; set; }
        public Int64 Qty { get; set; }
        public decimal Price { get; set; }

        [ForeignKey("User")]
        public Int64 UserID { get; set; }
        public virtual User User { get; set; }

        [ForeignKey("Offer")]
        public Int64 OfferID { get; set; }
        public virtual Offer Offer { get; set; }
        public decimal OfferAmount { get; set; }



    }
}
