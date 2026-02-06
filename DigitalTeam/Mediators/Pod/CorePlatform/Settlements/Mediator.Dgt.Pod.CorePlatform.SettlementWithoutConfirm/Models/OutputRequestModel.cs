using Mediator.Dgt.Pod.CorePlatform.SettlementWithoutConfirm.Helpers;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Dgt.Pod.CorePlatform.SettlementWithoutConfirm.Models
{
    public class OutputRequest
    {
        public static Dictionary<string, string> Create(InputRequest inputRequest, string requestTransactionId, string wallet , string toolCode)
        {
            if (inputRequest == null)
                return null;

            var queryString = new Dictionary<string, string>()
            {
                { "toolCode" , toolCode},
                { "toolId" , inputRequest.DestinationToolId},
                { "amount" , inputRequest.Amount.ToSafeString()},
                { "uniqueId" , requestTransactionId}
            };

            CommonHelper.AddOnNotNullOrEmpty(queryString, "firstName", inputRequest.FirstName);
            CommonHelper.AddOnNotNullOrEmpty(queryString, "lastName", inputRequest.LastName);
            CommonHelper.AddOnNotNullOrEmpty(queryString, "guildCode", inputRequest.GuildCode);
            CommonHelper.AddOnNotNullOrEmpty(queryString, "wallet", wallet); 
            CommonHelper.AddOnNotNullOrEmpty(queryString, "currencyCode", inputRequest.Currency);
            CommonHelper.AddOnNotNullOrEmpty(queryString, "description", inputRequest.Description);
            CommonHelper.AddOnNotNullOrEmpty(queryString, "detailType", inputRequest.DetailType);
            CommonHelper.AddOnNotNullOrEmpty(queryString, "sourceDescription", inputRequest.SourceDescription);
            CommonHelper.AddOnNotNullOrEmpty(queryString, "paymentId", inputRequest.PaymentId);
            CommonHelper.AddOnNotNullOrEmpty(queryString, "extraInfo", inputRequest.ExtraInfo);



            return queryString;
        }
    }
}