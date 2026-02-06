using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts
{
    public sealed class ArchiveSqlContext : TransactionsContext
    {
        public ArchiveSqlContext(string cConnectionString, ILoggerFactory loggerFactory) : base(cConnectionString, loggerFactory)
        {
            this.ChangeTracker.AutoDetectChangesEnabled = false;
            
            //todo: check what other properties should set
        }

		protected override void OnConfiguring(DbContextOptionsBuilder options)
		{
			ConfigureContext(_cConnectionString, options);
		}

		protected override void OnModelCreating(ModelBuilder modelBuilder)
		{
			CreateModel(modelBuilder);
		}

		public override int SaveChanges()
        {
            throw new NotSupportedException();
        }

        public override Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default)
        {
            throw new NotSupportedException();
        }

        public override int SaveChanges(bool acceptAllChangesOnSuccess)
        {
            throw new NotSupportedException();
        }

        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            throw new NotSupportedException();
        }

    }
}
