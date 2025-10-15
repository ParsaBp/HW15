using HW15.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace HW15.Infrustructor.Configurations
{
   public class HotelRoomConfiguration : IEntityTypeConfiguration<HotelRoom>
    {
        public void Configure(EntityTypeBuilder<HotelRoom> builder)
        {
            builder.HasKey(h => h.Id);
            builder.Property(H => H.RoomNumber).IsRequired();
            builder.HasIndex(H => H.RoomNumber).IsUnique();

            builder.Property(h => h.Capacity).IsRequired();
            builder.Property(h => h.CreatedAt).HasDefaultValueSql("GETDATE()");

            builder.HasMany(h => h.Reservations)
                .WithOne(r => r.HotelRoom)
                .HasForeignKey(h => h.RoomId);
            builder.HasOne(h => h.RoomDetail)
                .WithOne(r => r.HotelRoom)
                .HasForeignKey<RoomDetail>(r => r.RoomId);

        }

    }
}
