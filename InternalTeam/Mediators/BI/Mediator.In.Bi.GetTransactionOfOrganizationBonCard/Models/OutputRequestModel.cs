using Mediator.In.Bi.GetTransactionOfOrganizationBonCard.Helpers;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.In.Bi.GetTransactionOfOrganizationBonCard.Models
{
    public class OutputRequest
    {
        public static void Create(InputRequestModel inputRequest, DispatcherMessage dispatcherMessage, ILogger logger)
        {
            string fromTime = inputRequest.FromDate.Substring(10, 9).Replace(":","");
            string toTime = inputRequest.ToDate.Substring(10, 9).Replace(":", "");
            dispatcherMessage.EndPointModel.QueryStrings = new Dictionary<string, string>()
            {
                { "V_DATE_FROM", inputRequest.FromDate.ToGregorianDateTimeStringWithFormat("yyyy/MM/dd HH:mm:ss", "yyyy-MM-dd HH:mm:ss")},
                { "V_DATE_TO", inputRequest.ToDate.ToGregorianDateTimeStringWithFormat("yyyy/MM/dd HH:mm:ss", "yyyy-MM-dd HH:mm:ss")},
                { "depositNumber", inputRequest.DepositNumber},
                { "Ifxtypes", inputRequest.TransactionTypeCode},
                { "rsCodes", inputRequest.ResultCode},
                { "organizationId", inputRequest.OrganizationId}
            };

            CommonHelper.AddIfNotNull(dispatcherMessage, "v_cardpan", inputRequest.CardNumber);
            CommonHelper.AddIfNotNull(dispatcherMessage, "amountfrom", inputRequest.AmountFrom);
            CommonHelper.AddIfNotNull(dispatcherMessage, "amountto", inputRequest.AmountTo);
            CommonHelper.AddIfNotNull(dispatcherMessage, "V_TIME_FROM", fromTime);
            CommonHelper.AddIfNotNull(dispatcherMessage, "V_TIME_TO", toTime);
            CommonHelper.AddIfNotNull(dispatcherMessage, "V_PAGE", inputRequest.Page);
            CommonHelper.AddIfNotNull(dispatcherMessage, "V_SIZE", inputRequest.Size);

        }

    }
}
