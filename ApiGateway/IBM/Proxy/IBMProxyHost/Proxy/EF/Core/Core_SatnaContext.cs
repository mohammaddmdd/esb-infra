//using IBMProxy.EF.Core.Models;
//using IBMProxy.EF.Core.OracleConfigs;
//using Microsoft.EntityFrameworkCore;
//using Microsoft.EntityFrameworkCore.Diagnostics;

//namespace IBMProxy.EF.Core
//{
//	public class Core_SatnaContext : DbContext
//	{
//		private readonly string _connectionString;

//		public Core_SatnaContext(string connectionString)
//		{
//			_connectionString = connectionString;
//		}

//		public DbSet<CBToProxy> CBToProxies { get; set; }
//		public DbSet<ProxyToCB> ProxyToCBies { get; set; }

//		protected override void OnModelCreating(ModelBuilder modelBuilder)
//		{
//			CreateModel(modelBuilder);
//		}


//		protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
//		{
//			optionsBuilder
//				.ConfigureWarnings(warnings => warnings.Ignore(CoreEventId.NavigationBaseIncludeIgnored))
//				.UseOracle(_connectionString,
//								options =>
//								{
//									options.CommandTimeout(2000000);
//									options.MigrationsHistoryTable("A0ESBMIGRATIONSHISTORY", "SATNA");
//									options.UseOracleSQLCompatibility(OracleSQLCompatibility.DatabaseVersion19);
//								})
//				.UseUpperCaseNamingConvention();
//		}

//		public void CreateModel(ModelBuilder modelBuilder)
//		{
//			modelBuilder.HasDefaultSchema("SATNA");
//			modelBuilder.ApplyConfiguration(new CBToProxyConfiguration());
//			modelBuilder.ApplyConfiguration(new ProxyToCBConfiguration());
//		}
//	}
//}
