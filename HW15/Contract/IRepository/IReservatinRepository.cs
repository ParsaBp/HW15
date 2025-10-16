using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HW15.Dto;
using HW15.Entities;
using HW15.Enums;

namespace HW15.Contract.IRepository
{
    public interface IReservatinRepository
    {
        void Add(Reservation reserve);
        List<UserReservationDto> GetUserReservations(int userId);
        bool UpdateStatus(int reservationId,MyStatusEnum status);
        bool CheckReservation(int reservationId);




    }
}
