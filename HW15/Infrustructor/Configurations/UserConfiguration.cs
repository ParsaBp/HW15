using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HW15.Entities;
using Microsoft.EntityFrameworkCore;

namespace HW15.Infrustructor.Configurations
{
   public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.HasKey(u => u.Id);
            builder.Property(u => u.UserName)
                .IsRequired().HasMaxLength(100);
            builder.HasIndex(u => u.UserName).IsUnique();
            builder.Property(u => u.Password).IsRequired();
            builder.Property(u => u.Role).HasConversion<string>();
            builder.Property(u => u.CreatedAt).HasDefaultValueSql("GETDATE()");

            builder.HasMany(u => u.Reservations)
                .WithOne(u => u.User)
                .HasForeignKey(u => u.UserId);



        }
    }
}
