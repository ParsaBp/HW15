using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HW15.Dto;

namespace HW15.Contract.IService
{
   public interface IAdminService
   {
        AdminDto AddHotelRoom(int capacity, int pricePerNight);
        AdminDto AddRoomDetail(int hotelRoomId,bool hasWifi, bool airConditioner, string description);
       
   }
}
