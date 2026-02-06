using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BTM.Domain.TransferCards;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.BTS.ApplicationService._0_Shared;
using ServiceBus.ApiGateway.BTS.Contracts._0_Shared;
using ServiceBus.ApiGateway.BTS.Contracts.TransferCardToCards;

namespace ServiceBus.ApiGateway.BTS.ApplicationService.TransferCards
{
    public class TransferCardServices : ITransferCardServices
    {
        #region properties & constructors

        private readonly ITransferCardQueryRepository _repository;
        private readonly IMapper _mapper;
        private readonly ILogger _logger;

        public TransferCardServices(ILogger<TransferCardServices> logger,
            IMapper mapper,
            ITransferCardQueryRepository repository)
        {
            _logger = logger;
            _mapper = mapper;
            _repository = repository;
        }

        #endregion
        public async Task<ApiResult<List<TransferCardDTO>>> GetTransferCardToCardTransactionAsync(TransferCardFilter filter)
        {
            _logger.LogInformation($"RId-{filter.RequestId}- Inquiry Trx TransferCard");

            ApiResult<List<TransferCardDTO>> result = null;
            try
            {
                if (string.IsNullOrEmpty(filter.TransactionId) && string.IsNullOrEmpty(filter.ApprovalCode))
                {
                    _logger.LogWarning($"RId-{filter.RequestId}- TransactionId and ApprovalCode is null");
                    return await ApiResultFailed<List<TransferCardDTO>>.Create();
                }

                var transferCards = await _repository.GetTransferCardToCardTransactionAsync(new TransferCardDomainFilter
                {
                    RequestId = filter.RequestId,
                    ApprovalCode = filter.ApprovalCode,
                    CheckSuccessStatus = filter.CheckSuccessStatus,
                    TransactionId = filter.TransactionId,
                    TransactionTypes = filter.TransactionTypes
                });

                if (transferCards != null && transferCards.Any())
                {
                    var transferCardDtos = _mapper.Map<TransferCardDTO, TransferCardTransaction>(transferCards);
                    result = await ApiResultSuccess<List<TransferCardDTO>>.Create(transferCardDtos);

                }
                else
                    result = await ApiResultFailed<List<TransferCardDTO>>.Create("تراکنش یافت نشد", 1108);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"RId- {filter.RequestId}- " + ex.Message);
                result = await ApiResultFailed<List<TransferCardDTO>>.Create(ex.Message);
            }

            _logger.LogInformation($"RId-{filter.RequestId}- Inquiry Trx TransferCard finished. Res: {result.ResultData}");
            return result;
        }
    }
}
