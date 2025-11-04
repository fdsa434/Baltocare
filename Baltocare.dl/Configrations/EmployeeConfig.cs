using Baltocare.dl.Models.management;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Baltocare.dl.Configrations
{
    public class EmployeeConfig : IEntityTypeConfiguration<Employee>
    {
        public void Configure(EntityTypeBuilder<Employee> builder)
        {
            builder.HasKey(e => e.EmployeeId);

            builder.Property(e => e.FullName)
                .HasMaxLength(200)
                .IsRequired();

 
            builder.Property(e => e.Phone).HasMaxLength(50);
            builder.Property(e => e.Salary).HasColumnType("decimal(18,2)");
          

            builder.HasMany(e => e.Attendances)
                .WithOne(a => a.Employee)
                .HasForeignKey(a => a.EmployeeId).OnDelete(DeleteBehavior.Cascade); ;
        }

       
    }

}
