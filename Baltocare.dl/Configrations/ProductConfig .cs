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
    public class ProductConfig : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.HasKey(p => p.ProductId);

      

            builder.Property(p => p.Name)
                .HasMaxLength(200)
                .IsRequired();

       

            builder.Property(p => p.CostPrice).HasColumnType("decimal(18,2)");
            builder.Property(p => p.SalePrice).HasColumnType("decimal(18,2)");
            builder.Property(p => p.QuantityOnHand).HasColumnType("decimal(18,2)");

            builder.HasMany(p => p.PurchaseItems)
                .WithOne(pi => pi.Product)
                .HasForeignKey(pi => pi.ProductId).OnDelete(DeleteBehavior.SetNull); ;

            builder.HasMany(p => p.SalesItems)
                .WithOne(si => si.Product)
                .HasForeignKey(si => si.ProductId).OnDelete(DeleteBehavior.SetNull);
            

            builder.HasMany(p => p.InventoryTransactions)
                .WithOne(it => it.Product)
                .HasForeignKey(it => it.ProductId).OnDelete(DeleteBehavior.SetNull); ;
        }

      
    }
}
