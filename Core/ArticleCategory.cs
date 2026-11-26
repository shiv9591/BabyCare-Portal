using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core
{
    [Table("ArticleCategoryTbl")]
    public class ArticleCategory
    {
        [Key]
        public Int64 ArticleCategoryID { get; set; }
        public string ArticleCategoryName { get; set; }
        public virtual List<Article> Articles { get; set; }
    }
}
