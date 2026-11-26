using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core
{
    [Table("ArticleRatingTbl")]
    public class ArticleRating
    {
        [Key]
        public Int64 ArticleRatingID { get; set; }
        [ForeignKey("User")]
        public Int64 UserID { get; set; }
        [Range(1,5)]
        public Int64 Rating {  get; set; }
        public string FeedBack {  get; set; }
        public virtual User User { get; set; }

        public Int64 ArticleID { get; set; }
        public virtual Article Article { get; set; }
    }
}
