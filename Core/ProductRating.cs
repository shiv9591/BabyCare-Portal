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

    [Table("ProductRating")]
    public class ProductRating
    {
      

        [Key]
        public Int64 ProductRatingID { get; set; }
        public RatingEnum Rating { get; set; }
        public decimal OfferPercentage { get; set; }
        [ForeignKey("Product")]
        public Int64 ProductID { get; set; }
        public virtual Product Product { get; set; }
        public string ProductDesc { get; set; }



    }
}
