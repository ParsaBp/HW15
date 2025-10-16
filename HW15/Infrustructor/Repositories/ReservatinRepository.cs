using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HW15.Contract.IRepository;
using HW15.Dto;
using HW15.Entities;
using HW15.Enums;
using Microsoft.EntityFrameworkCore;

namespace HW15.Infrustructor.Repositories
{
    public class ReservatinRepository : IReservatinRepository
    {
        private readonly AppdbContext _context;

        public ReservatinRepository()
        {
            _context = new AppdbContext();
        }
        public void Add(Reservation reserve)
        {
            _context.Reservations.Add(reserve);
            _context.SaveChanges();

        }

        public bool CheckReservation(int reservationId)
        {
            return _context.Reservations.Any(r=>r.Id==reservationId);
        }

        public List<UserReservationDto> GetUserReservations(int userId)
        {
            var reservations = _context.Reservations
                .Include(r => r.HotelRoom)
                .Where(r => r.UserId == userId)
                .Select(r => new UserReservationDto
                {
                    ReservationId = r.Id,
                    RoomNumber = r.HotelRoom.RoomNumber,
                    CheckInDate = r.CheckInDate,
                    CheckOutDate = r.CheckOutDate,
                    Status = r.Status.ToString(),
                    CreatedAt = r.CreatedAt
                })
                .AsNoTracking()
                .ToList();

            return reservations;
        }

        public bool UpdateStatus(int reservationId, MyStatusEnum status)
        {
            _context.Reservations
              .Where(c => c.Id == reservationId)
                 .ExecuteUpdate(setters => setters
                    .SetProperty(c => c.Status, status));
            return true;
        }
    }
}
