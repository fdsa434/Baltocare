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
    public class TypeConfigration : IEntityTypeConfiguration<Models.inventory.Type>
    {
        public void Configure(EntityTypeBuilder<Models.inventory.Type> builder)
        {
            builder.HasMany(p => p.prod).WithOne(p => p.cat).HasForeignKey(c => c.Typeid).OnDelete(DeleteBehavior.NoAction);
        }
    }
}
