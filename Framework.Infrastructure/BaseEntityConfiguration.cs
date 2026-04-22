using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Framework.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Framework.Infrastructure
{
    public class BaseEntityConfiguration<TEntity, TKey> : IEntityTypeConfiguration<TEntity>
        where TEntity : BaseEntity<TKey>
    {
        public virtual void Configure(EntityTypeBuilder<TEntity> builder)
        {
            // Primary Key
            builder.HasKey(e => e.Id);

            // RowVersion (for concurrency control)
            builder.Property(e => e.RowVersion)
                .IsRowVersion()
                .IsRequired();

            // Creation date
            builder.Property(e => e.CreationDateTime)
                .IsRequired();

            // Optional audit fields
            builder.Property(e => e.LastUpdateDateTime);
            builder.Property(e => e.DeleteDateTime);

            // Soft delete flag
            builder.Property(e => e.IsDeleted)
                .IsRequired();

            // Common conventions
            builder.HasQueryFilter(e => !e.IsDeleted); // automatically ignore soft-deleted entities
        }
    }
}
