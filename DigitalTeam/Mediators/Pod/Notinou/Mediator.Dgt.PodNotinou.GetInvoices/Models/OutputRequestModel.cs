using System.Collections.Generic;
using Mediator.Dgt.PodNotinou.GetInvoices.Helpers;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Dgt.PodNotinou.GetInvoices.Models
{
    internal class OutputRequest
    {
        public static Dictionary<string, string> Create(InputRequest inputRequest)
        {
            if (inputRequest == null)
                return null;

            var queryString = new Dictionary<string, string>()
            {
                { "primaryId", inputRequest.PrimaryId },
                { "primaryIdType", inputRequest.PrimaryIdType },
                { "owner", inputRequest.Owner.ToSafeString() }
            };

            CommonHelper.AddOnNotNull(queryString, "invoiceId", inputRequest.InvoiceId);
            CommonHelper.AddOnNotNullOrEmpty(queryString, "requestId", inputRequest.RequestId);
            CommonHelper.AddOnNotNull(queryString, "invoiceSettingId", inputRequest.InvoiceSettingId);
            CommonHelper.AddOnNotNull(queryString, "size", inputRequest.Size);
            CommonHelper.AddOnNotNull(queryString, "offset", inputRequest.Offset);

            return queryString;
        }
    }

}
