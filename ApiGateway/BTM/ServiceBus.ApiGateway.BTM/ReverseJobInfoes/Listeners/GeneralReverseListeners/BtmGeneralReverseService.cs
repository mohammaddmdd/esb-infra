using System;
using System.Threading.Tasks;
using BTM.Domain.Transactions.Exceptions;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.BTM.ApplicationServices.Transactions;

namespace ServiceBus.ApiGateway.BTM.ReverseJobInfoes.Listeners.GeneralReverseListeners
{
    public class BtmGeneralReverseService : IBtmGeneralReverseHandler
    {
        #region properties & constructors
        private readonly ITransactionApplicationServices _transactionApplicationServices;
        private readonly ILogger<BtmGeneralReverseService> _logger;

        public BtmGeneralReverseService(ILogger<BtmGeneralReverseService> logger, ITransactionApplicationServices transactionApplicationServices)
        {
            _logger = logger;
            _transactionApplicationServices = transactionApplicationServices;
        }
        #endregion

        public async Task<BtmGeneralReverseResponse> Reverse(BtmGeneralReverseRequest btmGeneralReverseRequest)
        {
            try
            {
                var reverseResult = await _transactionApplicationServices.ReverseAndGetReversedCollectionAsync(btmGeneralReverseRequest.TransactionId, "Failed", btmGeneralReverseRequest.Token, btmGeneralReverseRequest.ForceReverse);
                return new BtmGeneralReverseResponse
                {
                    IsSuccess = true,
                    Data = reverseResult
                };
            }
            catch (TransacionException ex)
            {
                return new BtmGeneralReverseResponse
                {
                    IsSuccess = false,
                    Message = ex.Message,
                    RsCode = ex.Code
                };
            }
            catch (AlreadyReversedTransactionException ex)
            {
                return new BtmGeneralReverseResponse
                {
                    IsSuccess = true,
                    Data = ex.ReversedData
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"RId: {btmGeneralReverseRequest.TransactionId}");
                return new BtmGeneralReverseResponse
                {
                    IsSuccess = false
                };
            }
        }
    }
}