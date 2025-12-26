using DAL;
using Model;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class AddressBookService
    {
        private readonly AddressBookDAL _addressBookDal = new AddressBookDAL();

        /// <summary>
        /// 创建地址本（业务校验：名称不能重复）
        /// </summary>
        public int CreateAddressBook(AddressBook addressBook)
        {
            if (string.IsNullOrEmpty(addressBook.AddressBookName))
                throw new ArgumentException("地址本名称不能为空");

            // 校验同用户下地址本名称是否重复
            var existingBooks = _addressBookDal.GetAddressBooksByUserId(addressBook.OwnerUserId);
            if (existingBooks.Exists(b => b.AddressBookName == addressBook.AddressBookName))
                throw new InvalidOperationException("该地址本名称已存在");

            return _addressBookDal.CreateAddressBook(addressBook);
        }

        /// <summary>
        /// 查询用户地址本列表
        /// </summary>
        public List<AddressBook> GetUserAddressBooks(int userId)
        {
            return _addressBookDal.GetAddressBooksByUserId(userId);
        }
    }
}
