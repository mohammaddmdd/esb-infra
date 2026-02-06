using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Threading.Tasks;
using BTM.Domain.PayaTransactions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.BTM.Helpers;
using ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts;
using ServiceBus.ApiGateway.BTM.Persistense.EF.PayaTransactions;
using ServiceBus.ApiGateway.BTS.ApplicationService._0_Shared;
using ServiceBus.ApiGateway.BTS.Contracts._0_Shared;
using ServiceBus.ApiGateway.BTS.Contracts.PayaTransactions;

namespace ServiceBus.ApiGateway.BTS.ApplicationService.PayaTransactions
{
	public class PayaTranasctinServices : IPayaTranasctinServices
	{
		#region properties & constructors

		private readonly IPayaTransactionRepository _repository;
		private readonly IConfiguration configuration;
		private readonly IMapper _mapper;
		private readonly ILogger _logger;
		private readonly ArchiveSqlContext archiveSqlContext;

		public PayaTranasctinServices(ILogger<PayaTranasctinServices> logger, ArchiveSqlContext archiveSqlContext,
			IMapper mapper,
			IPayaTransactionRepository repository,
			IConfiguration configuration)
		{
			_repository = repository;
			this.configuration = configuration;
			_logger = logger;
			this.archiveSqlContext = archiveSqlContext;
			_mapper = mapper;
		}

		#endregion
		public async Task<ApiResult<List<PayaTransactionDTO>>> GetFilteredPayaTransactionListAsync(PayaTransactionFilter filter)
		{
			_logger.LogInformation($"RId-{filter.RequestId}- Get Paya Trx");

			ApiResult<List<PayaTransactionDTO>> result = null;
			try
			{
				var payaFilter = new PayaFilter
				{
					RequestId = filter.RequestId,
					DestinationIbans = filter.DestinationIbans,
					EndToEndIds = filter.EndToEndIds,
					FromAmount = filter.FromAmount,
					FromRegistrationDate = filter.FromRegistrationDate,
					FromTransferDate = filter.FromTransferDate,
					ReferenceNumbers = filter.ReferenceNumbers,
					SourceIbans = filter.SourceIbans,
					ToAmount = filter.ToAmount,
					ToRegistrationDate = filter.ToRegistrationDate,
					ToTransferDate = filter.ToTransferDate,
					TrackingNumbers = filter.TrackingNumbers,
					TransferType = filter.TransferType,
					BypassTrxDate = filter.BypassTrxDate
				};

				var payaTransactions = await _repository.GetPayaTransactionsByAsync(payaFilter);

				if (payaTransactions.Count == 0 && configuration.GetSection("IsCheckArchiveContext").Get<bool>())
				{
					payaTransactions = await PayaTransactionRepository.GetPaya(archiveSqlContext, payaFilter);
				}

				if (payaTransactions.Count > 0)
				{
					payaTransactions.Where(x => !x.IsDirectVerify.HasValue).ToList().ForEach(x => x.IsDirectVerify = false);
					var payaTransactionDtos = _mapper.Map<PayaTransactionDTO, PayaTransaction>(payaTransactions);
					result = await ApiResultSuccess<List<PayaTransactionDTO>>.Create(payaTransactionDtos);
				}
				else
					result = await ApiResultFailed<List<PayaTransactionDTO>>.Create();
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, ex.Message);
				result = await ApiResultFailed<List<PayaTransactionDTO>>.Create(ex.Message);
			}
			_logger.LogInformation($"RId-{filter.RequestId}- Get Paya Trx finished. Res: {result.ResultData?.ToSafeJson()}.");

			return result;
		}
	}
}
