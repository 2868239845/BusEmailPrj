using DAL;
using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static BLL.UserInfoBLL;

namespace BLL
{
    public class UserInfoBLL
    {
        private readonly UserInfoDAL _userInfoDAL = new UserInfoDAL();

        /// <summary>
        /// 用户登录验证（封装登录事件，对应文档LoginStateEvent事件）
        /// </summary>
        public UserInfo Login(string loginName, string password)
        {
            // 业务规则验证：登录名和密码不能为空
            if (string.IsNullOrEmpty(loginName) || string.IsNullOrEmpty(password))
            {
                throw new ArgumentException("登录名和密码不能为空！");
            }

            // 调用DAL层查询数据库
            return _userInfoDAL.Login(loginName, password);
        }

        /// <summary>
        /// 新建用户（封装用户注册业务）
        /// </summary>
        public class UserService
        {
            private readonly UserInfoDAL _userDal = new UserInfoDAL();

            /// <summary>
            /// 登录验证（业务层可添加额外逻辑，如密码加密、登录日志）
            /// </summary>
            public UserInfo Login(string loginName, string password)
            {
                if (string.IsNullOrEmpty(loginName) || string.IsNullOrEmpty(password))
                    throw new ArgumentException("登录名或密码不能为空");

                return _userDal.Login(loginName, password);
            }
        }
    }
}
