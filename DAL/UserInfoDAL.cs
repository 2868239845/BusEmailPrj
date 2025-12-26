using Model;
using System;
using System.Data;
using System.Data.SqlClient;



namespace DAL
{
    public class UserInfoDAL
    {
        /// <summary>
        /// 用户登录验证
        /// </summary>
        public UserInfo Login(string loginName, string password)
        {
            string sql = "SELECT * FROM UserInfo WHERE LoginName=@LoginName AND Password=@Password";
            SqlParameter[] paras = {
                new SqlParameter("@LoginName", loginName),
                new SqlParameter("@Password", password)
            };
            var dt = DbHelper.ExecuteQuery(sql, paras);
            if (dt.Rows.Count > 0)
            {
                return new UserInfo
                {
                    UserId = Convert.ToInt32(dt.Rows[0]["UserId"]),
                    LoginName = dt.Rows[0]["LoginName"].ToString(),
                    UserName = dt.Rows[0]["UserName"].ToString(),
                    Mobile = dt.Rows[0]["Mobile"].ToString(),
                    Gender = Convert.ToInt32(dt.Rows[0]["Gender"])
                };
            }
            return null;
        }
    }
}
