using MaintenanceSystem.Application.Modules.Imports;
using MaintenanceSystem.Domain.Entities.Common;
using Microsoft.EntityFrameworkCore;

namespace MaintenanceSystem.Infrastructure.Imports
{
    internal abstract class EntityImporter : IEntityImporter
    {
        public abstract ImportType Type { get; }

        public abstract int Order { get; }

        public virtual IReadOnlyList<ImportType> DependsOn => [];

        public abstract IReadOnlyList<ImportColumn> Columns { get; }

        public abstract Task ProcessAsync(IReadOnlyList<ImportRow> rows, ImportContext context, CancellationToken cancellationToken);

        /// <summary>
        /// Call after the row values were assigned to <paramref name="entity"/>; sets the row action.
        /// </summary>
        protected static void Track<TEntity>(ImportContext context, ImportRow row, TEntity entity, bool isNew)
            where TEntity : class
        {
            if (isNew)
            {
                context.Db.Add(entity);
                row.Action = ImportRowAction.Create;
                return;
            }

            var entry = context.Db.Entry(entity);
            entry.DetectChanges();

            row.Action = entry.State == EntityState.Unchanged
                ? ImportRowAction.Unchanged
                : ImportRowAction.Update;
        }
    }
}