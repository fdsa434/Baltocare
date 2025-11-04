using Baltocare.dl.Models.Sales;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Baltocare.dl.Configrations
{
    public class SalesItemConfig : IEntityTypeConfiguration<SalesItem>
    {
        public void Configure(EntityTypeBuilder<SalesItem> builder)
        {
            builder.HasKey(si => si.SalesItemId);

            builder.Property(si => si.Quantity).HasColumnType("decimal(18,2)");
            builder.Property(si => si.UnitPrice).HasColumnType("decimal(18,2)");

            builder.HasOne(si => si.Sale)
                .WithMany(s => s.SalesItems)
                .HasForeignKey(si => si.SaleId).OnDelete(DeleteBehavior.Cascade); ;

            builder.HasOne(si => si.Product)
                .WithMany(p => p.SalesItems)
                .HasForeignKey(si => si.ProductId).OnDelete(DeleteBehavior.NoAction); ;
        }

       
    }

}
