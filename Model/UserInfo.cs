using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class UserInfo
    {
        public int UserId { get; set; }          // 主键
        public string LoginName { get; set; }    // 登录名
        public string Password { get; set; }     // 密码
        public string UserName { get; set; }     // 用户名
        public int Gender { get; set; }          // 性别（1=男，2=女）
        public string Mobile { get; set; }       // 手机号
        public DateTime CreateDate { get; set; } // 创建日期
        public string Remark { get; set; }       // 备注
    }
}
