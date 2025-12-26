using Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class SmsDal
    {
        /// <summary>
        /// 发送短信（插入发件箱）
        /// </summary>
        public int SendSms(SmsMessage sms) // 该方法是 SmsDal 类的成员，此处无报错
        {
            string sql = "INSERT INTO OutBox (SendUserId, SendTime, Title, Message, Status, Type, CreateDate) " +
                         "VALUES (@SendUserId, @SendTime, @Title, @Message, @Status, @Type, @CreateDate)";
            SqlParameter[] paras = {
                new SqlParameter("@SendUserId", sms.SendUserId),
                new SqlParameter("@SendTime", DateTime.Now),
                new SqlParameter("@Title", sms.Title ?? ""),
                new SqlParameter("@Message", sms.Message),
                new SqlParameter("@Status", 1), // 默认为已发送
                new SqlParameter("@Type", sms.Type),
                new SqlParameter("@CreateDate", DateTime.Now)
            };
            return DbHelper.ExecuteNonQuery(sql, paras);
        }

        /// <summary>
        /// 查询用户发件箱
        /// </summary>
        public List<SmsMessage> GetOutBoxByUserId(int userId)
        {
            string sql = "SELECT o.*, t.TypeName FROM OutBox o " +
                         "LEFT JOIN TypeInfo t ON o.Type = t.TypeId " +
                         "WHERE o.SendUserId = @SendUserId " +
                         "ORDER BY o.SendTime DESC";
            SqlParameter para = new SqlParameter("@SendUserId", userId);
            var dt = DbHelper.ExecuteQuery(sql, para);
            List<SmsMessage> list = new List<SmsMessage>();
            foreach (DataRow row in dt.Rows)
            {
                list.Add(new SmsMessage
                {
                    OutBoxId = Convert.ToInt32(row["OutBoxId"]),
                    Title = row["Title"].ToString(),
                    Message = row["Message"].ToString(),
                    SendTime = Convert.ToDateTime(row["SendTime"]),
                    Status = Convert.ToInt32(row["Status"]),
                    TypeName = row["TypeName"].ToString()
                });
            }
            return list;
        }
    }
}

