using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HW15.Dto;
using HW15.Entities;

namespace HW15.Contract.IRepository
{
    public interface IReservatinRepository
    {
        void Add(Reservation reserve);
        public List<UserReservationDto> GetUserReservations(int userId);
    }
}
