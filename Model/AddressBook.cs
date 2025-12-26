using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class AddressBook
    {
        public int AddressBookId { get; set; }    // 主键
        public int OwnerUserId { get; set; }      // 所属用户ID（外键）
        public string AddressBookName { get; set; } // 地址本名称
        public DateTime CreateDate { get; set; }  // 创建日期
        public string Remark { get; set; }        // 备注
    }
}
