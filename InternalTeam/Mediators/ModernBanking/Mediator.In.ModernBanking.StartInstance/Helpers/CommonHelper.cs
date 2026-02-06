using Mediator.In.ModernBanking.StartInstance.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Mediator.In.ModernBanking.StartInstance.Helpers
{
    public static class CommonHelper
    {
        public static void ValidateToken(IDispatcherMessage dispatcherMessage)
        {
            if (!dispatcherMessage.RequestHeaders.ContainsKey("AccessToken"))
                throw new MediatorException("Invalid input", 1038, new List<ErrorItem> { new ErrorItem { Code = 2941, Desc = "", ParamName = "AccessToken", ParamPath = "Header" } });
            else
                dispatcherMessage.RequestHeaders["Authorization"] = new[] { dispatcherMessage.RequestHeaders["AccessToken"].FirstOrDefault().ToString() };
        }

        public static async Task ValidateInputRequest(DispatcherMessage dispatcherMessage, IRequestManager requestManager, InputRequestModel inputRequestModel)
        {
            if (new[] { "1", "2", "3" }.Contains(inputRequestModel.TransactionTypeCode) && string.IsNullOrEmpty(inputRequestModel.Data?.DestinationDeposit))
            {
                throw new MediatorException("Invalid input request", 1038, new List<ErrorItem> { new ErrorItem { Code = 2941, Desc = "", ParamName = "DestinationDeposit", ParamPath = "Data.DestinationDeposit" } });
            }
            if (new[] { "2", "3", "4" }.Contains(inputRequestModel.TransactionTypeCode) && inputRequestModel.Data?.CentralBankTransferDetailType == null)
            {
                throw new MediatorException("Invalid input request", 1038, new List<ErrorItem> { new ErrorItem { Code = 2941, Desc = "", ParamName = "CentralBankTransferDetailType", ParamPath = "Data.CentralBankTransferDetailType" } });
            }
            if (new[] { "4" }.Contains(inputRequestModel.TransactionTypeCode))
            {
                if (inputRequestModel.Data?.BatchPayaInfos == null || !inputRequestModel.Data.BatchPayaInfos.Any() || inputRequestModel.Data.BatchPayaInfos.Any(x => x == null))
                {
                    throw new MediatorException("Invalid input request", 1038, new List<ErrorItem> { new ErrorItem { Code = 2941, Desc = "", ParamName = "BatchPayaInfos", ParamPath = "Data.BatchPayaInfos" } });
                }
                if (!string.IsNullOrEmpty(inputRequestModel.Data?.TransactionId))
                {
                    var (success, rsCode) = await requestManager.CheckTransactionIdFormat(inputRequestModel.Data?.TransactionId, dispatcherMessage.Client);
                    if (!success)
                        throw new MediatorException("InvaidTransactionId", rsCode);
                }
            }
        }
    }
}