using Mediator.In.Core.UnblockDepositWithdraw.Start.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Mediator.In.Core.UnblockDepositWithdraw.Start.Helper
{
    public class Validator
    {
        public static async Task CheckTransactionId(DispatcherMessage dispatcherMessage, IRequestManager requestManager, InputRequestModel requestModel)
        {
            if (string.IsNullOrEmpty(requestModel.TransactionId))
            {
                var transactionId = await requestManager.GenerateNewTid(dispatcherMessage.Client, true);
                requestModel.TransactionId = transactionId;
            }
            else
            {
                var (isSuccess, rsCode) = await requestManager.CheckTransactionIdFormat(requestModel.TransactionId, dispatcherMessage.Client);
                if (!isSuccess)
                {
                    throw new MediatorException("InvalidTrxFormat", 1038, new List<ErrorItem>()
                    {
                        new ErrorItem { Code = rsCode,
                        ParamName = "TransactionId",
                        ParamPath="TransactionId"
                        }
                    }
                    );
                }
            }
        }
    }
}
