using DAL;
using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class SmsService
    {
        private readonly SmsDal _smsDal = new SmsDal();

        /// <summary>
        /// 发送短信（业务校验：内容长度不超过255字）
        /// </summary>
        public int SendSms(SmsMessage sms) // 该方法是 SmsService 类的成员，此处无报错
        {
            if (string.IsNullOrEmpty(sms.Message))
                throw new ArgumentException("短信内容不能为空");
            if (sms.Message.Length > 255)
                throw new ArgumentException("短信内容长度不能超过255字");

            return _smsDal.SendSms(sms);
        }

        /// <summary>
        /// 获取用户发件箱
        /// </summary>
        public List<SmsMessage> GetUserOutBox(int userId)
        {
            return _smsDal.GetOutBoxByUserId(userId);
        }
    }
}
