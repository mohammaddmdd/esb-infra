using Mediator.Dgt.Pod.CorePlatform.InquiryCompleteSettlement.Helpers;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;

namespace Mediator.Dgt.Pod.CorePlatform.InquiryCompleteSettlement.Models
{
    public class OutputRequest
    {
        public static Dictionary<string, string> Create(InputRequest inputRequest, string requestTransactionId)
        {
            if (inputRequest == null)
                return null;

            var queryString = new Dictionary<string, string>()
            {
                { "offset" , inputRequest.Offset.ToSafeString()},
                { "size" , inputRequest.Size.ToSafeString()}
            };

            CommonHelper.AddOnNotNullOrEmpty(queryString, "userId", inputRequest.UserId);
            CommonHelper.AddOnNotNullOrEmpty(queryString, "statusCode", inputRequest.StatusCode);
            CommonHelper.AddOnNotNullOrEmpty(queryString, "currencyCode", inputRequest.Currency);
            CommonHelper.AddOnNotNull(queryString, "fromAmount", inputRequest.FromAmount);
            CommonHelper.AddOnNotNull(queryString, "toAmount", inputRequest.ToAmount);
            CommonHelper.AddOnNotNullOrEmpty(queryString, "fromDate", inputRequest.FromDate);
            CommonHelper.AddOnNotNullOrEmpty(queryString, "toDate", inputRequest.ToDate);
            //CommonHelper.AddOnNotNullOrEmpty(queryString, "uniqueId", inputRequest.UniqueId);
            CommonHelper.AddOnNotNullOrEmpty(queryString, "uniqueId", requestTransactionId);
            CommonHelper.AddOnNotNullOrEmpty(queryString, "wallet", inputRequest.Wallet);
            CommonHelper.AddOnNotNull(queryString, "id", inputRequest.SettlementId);
            CommonHelper.AddOnNotNullOrEmpty(queryString, "firstName", inputRequest.FirstName);
            CommonHelper.AddOnNotNullOrEmpty(queryString, "lastName", inputRequest.LastName);
            CommonHelper.AddOnNotNullOrEmpty(queryString, "toolCode", inputRequest.ToolCode);
            CommonHelper.AddOnNotNullOrEmpty(queryString, "toolId", inputRequest.DestinationToolId);
            CommonHelper.AddOnNotNull(queryString, "invoiceId", inputRequest.InvoiceId);
            CommonHelper.AddOnNotNullOrEmpty(queryString, "paymentId", inputRequest.PaymentId);
            CommonHelper.AddOnNotNullOrEmpty(queryString, "referenceId", inputRequest.ReferenceId);
            //CommonHelper.AddOnNotNullOrEmpty(queryString, "esbRequestTransactionId", requestTransactionId);

            return queryString;
        }
    }
}