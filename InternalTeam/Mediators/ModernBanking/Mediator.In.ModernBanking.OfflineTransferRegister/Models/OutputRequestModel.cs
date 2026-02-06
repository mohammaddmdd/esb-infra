using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System.Collections.Generic;

namespace Mediator.In.ModernBanking.OfflineTransferRegister.Models
{
    public class OutputRequestModel
    {
        public static byte[] Create(InputRequestModel requestModel, DispatcherMessage dispatcherMessage)
        {
            if (!string.IsNullOrEmpty(requestModel.NationalCode))
        {
                if (dispatcherMessage.RequestHeaders.ContainsKey("NationalCode"))
                    dispatcherMessage.RequestHeaders.Remove("NationalCode");
                dispatcherMessage.RequestHeaders.Add("NationalCode", new string[] { requestModel.NationalCode });
            }
            var RequestBody = new Dictionary<string, object>
                {
                   { "sourceDepositNumber",requestModel.SourceDepositNumber},
                   { "commitssionDepositNumber",requestModel.CommitssionDepositNumber},
                   { "returnDepositNumber",requestModel.ReturnDepositNumber},
                   { "branchCode",requestModel.BranchCode},
                   { "destinations",requestModel.Destinations},
                   { "documentTrackId",requestModel.DocumentTrackId},
                };
            return RequestBody.ToJson().ConvertToBytes();
        }
    }
}