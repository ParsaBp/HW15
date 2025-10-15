using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HW15.Dto;
using HW15.Enums;

namespace HW15.Contract.IService
{
   public interface IUserService
   {
       LoginDto login(string username, string password);
       ResultDto Register(string username, string password , MyRoleEnum Role);


   }
}
