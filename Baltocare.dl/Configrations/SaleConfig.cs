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
    public class SaleConfig : IEntityTypeConfiguration<Sale>
    {
        public void Configure(EntityTypeBuilder<Sale> builder)
        {
            builder.HasKey(s => s.SaleId);

            builder.Property(s => s.InvoiceNumber)
                .HasMaxLength(100)
                .IsRequired();

            builder.HasIndex(s => s.InvoiceNumber).IsUnique();

            builder.Property(s => s.Total).HasColumnType("decimal(18,2)");
            builder.Property(s => s.SubTotal).HasColumnType("decimal(18,2)");
            builder.Property(s => s.Discount).HasColumnType("decimal(18,2)");
            
            

            builder.HasOne(s => s.Customer)
                .WithMany(c => c.Sales)
                .HasForeignKey(s => s.CustomerId)
                .OnDelete(DeleteBehavior.NoAction);
        }

       
    }

}
