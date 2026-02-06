using Mediator.Dgt.PodDgt.GetBlockInfo.Helpers;
using Mediator.Dgt.PodDgt.GetBlockInfo.Models.InputRequests;
using System.Collections.Generic;

namespace Mediator.Dgt.PodDgt.GetBlockInfo.Models
{
    public class OutputRequest
    {
        public static Dictionary<string, string> CreateRequest(InputRequest inputRequest)
        {
            if (inputRequest == null)
                return null;

            var queryString = new Dictionary<string, string>()
            {
                { "size" , inputRequest.Size},
                { "offset" , inputRequest.Offset},
            };
            CommonHelper.CheckNotNull(queryString, "sheba", inputRequest.Iban);
            CommonHelper.CheckNotNull(queryString, "blockerId", inputRequest.BlockerId);
            CommonHelper.CheckNotNull(queryString, "blockInfoId", inputRequest.BlockId);
            CommonHelper.CheckNotNull(queryString, "blockInfoLetterCause", inputRequest.BlockLetterCause);
            CommonHelper.CheckNotNull(queryString, "blockInfoLetterNumber", inputRequest.BlockLetterNumber);
            CommonHelper.CheckNotNull(queryString, "currency", inputRequest.Currency);
            CommonHelper.CheckNotNull(queryString, "fromAmount", inputRequest.FromAmount);
            CommonHelper.CheckNotNull(queryString, "fromDate", inputRequest.FromDate);
            CommonHelper.CheckNotNull(queryString, "status", inputRequest.Status);
            CommonHelper.CheckNotNull(queryString, "toAmount", inputRequest.ToAmount);
            CommonHelper.CheckNotNull(queryString, "toDate", inputRequest.ToDate);
            CommonHelper.CheckNotNull(queryString, "uniqueId", inputRequest.TransactionId);
            CommonHelper.CheckNotNull(queryString, "type", inputRequest.Type);
            CommonHelper.CheckNotNull(queryString, "unblockerId", inputRequest.UnblockerId);
            CommonHelper.CheckNotNull(queryString, "unblockInfoLetterCause", inputRequest.UnblockLetterCause);
            CommonHelper.CheckNotNull(queryString, "unblockInfoLetterNumber", inputRequest.UnblockLetterNumber);
            CommonHelper.CheckNotNull(queryString, "userId", inputRequest.UserId);
            CommonHelper.CheckNotNull(queryString, "wallet", inputRequest.Wallet);
            return queryString;
        }
    }
}
