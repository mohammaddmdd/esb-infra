using Mediator.In.Cms.CloseCardAccount.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Mediator.In.Cms.CloseCardAccount.Helpers
{
    internal class Validator
    {
        public static async Task ValidateInputRequestAsync(DispatcherMessage dispatcherMessage, IRequestManager requestManager, InputRequestModel inputRequestModel)
        {
            var (success, rsCode) = await requestManager.CheckTransactionIdFormat(inputRequestModel.TransactionId, dispatcherMessage.Client);
            if (!success)
            {
                throw new MediatorException("Invalid TransactionId", 1038,
                    new List<ErrorItem>
                    {
                        new ErrorItem { Code = rsCode, Desc = "", ParamName = "TransactionId" }
                    });
            }

            if (string.IsNullOrEmpty(inputRequestModel.FileNumber) && string.IsNullOrEmpty(inputRequestModel.CardNumber))
            {
                throw new MediatorException("Invalid input", 1038,
                    new List<ErrorItem>
                    {
                        new ErrorItem { Code = 2941, Desc = "", ParamName = "FileNumber" },
                        new ErrorItem { Code = 2941, Desc = "", ParamName = "CardNumber" }
                    });
            }
        }
    }
}
