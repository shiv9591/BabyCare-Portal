using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core
{
    [Table("OfferTbl")]
    public class Offer
    {
        [Key]
        public Int64 OfferID { get; set; }
        public string OfferTitle { get; set; }
        public decimal OfferPercentage { get; set; }
        [ForeignKey("Product")]
        public Int64 ProductID { get; set; }
        public virtual Product Product { get; set; }


        public virtual List<Cart> Carts { get; set; }
        public virtual List<ProductOrderOffer> ProductOrderOffers { get; set; }

    }
}
