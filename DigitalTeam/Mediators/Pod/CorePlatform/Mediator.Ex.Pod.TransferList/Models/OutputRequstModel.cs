using Mediator.Ex.Pod.TransferList.Helpers;
using Mediator.Ex.Pod.TransferList.Interfaces;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;

namespace Mediator.Ex.Pod.TransferList.Models
{
    public class OutputRequstModel
    {
        internal static Dictionary<string, string> Create(IInputRequest inputRequest)
        {
            if (inputRequest == null)
                return null;

            var queryString = new Dictionary<string, string>
            {
                { "offset", inputRequest.Offset.ToSafeString() },
                { "size", inputRequest.Size.ToSafeString() }
            };

            CommonHelper.CheckNotNull(queryString, inputRequest.SrcUserId, "srcUserId");
            CommonHelper.CheckNotNull(queryString, inputRequest.Wallet, "wallet");
            CommonHelper.CheckNotNull(queryString, inputRequest.ToolCode, "toolCode");
            CommonHelper.CheckNotNull(queryString, inputRequest.ToolId, "toolId");
            CommonHelper.CheckNotNull(queryString, inputRequest.Type, "type");
            CommonHelper.CheckNotNull(queryString, inputRequest.FromAmount, "fromAmount");
            CommonHelper.CheckNotNull(queryString, inputRequest.ToAmount, "toAmount");
            CommonHelper.CheckNotNull(queryString, inputRequest.TransactionId, "uniqueId");
            CommonHelper.CheckNotNull(queryString, inputRequest.FromDate, "fromDate");
            CommonHelper.CheckNotNull(queryString, inputRequest.ToDate, "toDate");

            return queryString;
        }       
    }
}
