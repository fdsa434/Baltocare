using Baltocare.dl.Models.inventory;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Baltocare.dl.Configrations
{
    public class ReturnItemConfig : IEntityTypeConfiguration<ReturnItem>
    {
        public void Configure(EntityTypeBuilder<ReturnItem> builder)
        {
            builder.HasKey(ri => ri.ReturnItemId);

            builder.Property(ri => ri.Quantity).HasColumnType("decimal(18,2)");
            builder.Property(ri => ri.UnitPrice).HasColumnType("decimal(18,2)");

            builder.HasOne(ri => ri.Return)
                .WithMany(r => r.ReturnItems)
                .HasForeignKey(ri => ri.ReturnId).OnDelete(DeleteBehavior.Cascade); ;

            builder.HasOne(ri => ri.Product)
                .WithMany(p => p.ReturnItems)
                .HasForeignKey(ri => ri.ProductId).OnDelete(DeleteBehavior.NoAction); ;

            builder.HasOne(ri => ri.SalesItem)
                .WithMany()
                .HasForeignKey(ri => ri.SalesItemId)
                .OnDelete(DeleteBehavior.NoAction);
        }

        
    }

}
