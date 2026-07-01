using System;
using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using NexaFlow.Core.Entities;
using NexaFlow.Core.Entities.Base;
using NexaFlow.Core.Interfaces;

namespace NexaFlow.Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        private readonly ICurrentTenantService _tenantService;

        public AppDbContext(DbContextOptions<AppDbContext> options, ICurrentTenantService tenantService)
            : base(options)
        {
            _tenantService = tenantService;
        }

        public DbSet<Tenant> Tenants => Set<Tenant>();
        public DbSet<User> Users => Set<User>();
        public DbSet<AttendanceRecord> AttendanceRecords => Set<AttendanceRecord>();
        public DbSet<LeaveRequest> LeaveRequests => Set<LeaveRequest>();
        public DbSet<Product> Products => Set<Product>();
        public DbSet<StockMovement> StockMovements => Set<StockMovement>();
        public DbSet<WorkflowRule> WorkflowRules => Set<WorkflowRule>();
        public DbSet<WorkflowLog> WorkflowLogs => Set<WorkflowLog>();

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Tenant>(entity =>
            {
                entity.HasIndex(x => x.Slug).IsUnique();
                entity.Property(x => x.Name).HasMaxLength(200).IsRequired();
                entity.Property(x => x.Slug).HasMaxLength(200).IsRequired();
                entity.Property(x => x.Plan).HasMaxLength(100).IsRequired();
                entity.Property(x => x.IsActive).HasDefaultValue(true);
            });

            builder.Entity<User>(entity =>
            {
                entity.HasIndex(x => x.Email).IsUnique();
                entity.Property(x => x.Email).HasMaxLength(200).IsRequired();
                entity.Property(x => x.PasswordHash).HasMaxLength(500).IsRequired();
                entity.Property(x => x.Role).HasMaxLength(100).IsRequired();
                entity.Property(x => x.FirstName).HasMaxLength(100).IsRequired();
                entity.Property(x => x.LastName).HasMaxLength(100).IsRequired();
                entity.HasOne(x => x.Tenant)
                    .WithMany()
                    .HasForeignKey(x => x.TenantId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            builder.Entity<Product>(entity =>
            {
                entity.Property(x => x.UnitPrice).HasPrecision(18, 2);
            });

            ApplyGlobalQueryFilters(builder);
        }

        private void ApplyGlobalQueryFilters(ModelBuilder builder)
        {
            foreach (var entityType in builder.Model.GetEntityTypes())
            {
                if (!typeof(BaseEntity).IsAssignableFrom(entityType.ClrType))
                {
                    continue;
                }

                var parameter = Expression.Parameter(entityType.ClrType, "e");
                Expression? filter = null;

                var isDeletedProperty = entityType.ClrType.GetProperty(nameof(BaseEntity.IsDeleted));
                if (isDeletedProperty != null && isDeletedProperty.PropertyType == typeof(bool))
                {
                    var propertyExpression = Expression.Property(parameter, isDeletedProperty);
                    var notDeletedExpression = Expression.Equal(propertyExpression, Expression.Constant(false));
                    filter = notDeletedExpression;
                }

                if (typeof(TenantEntity).IsAssignableFrom(entityType.ClrType))
                {
                    var tenantIdProperty = entityType.ClrType.GetProperty(nameof(TenantEntity.TenantId));
                    if (tenantIdProperty != null)
                    {
                        var tenantIdExpression = Expression.Property(parameter, tenantIdProperty);
                        var tenantServiceTenantId = Expression.Property(Expression.Constant(_tenantService), nameof(ICurrentTenantService.TenantId));
                        var tenantMatchExpression = Expression.Equal(tenantIdExpression, tenantServiceTenantId);
                        filter = filter == null ? tenantMatchExpression : Expression.AndAlso(filter, tenantMatchExpression);
                    }
                }

                if (filter != null)
                {
                    var lambda = Expression.Lambda(filter, parameter);
                    builder.Entity(entityType.ClrType).HasQueryFilter(lambda);
                }
            }
        }
    }
}
