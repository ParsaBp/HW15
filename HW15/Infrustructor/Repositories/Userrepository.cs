using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HW15.Contract.IRepository;
using HW15.Dto;
using HW15.Entities;

namespace HW15.Infrustructor.Repositories
{
    public class Userrepository : IUserRepository
    {
        private readonly AppdbContext _dContext;

        public Userrepository()
        {
            _dContext = new AppdbContext();
        }

        public bool CheckUserId(int userId)
        {
            return _dContext.Users.Any(u => u.Id == userId);
        }

        public bool CheckUsername(string username)
        {
            return _dContext.Users.Any(u => u.UserName == username);
        }

        public LoginDto GetUserInfo(string username, string password)
        {
            return _dContext.Users
                .Where(u => u.UserName == username && u.Password == password)
                .Select(u => new LoginDto { Id = u.Id, Role = u.Role })
                .FirstOrDefault();

        }

        public void Register(User user)
        {

            _dContext.Users.Add(user);
            _dContext.SaveChanges();
            
        }
    }
}
