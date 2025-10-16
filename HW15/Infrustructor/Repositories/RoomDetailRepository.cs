using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HW15.Contract.IRepository;
using HW15.Entities;

namespace HW15.Infrustructor.Repositories
{
    public class RoomDetailRepository : IRoomDetailRepository
    {
        private readonly AppdbContext _appdb;

        public RoomDetailRepository()
        {
            _appdb = new AppdbContext();
        }
        public void Add(RoomDetail roomDetail)
        {
            _appdb.RoomDetails.Add(roomDetail);
            _appdb.SaveChanges();
        }
    }
}
