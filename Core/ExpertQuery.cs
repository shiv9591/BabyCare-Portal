using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core
{
    [Table("ExpertQueryTbl")]
    public class ExpertQuery
    {
        [Key]
        public Int64 ExpertQueryID { get; set; }
        public string QueryTitle { get; set; }
        public string QueryDescription { get; set; }
        [ForeignKey("Users")]
        public Int64 UserID { get; set; }
        public virtual User Users { get; set; }
        public virtual List<QuerySolution> QuerySolutions { get; set; }

      
    }
}
