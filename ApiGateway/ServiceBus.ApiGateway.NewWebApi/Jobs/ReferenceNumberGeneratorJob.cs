using Microsoft.EntityFrameworkCore;
using Quartz;
using ServiceBus.ApiGateway.Core.Infra.Cache;
using ServiceBus.ApiGateway.Infra.DataContext.EF;
using ServiceBus.JobProvider;

namespace ServiceBus.ApiGateway.NewWebApi.Jobs
{
	[DisallowConcurrentExecution]
	public class ReferenceNumberGeneratorJob : JobBase
	{
		private readonly ILogger<ReferenceNumberGeneratorJob> _logger;
		private readonly IServiceProvider _services;
		public ReferenceNumberGeneratorJob(
			JobManager jobManager,
			ILogger<ReferenceNumberGeneratorJob> logger,
			IServiceProvider services) : base(jobManager)
		{
			_logger = logger;
			_services = services;
		}

		public override async Task ExecuteActionAsync(IJobExecutionContext context)
		{
			try
			{
				using var scope = _services.CreateScope();
				using var dbContext = scope.ServiceProvider.GetRequiredService<BaseContext>();
				var cacheService = scope.ServiceProvider.GetRequiredService<IInfraCacheService>();
				var refSettings = await dbContext.ReferenceNumberSettings.Where(w => w.IsActive).ToListAsync();
				List<long> reserveList = null;
				foreach (var item in refSettings)
				{
					var firstItemList = await cacheService.ListGetByIndexAsync<long?>(item.Name, 0);
					if (firstItemList is null || item.Lastnumber >= firstItemList && item.Lastnumber - firstItemList <= item.ReserveCount / 2)
					{
						reserveList = Sequences.Range(item.Lastnumber + item.Seed ?? item.StartNumber, item.ReserveCount, item.Seed).Where(w => w <= item.EndNumber.GetValueOrDefault(long.MaxValue)).ToList();
						if (!reserveList.Any())
						{
							item.Lastnumber = null;
							reserveList = Sequences.Range(item.StartNumber, item.ReserveCount, item.Seed).Where(w => w <= item.EndNumber.GetValueOrDefault(long.MaxValue)).ToList();
						}

						var queueCount = await cacheService.QueuePushAsync(item.Name, reserveList);
						if (queueCount > 0)
						{
							item.Lastnumber = reserveList.Last();
							item.LastUpdate = DateTime.Now;
							await dbContext.SaveChangesAsync();
						}
					}

					_logger.LogInformation($"GeneratRef {item.Name} Count:{(reserveList is null ? 0 : reserveList.Count())} {reserveList?.FirstOrDefault(0)}/{reserveList?.LastOrDefault(0)}");
					reserveList = null;
				}
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, $"GeneratRef Error: {ex.Message}.");
			}
		}
	}

	public static class Sequences
	{
		public static IEnumerable<long> Range(long? start, int count, int? seed = 1)
		{
			int counter = 0;
			while (counter < count)
			{
				yield return start.GetValueOrDefault();
				start += seed;
				counter++;
			}
		}
	}
}
