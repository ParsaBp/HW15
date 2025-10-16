using HW15.Dto;
using HW15.Entities;
using HW15.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HW15.Contract.IService
{
    public interface IReservationService
    {
        public ResultDto AddReservation(int userId, int roomId, DateTime checkInDate, DateTime checkOutDate);
        ResultDto UpdateReservationStatus(int reservationId, int status);
        List<UserReservationDto> GetUserReservation(int userId);
    }

}
