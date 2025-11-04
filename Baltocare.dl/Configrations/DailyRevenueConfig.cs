using Baltocare.dl.Models.Revenue;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Baltocare.dl.Configrations
{
    public class DailyRevenueConfig : IEntityTypeConfiguration<DailyRevenue>
    {
        public void Configure(EntityTypeBuilder<DailyRevenue> builder)
        {
            builder.HasKey(dr => dr.DailyRevenueId);

            builder.Property(dr => dr.TotalSales).HasColumnType("decimal(18,2)");
            builder.Property(dr => dr.TotalReturns).HasColumnType("decimal(18,2)");
            builder.Property(dr => dr.NetRevenue).HasColumnType("decimal(18,2)");
          

      
        }

      
    }

}
