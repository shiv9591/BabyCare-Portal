using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core
{
    [Table("ArticleTbl")]
    public class Article
    {
        [Key]
        public Int64 ArticleID { get; set; }
        public string ArticleTitle { get; set; }
        public string ArticleTitleDesc { get; set; }

        [ForeignKey("ExpertID")]
        public Int64 ExpertID { get; set; }
        public virtual Expert Expert { get; set; }
        public string PhotoPathFile { get; set; }
        public Int64 ArticleCategoryID { get; set; }
        public virtual ArticleCategory ArticleCategory { get; set; }


        [NotMapped]
        public double AverageRating { get; set; }

        [NotMapped]
        public int RatingCount { get; set; }
    }

}
