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
    public class AddressBookDAL
    {
        /// <summary>
        /// 创建新地址本
        /// </summary>
        public int CreateAddressBook(AddressBook addressBook)
        {
            string sql = "INSERT INTO AddressBook (OwnerUserId, AddressBookName, CreateDate, Remark) " +
                         "VALUES (@OwnerUserId, @AddressBookName, @CreateDate, @Remark); " +
                         "SELECT SCOPE_IDENTITY();"; // 返回新增主键
            SqlParameter[] paras = {
                new SqlParameter("@OwnerUserId", addressBook.OwnerUserId),
                new SqlParameter("@AddressBookName", addressBook.AddressBookName),
                new SqlParameter("@CreateDate", DateTime.Now),
                new SqlParameter("@Remark", addressBook.Remark ?? "")
            };
            return Convert.ToInt32(DbHelper.ExecuteScalar(sql, paras));
        }

        /// <summary>
        /// 查询用户的所有地址本
        /// </summary>
        public List<AddressBook> GetAddressBooksByUserId(int userId)
        {
            string sql = "SELECT * FROM AddressBook WHERE OwnerUserId=@OwnerUserId";
            SqlParameter para = new SqlParameter("@OwnerUserId", userId);
            var dt = DbHelper.ExecuteQuery(sql, para);
            List<AddressBook> list = new List<AddressBook>();
            foreach (DataRow row in dt.Rows)
            {
                list.Add(new AddressBook
                {
                    AddressBookId = Convert.ToInt32(row["AddressBookId"]),
                    AddressBookName = row["AddressBookName"].ToString(),
                    CreateDate = Convert.ToDateTime(row["CreateDate"]),
                    Remark = row["Remark"].ToString()
                });
            }
            return list;
        }
    }
}
