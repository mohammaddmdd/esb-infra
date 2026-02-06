using Microsoft.EntityFrameworkCore;
using TransactionService.Models;

namespace TransactionService.Data
{
    public class TransactionsContext : DbContext
    {
        public DbSet<Transaction> Transactions { get; set; }
        public DbSet<CoreTransaction> CoreTransactions { get; set; }
        public DbSet<ArdTransaction> ArdTransactions { get; set; }
        public DbSet<CancelTransaction> CancelTransactions { get; set; }

        public DbSet<ReverseJobInfo> ReverseJobInfos { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            options.UseSqlServer("Data Source=10.100.8.22;Initial Catalog=EsbEndVersion;Persist Security Info=True;User ID=MBS;Password=lugld5632UB;");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.HasDefaultSchema("Transaction");
            //modelBuilder.Entity<Transaction>().Property(t => t.TransactionId).ValueGeneratedOnAddOrUpdate(); ;
            //modelBuilder.Entity<CoreTransaction>().Property(t => t.Id).ValueGeneratedOnAddOrUpdate(); ;

        }
    }
}
