using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HW15.Dto;
using HW15.Entities;

namespace HW15.Contract.IRepository
{
    public interface IUserRepository
    {
        bool CheckUsername(string username);
        LoginDto GetUserInfo(string username, string password);
        void Register(User user);
        bool CheckUserId(int userId);

    }
}
