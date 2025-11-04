using Baltocare.dl.Models.Purchases;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Baltocare.dl.Configrations
{
    public class PurchaseItemConfig : IEntityTypeConfiguration<PurchaseItem>
    {
        public void Configure(EntityTypeBuilder<PurchaseItem> builder)
        {
            builder.HasKey(pi => pi.PurchaseItemId);

            builder.Property(pi => pi.Quantity).HasColumnType("decimal(18,2)");
            builder.Property(pi => pi.UnitCost).HasColumnType("decimal(18,2)");

            builder.HasOne(pi => pi.Purchase)
                .WithMany(p => p.PurchaseItems)
                .HasForeignKey(pi => pi.PurchaseId).OnDelete(DeleteBehavior.Cascade); ;
        }

    
    }

}
