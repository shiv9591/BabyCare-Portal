using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infra.Dto
{
    public class ArticleDto
    {
        public long ArticleID { get; set; }

        public string ArticleTitle { get; set; }

        public string ArticleTitleDesc { get; set; }

        public string ArticleCategoryName { get; set; }

        public string PhotoPathFile { get; set; }
       
        public double AverageRating { get; set; }
        public int RatingCount { get; set; }

        public long ExpertID { get; set; }
    }
}
