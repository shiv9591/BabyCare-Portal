using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core
{
    [Table("OrderComplaintTbl")]
    public class OrderComplaint
    {
        [Key]
        public Int64 OrderComplaintID { get; set; }
        public DateTime OrderComplaintDate { get; set; }
        public string ComplaintTitle { get; set; }
        public string ComplaintDescription { get; set; }
        [ForeignKey("ProductOrder")]
        public Int64 ProductOrderID { get; set; }
        public virtual ProductOrder productOrder { get; set; }
        public string PhotoFilePath { get; set; }

        }
    }
