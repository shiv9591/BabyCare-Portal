using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core
{
    [Table("UserTbl")]
    public class User
    {
        [Key]
        public Int64 UserID { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Address { get; set; }
        public string EmailID { get; set; }
        public string MobileNo { get; set; }
        public string Password { get; set; }
        public bool IsActive { get; set; }

        public virtual List<UserBaby> UserBabies { get; set; }
        public virtual List<Cart> Carts { get; set; }
        public virtual List<ProductOrder> ProductOrders { get; set; }
        public virtual List<ExpertQuery> ExpertQueries { get; set; }
        public virtual List<ArticleRating> ArticleRatings { get; set; }
    


    }
}
