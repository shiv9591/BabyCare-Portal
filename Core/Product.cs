using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core
{
    [Table("ProductTbl")]
    public class Product
    {
        [Key]
        public Int64 ProductID { get; set; }
        [ForeignKey("Store")]
        public Int64 StoreID { get; set; }

        public virtual Store Store { get; set; }
        public string ProductName { get; set; }
        public string ProductDesc { get; set; }
        public decimal Price { get; set; }


        [ForeignKey("ProductCategory")]
        public Int64 ProductCategoryID { get; set; }
        public virtual ProductCategory ProductCategory { get; set; }
        [ForeignKey("Mfg")]
        public Int64 MfgID { get; set; }
        public virtual Mfg mfg { get; set; }

        public string ProductPhotoFile { get; set; }
        [NotMapped]
        public IFormFile PhotoFile { get; set; }

        public virtual List<ProductRating> ProductRatings { get; set; }

        public virtual List<Offer> Offers { get; set; }= new List<Offer>();
        public virtual List<Cart> Carts { get; set; }=new List<Cart>();

        public virtual List<ProductOrderDetail> ProductOrderDetails { get; set; }
        //public int filepath { get; set; }


        [NotMapped]
        public double AverageRating { get; set; }

        [NotMapped]
        public int RatingCount { get; set; }
    }
}
