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
    public class InventoryTransactionConfig : IEntityTypeConfiguration<InventoryTransaction>
    {
        public void Configure(EntityTypeBuilder<InventoryTransaction> builder)
        {
            builder.HasKey(it => it.InventoryTransactionId);

            builder.Property(it => it.TransactionType)
                .HasMaxLength(50)
                .IsRequired();

            builder.Property(it => it.QuantityChange).HasColumnType("decimal(18,2)");
            builder.Property(it => it.BalanceAfter).HasColumnType("decimal(18,2)");

            builder.HasOne(it => it.Product)
                .WithMany(p => p.InventoryTransactions)
                .HasForeignKey(it => it.ProductId).OnDelete(DeleteBehavior.NoAction); ;
        }

      
    }

}
