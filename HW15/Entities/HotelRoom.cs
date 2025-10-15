using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HW15.Entities
{
   public class HotelRoom
    {
        public int Id { get; set; }
        public int RoomNumber { get; set; }
        public int Capacity { get; set; }
        public decimal PricePrtNight { get; set; }
        public DateTime CreatedAt { get; set; }
        public List<Reservation> Reservations { get; set; }
        public RoomDetail RoomDetail { get; set; }
    }
}
