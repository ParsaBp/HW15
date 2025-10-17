using HW15.Contract.IRepository;

using HW15.Contract.IRepository;
using HW15.Contract.IService;
using HW15.Dto;
using HW15.Entities;
using HW15.Enums;
using HW15.Infrustructor.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HW15.Service
{
    public class ReservationService:IReservationService
    {
        private readonly IReservatinRepository _reservationRepo;
        private readonly IUserRepository _userRepo;
        private readonly IHootelRoomRepository _hotelRoomRepo;


        public ReservationService()
        {
            _reservationRepo = new ReservatinRepository();
            _userRepo = new Userrepository();
            _hotelRoomRepo=new HotelRoomRepository();
        }

        public ResultDto AddReservation(int userId, int roomId, DateTime checkInDate, DateTime checkOutDate)
        {
            var userExist = _userRepo.CheckUserId(userId);
            if (!userExist)
            {
                return new ResultDto { IsSuccess = false , Message="User not found."};
            }
            var roomExist= _hotelRoomRepo.CheckRoomId(roomId);
            if (!roomExist)
            {
                return new ResultDto { IsSuccess = false, Message = "Room not found" };
            }

            var reservation = new Reservation
            {
                UserId = userId,
                RoomId = roomId,
                CheckInDate = checkInDate,
                CheckOutDate = checkOutDate,
                CreatedAt = DateTime.Now,
                Status = Enums.MyStatusEnum.Pending,
            };

            _reservationRepo.Add(reservation);
            return new ResultDto { IsSuccess = true, Message = "Reservation is successful" };
        }

        public List<UserReservationDto> GetUserReservation(int userId)
        {
            return _reservationRepo.GetUserReservations(userId);
        }

        public ResultDto UpdateReservationStatus(int reservationId,int status)
        {
            bool reservationExist = _reservationRepo.CheckReservation(reservationId);
            if (!reservationExist)
            {
                return new ResultDto { IsSuccess = false, Message = "Reservation was not found." };
            }
            if (status == 1)
            {
                _reservationRepo.UpdateStatus(reservationId,MyStatusEnum.Pending);
                return new ResultDto { IsSuccess = true, Message = "Status updated." };

            }
            if (status == 2)
            {
                _reservationRepo.UpdateStatus(reservationId, MyStatusEnum.Confirmed);
                return new ResultDto { IsSuccess = true, Message = "Status updated." };

            }
            if (status == 3)
            {
                _reservationRepo.UpdateStatus(reservationId, MyStatusEnum.Canceled);
                return new ResultDto { IsSuccess = true, Message = "Status updated." };
            }
            return new ResultDto { IsSuccess = false, Message = "Wrong Input." };

        }


    }
}
