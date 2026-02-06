using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Simulator.DbLayer.EF.Infrastructure.Configurations;
using Simulator.Shared.Models;
using Simulator.Shared.Models.EntityModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Simulator.DbLayer.EF.Infrastructure
{
    public class SimulatorDbContext : IdentityDbContext<IdentityUser>
    {
        public SimulatorDbContext(DbContextOptions<SimulatorDbContext> options) : base(options)
        {

        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            //optionsBuilder.UseLazyLoadingProxies();
        }

        public DbSet<Module> Modules { get; set; }
        public DbSet<ModuleApi> ModuleApis { get; set; }
        public DbSet<Scenario> Scenarios { get; set; }
        public DbSet<Condition> Conditions { get; set; }
        public DbSet<Area> Areas { get; set; }
        public DbSet<ApiKey> ApiKeys { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Template> Templates { get; set; }
        public DbSet<SPResponse> SPResponse { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.HasDefaultSchema("Simulator");
            foreach (var entityType in modelBuilder.Model.GetEntityTypes())
            {
                modelBuilder.Entity(entityType.ClrType).Property<DateTime>("CreationDate");
                modelBuilder.Entity(entityType.ClrType).Property<DateTime>("ModifyDate");
            }
            new ModuleConfiguration().Configure(modelBuilder.Entity<Module>());
            new ModuleApiConfiguration().Configure(modelBuilder.Entity<ModuleApi>());
            new ScenarioConfiguration().Configure(modelBuilder.Entity<Scenario>());
            new ConditionConfiguration().Configure(modelBuilder.Entity<Condition>());
            new UserConfiguration().Configure(modelBuilder.Entity<User>());
            new AreaConfiguration().Configure(modelBuilder.Entity<Area>());
            new ApiKeyConfiguration().Configure(modelBuilder.Entity<ApiKey>());
            new TemplateConfiguration().Configure(modelBuilder.Entity<Template>());
            new SPResponseConfiguration().Configure(modelBuilder.Entity<SPResponse>());
            base.OnModelCreating(modelBuilder);
        }
        public override Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default)
        {
            var entityList = ChangeTracker.Entries()
                                  .Where(x => /*x.Entity is ObjectModel &&*/
                                  x.State == EntityState.Added || x.State == EntityState.Modified);

            foreach (var entity in entityList)
            {
                if (entity.State == EntityState.Added)
                {
                    entity.Property("CreationDate").CurrentValue = DateTime.Now;
                }

                if (entity.State == EntityState.Modified)
                {
                    entity.Property("ModifyDate").CurrentValue = DateTime.Now;
                }
            }
            return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
        }
    }
}