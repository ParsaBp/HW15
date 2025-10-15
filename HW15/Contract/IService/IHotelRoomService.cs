using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HW15.Dto;

namespace HW15.Contract.IService
{
   public interface IHotelRoomService
   {
       ResultDto Add(int capacity, int pricePerNight);
   }
}
