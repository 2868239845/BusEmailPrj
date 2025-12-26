using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class SmsMessage
    {
        // 发件箱属性
        public int OutBoxId { get; set; }         // 发件箱主键
        public int SendUserId { get; set; }       // 发送用户ID
        public DateTime SendTime { get; set; }    // 发送时间
        public string Title { get; set; }         // 短信主题
        public string Message { get; set; }       // 短信内容
        public int Status { get; set; }           // 发送状态（0=未发送，1=已发送）
        public int Type { get; set; }             // 消息类型（外键）
        public string TypeName { get; set; }      // 消息类型名称（关联TypeInfo）

        // 收件箱属性
        public int InBoxId { get; set; }          // 收件箱主键
        public int ReceiveUserId { get; set; }    // 接收用户ID
        public string Description { get; set; }   // 描述
    }
}
