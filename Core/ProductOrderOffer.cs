using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core
{
    [Table("ProductOrderOfferTbl")]
    public class ProductOrderOffer
    {
        [Key]
        public Int64 ProductOrderOfferId { get; set; }
        [ForeignKey("ProductOrderDetail")]
        public Int64 ProductOrderDetID { get; set; }
        public virtual ProductOrderDetail ProductOrderDetail { get; set; }
        [ForeignKey("Offer")]
        public Int64 OfferID { get; set; }
        public virtual Offer Offer { get; set; }
        public decimal OfferPercentage { get; set; }
        public decimal OfferAmount { get; set; }



    }
}
