using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HW15.Enums;

namespace HW15.Entities
{
    public class User
    {
        public int Id { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public MyRoleEnum Role { get; set; }
        public DateTime CreatedAt { get; set; }
        public List<Reservation> Reservations { get; set; } 

    }
}
