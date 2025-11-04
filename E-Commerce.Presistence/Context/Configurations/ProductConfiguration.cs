using E_Commerce.Domain.Entities.Products;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Presistence.Context.Configurations
{
    public class ProductConfiguration : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.Property(P => P.Name)
                   .HasColumnType("varchar")
                   .HasMaxLength(256);
            builder.Property(P => P.Description)
    .HasColumnType("varchar")
    .HasMaxLength(1024);

            builder.Property(P => P.PictureUrl)
    .HasColumnType("varchar")
    .HasMaxLength(256);

            builder.Property(P => P.Price)
    .HasColumnType("decimal(10,2)");
            builder.HasOne(P=> P.ProductBrand)
                   .WithMany()
                   .HasForeignKey(P => P.BrandId);

            builder.HasOne(P => P.ProductType)
                     .WithMany()
                     .HasForeignKey(P => P.TypeId);

        }
    }
}
