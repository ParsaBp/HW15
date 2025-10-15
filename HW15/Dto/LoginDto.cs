using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HW15.Enums;

namespace HW15.Dto
{
    public class LoginDto
    {
        public int Id { get; set; }
        public MyRoleEnum Role { get; set; }

       public bool IsSuccess { get; set; }
        public string Message { get; set; }

    }
}
