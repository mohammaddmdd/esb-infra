using Mediator.In.Core.RevokElectronicCheque.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mediator.In.Core.RevokElectronicCheque.Helpers
{
    public static class Validator
    {
        public static void RemoveAccessTokenAndSetAuthorization(DispatcherMessage dispatcherMessage)
        {
            if (!dispatcherMessage.RequestHeaders.ContainsKey("accessToken"))
            {
                throw new MediatorException("Invalid input", 1038, new List<ErrorItem> { new ErrorItem { Code = 2941, Desc = "", ParamName = "AccessToken", ParamPath = "Header" } });
            }
            else
            {
                dispatcherMessage.RequestHeaders["Authorization"] = new[] { dispatcherMessage.RequestHeaders["accessToken"].FirstOrDefault().ToString() };
                dispatcherMessage.RequestHeaders.Remove("accessToken");
            }
        }
        public static async Task CheckTransactionIdFormat(DispatcherMessage dispatcherMessage, IRequestManager requestManager, string transactionId)
        {
            if (!string.IsNullOrEmpty(transactionId))
            {
                var (success, rsCode) = await requestManager.CheckTransactionIdFormat(transactionId, dispatcherMessage.Client);
                if (!success)
                    throw new MediatorException("InvalidTrxFormat", rsCode);
            }
        }
    }
}