using Mediator.Dgt.PodNotinou.CalculateImmediateInvoice.Helpers;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;

namespace Mediator.Dgt.PodNotinou.CalculateImmediateInvoice.Models
{
    internal class OutputRequest
    {
        public static Dictionary<string, string> Create(InputRequest inputRequest, ILogger logger)
        {
            if (inputRequest == null)
                return null;

            var queryString = new Dictionary<string, string>()
            {
                { "primaryId", inputRequest.PrimaryId },
                { "primaryIdType", inputRequest.PrimaryIdType },
                { "owner", inputRequest.Owner.ToSafeString() }
            };

            CommonHelper.AddOnNotNullOrWhiteSpace(queryString, "secondaryId", inputRequest.SecondaryId);
            CommonHelper.AddOnNotNullOrWhiteSpace(queryString, "secondaryIdType", inputRequest.SecondaryIdType);
            CommonHelper.AddOnNotNullOrWhiteSpace(queryString, "timeType", inputRequest.TimeType);
            CommonHelper.AddOnNotNullOrWhiteSpace(queryString, "fromDate", inputRequest.FromDate);
            CommonHelper.AddOnNotNullOrWhiteSpace(queryString, "toDate", inputRequest.ToDate);

            return queryString;
        }
    }
}