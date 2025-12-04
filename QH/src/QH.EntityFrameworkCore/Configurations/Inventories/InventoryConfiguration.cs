using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QH.Inventories;

namespace QH.Configurations.Inventories
{
    public class InventoryConfiguration : IEntityTypeConfiguration<Inventory>
    {
        public void Configure(EntityTypeBuilder<Inventory> builder)
        {
            builder.ToTable(QHConsts.DbTablePrefix + "Inventories");
            builder.HasKey(x => x.Id);
            builder
                .Property(x => x.SKU)
                .HasMaxLength(50)
                .IsUnicode(false)
                .IsRequired();
            builder
             .Property(x => x.StockQuantity)
             .IsRequired();
            
         
        }
    }
}
