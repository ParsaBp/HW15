using HW15.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HW15.Infrustructor.Configurations
{
   public class RoomDetailConfiguration : IEntityTypeConfiguration<RoomDetail>
    {
        public void Configure(EntityTypeBuilder<RoomDetail> builder)
        {
            builder.HasKey(r => r.RoomId);
            builder.Property(r => r.HasWifi).IsRequired();
            builder.Property(r => r.HasAirConditioner).IsRequired();
            builder.Property(r => r.Description).HasMaxLength(100).IsRequired();

        }

    }
}
