using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core
{
    [Table("UserBabyTbl")]
    public class UserBaby
    {
        [Key]
        public Int64 UserBabyID { get; set; }
        [ForeignKey("User")]
        public Int64 UserID { get; set; }
        public virtual User User { get; set; }
        public string BabyName { get; set; }
        public DateOnly DateOfBirth { get; set; }
        public Int64 Gender { get; set; }
        public string PhotoFilePath { get; set; }
        public virtual List<UserBabyPhoto> UserBabyPhotos { get; set; }
    }
}
