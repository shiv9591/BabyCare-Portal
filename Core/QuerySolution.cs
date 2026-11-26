using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core
{

    [Table("QuerySolutionTbl")]
    public class QuerySolution
    {
        [Key]
        public Int64 QuerySolutionID { get; set; }
        [ForeignKey("ExpertQuery")]
        public Int64 ExpertQueryID { get; set; }
        public virtual ExpertQuery ExpertQuery { get; set; }

        public string QuerySolutionDesc { get; set; }

        [ForeignKey("Expert")]
        public Int64 ExpertID { get; set; }
        public virtual Expert Expert { get; set; }
    }
}
