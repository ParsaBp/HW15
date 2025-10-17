using HW15.Contract.IRepository;
using HW15.Contract.IService;
using HW15.Dto;
using HW15.Entities;
using HW15.Infrustructor.Repositories;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HW15.Service
{
    public class AdminService : IAdminService
    {
        private readonly IHootelRoomRepository _hotelRepo;
        private readonly IRoomDetailRepository _roomDetailRepo;

        public AdminService()
        {
            _hotelRepo= new HotelRoomRepository();
        }
        public AdminDto AddHotelRoom(int capacity, int pricePerNight)
        {

            if (capacity < 1)
            {
                return new AdminDto { IsSuccess = false, Message = "Capacity should be greater than 0" };
            }
            if (pricePerNight <= 0)
            {
                return new AdminDto { IsSuccess = false, Message = "Price should be greater than 0" };
            }
            int lastRoomNumber = _hotelRepo.GetLastRoomNumber();
            var room = new HotelRoom
            {
                Capacity = capacity,
                PricePrtNight = pricePerNight,
                CreatedAt = DateTime.Now,
                RoomNumber=lastRoomNumber+1
            };
            

                _hotelRepo.Add(room);

            return new AdminDto { IsSuccess = true, Message = "ok", RoomId=room.Id };

            
        }

        public AdminDto AddRoomDetail(int hotelRoomID,bool hasWifi, bool airConditioner, string description)
        {

            var roomDetail = new RoomDetail
            {
                
                RoomId = hotelRoomID,
                HasAirConditioner = airConditioner,
                Description = description,
                HasWifi = hasWifi,
            };
            _roomDetailRepo.Add(roomDetail);
            return new AdminDto { IsSuccess = true, Message = "Room was successfuly created." };
        }
    }
}
