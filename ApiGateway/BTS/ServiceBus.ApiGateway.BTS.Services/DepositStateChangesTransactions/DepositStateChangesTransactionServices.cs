using System;
using System.Threading.Tasks;
using BTM.Domain.DepositStateChangesTransactions;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.BTS.ApplicationService._0_Shared;
using ServiceBus.ApiGateway.BTS.Contracts._0_Shared;
using ServiceBus.ApiGateway.BTS.Contracts.DepositStateChangesTransactions;

namespace ServiceBus.ApiGateway.BTS.ApplicationService.DepositStateChangesTransactions
{
    public class DepositStateChangesTransactionServices : IDepositStateChangesTransactionServices
    {
        #region properties & constructors
        private readonly IMapper _mapper;
        private readonly ILogger _logger;
        private readonly IDepositStateChangesTransactionQueryRepository _repository;

        public DepositStateChangesTransactionServices(
            ILogger<DepositStateChangesTransactionServices> logger,
            IMapper mapper, 
            IDepositStateChangesTransactionQueryRepository repository)
        {
            _logger = logger;
            _mapper = mapper;
            _repository = repository;
        }

        #endregion

        public async Task<ApiResult<DepositStateChangesTransactionDTO>> GetBlockDepositDetailsAsync(AhkamTransactionFilterModel filter)
        {
             _logger.LogInformation($"Inquiry Trx AhkamBlockDepositTransaction");
            ApiResult<DepositStateChangesTransactionDTO> result;
            try
            {   
                var depositStateChanges = await _repository.GetDepositStateChangesByAsync(new AhkamTransactionFilter {
                    AccountNumber = filter.AccountNumber,
                    LetterNumber = filter.LetterNumber,
                    PersonCode = filter.PersonCode,
                    RequestId = filter.RequestId
                });

                if (depositStateChanges == null)
                    result = await ApiResultFailed<DepositStateChangesTransactionDTO>.Create("تراکنش یافت نشد.", 1108);
                else
                {
                    var depositStateChangesDto = _mapper.Map<DepositStateChangesTransactionDTO, DepositStateChangesTransaction>(depositStateChanges);
                    result = await ApiResultSuccess<DepositStateChangesTransactionDTO>.Create(depositStateChangesDto);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
                result = await ApiResultFailed<DepositStateChangesTransactionDTO>.Create(ex.Message);
            }

            _logger.LogInformation($"Inquiry Trx AhkamBlockDepositTransaction finished. Res: {result.ResultData}");
            return result;
        }
    }
}
