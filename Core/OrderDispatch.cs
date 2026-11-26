using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core
{
    [Table("OrderDispatchTbl")]
    public class OrderDispatch
    {
        [Key]
        public Int64 OrderDispatchID { get; set; }
        [ForeignKey("ProductOrder")]
        public Int64 ProductOrderID { get; set; }
        public virtual ProductOrder ProductOrder { get; set; }
        public DateTime OrderDispatchDate { get; set; }
        [ForeignKey("DispatchAgency")]
        public Int64 DispatchAgencyID { get; set; }
        public virtual DispatchAgency DispatchAgency { get; set; }
        public DateTime ExpectedReachDate { get; set; }
        public string DocketNo { get; set; }
        public string ContactPerson { get; set; }


    }

}
