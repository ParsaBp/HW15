using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HW15.Contract.IRepository;
using HW15.Dto;
using HW15.Entities;

namespace HW15.Infrustructor.Repositories
{
   public class HotelRoomRepository : IHootelRoomRepository
   {
       private readonly AppdbContext _appdb;

       public HotelRoomRepository()
       {
           _appdb = new AppdbContext();
       }
        public void Add(HotelRoom room)
        {
            _appdb.HotelRooms.Add(room);
            _appdb.SaveChanges();
        }

        public bool CheckRoomId(int roomID)
        {
            return _appdb.HotelRooms.Any(r=>r.Id == roomID);
        }

        public int GetLastRoomNumber()
        {
            return _appdb.HotelRooms
                .OrderByDescending(r => r.RoomNumber)
                .Select(r => r.RoomNumber)
                .FirstOrDefault();
        }
    }
}
