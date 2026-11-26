using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core
{
    [Table("UserBabyPhotoTbl")]
    public class UserBabyPhoto
    {
        [Key]
        public Int64 UserBabyPhotoID { get; set; }
        [ForeignKey("UserBaby")]
        public Int64 UserBabyID { get; set; }
        public virtual UserBaby UserBaby { get; set; }
        public string PhotoTitle { get; set; }
        public string PhotoDesc { get; set; }
        public string PhotoFilePath { get; set; }




    }
}
