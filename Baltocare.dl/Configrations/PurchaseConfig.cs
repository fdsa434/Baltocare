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
    public class PurchaseConfig : IEntityTypeConfiguration<Purchase>
    {
        public void Configure(EntityTypeBuilder<Purchase> builder)
        {
            builder.HasKey(p => p.PurchaseId);

            builder.Property(p => p.InvoiceNumber).HasMaxLength(100);
            builder.Property(p => p.TotalAmount).HasColumnType("decimal(18,2)");

            builder.Property(p => p.Date).HasDefaultValueSql("GETDATE()");

            builder.HasOne(p => p.Supplier)
                .WithMany(s => s.Purchases)
                .HasForeignKey(p => p.SupplierId).OnDelete(DeleteBehavior.NoAction); ;
        }

       
    }

}
