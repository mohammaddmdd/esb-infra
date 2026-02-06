using Mediator.Dgt.Pod.CorePlatform.PodSettlementIssueDoc.Helpers;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Dgt.Pod.CorePlatform.PodSettlementIssueDoc.Models
{
    public class OutputRequest
    {

        public static Dictionary<string, string> Create(InputRequest inputRequest, string RequestTransactionId)
        {
            if (inputRequest == null)
                return null;

            var queryString = new Dictionary<string, string>()
            {

                { "firstName" , inputRequest.FirstName},
                { "lastName" , inputRequest.LastName},
                { "amount" , inputRequest.Amount.ToSafeString()},
                { "toolCode" , inputRequest.ToolCode},
                { "toolId" , inputRequest.DestinationToolId },
                { "referenceNumber" ,inputRequest.EndToEndId}
            };

            CommonHelper.AddOnNotNullOrEmpty(queryString, "userId", inputRequest.UserId);
            CommonHelper.AddOnNotNullOrEmpty(queryString, "guildCode", inputRequest.GuildCode);
            CommonHelper.AddOnNotNullOrEmpty(queryString, "wallet", inputRequest.Wallet);
            CommonHelper.AddOnNotNullOrEmpty(queryString, "currency", inputRequest.Currency);
            CommonHelper.AddOnNotNullOrEmpty(queryString, "description", inputRequest.Description);
            CommonHelper.AddOnNotNullOrEmpty(queryString, "paymentId", inputRequest.PaymentId);
            CommonHelper.AddOnNotNullOrEmpty(queryString, "uniqueId", RequestTransactionId);
            CommonHelper.AddOnNotNullOrEmpty(queryString, "sourceDescription", inputRequest.SourceDescription);
            CommonHelper.AddOnNotNullOrEmpty(queryString, "returnDepositNumber", inputRequest.ReturnDepositNumber);
            CommonHelper.AddOnNotNullOrEmpty(queryString, "detailType", inputRequest.DetailType);
            CommonHelper.AddOnNotNullOrEmpty(queryString, "podTransactionId", inputRequest.OriginalTransactionId);
            CommonHelper.AddOnNotNullOrEmpty(queryString, "esbTransactionId", RequestTransactionId);//TransactionId



            return queryString;
        }



        //public static List<KeyValuePair<string, string>> Create(InputRequest inputRequest, string RequestTransactionId)
        //{
        //    if (inputRequest == null)
        //        return null;


        //    var urlEncodedParams = new List<KeyValuePair<string, string>>();
        //    urlEncodedParams.AddRange(new List<KeyValuePair<string, string>>()
        //    {
        //        new KeyValuePair<string, string>("userId", inputRequest.UserId),
        //        new KeyValuePair<string, string>("firstName",  inputRequest.FirstName),
        //        new KeyValuePair<string, string>("lastName", inputRequest.LastName),
        //        new KeyValuePair<string, string>("amount", inputRequest.Amount.ToSafeString()),
        //        new KeyValuePair<string, string>("toolCode", inputRequest.ToolCode),
        //        new KeyValuePair<string, string>("toolId", inputRequest.DestinationToolId)

        //    });


        //    CommonHelper.AddOnNotNullOrWhiteSpace(urlEncodedParams, "guildCode", inputRequest.GuildCode);
        //    CommonHelper.AddOnNotNullOrWhiteSpace(urlEncodedParams, "wallet", inputRequest.Wallet);
        //    CommonHelper.AddOnNotNullOrWhiteSpace(urlEncodedParams, "currency", inputRequest.Currency);
        //    CommonHelper.AddOnNotNullOrWhiteSpace(urlEncodedParams, "description", inputRequest.Description);
        //    CommonHelper.AddOnNotNullOrWhiteSpace(urlEncodedParams, "paymentId", inputRequest.PaymentId);
        //    CommonHelper.AddOnNotNullOrWhiteSpace(urlEncodedParams, "uniqueId", RequestTransactionId);
        //    CommonHelper.AddOnNotNullOrWhiteSpace(urlEncodedParams, "sourceDescription", inputRequest.SourceDescription);
        //    CommonHelper.AddOnNotNullOrWhiteSpace(urlEncodedParams, "returnDepositNumber", inputRequest.ReturnDepositNumber);
        //    CommonHelper.AddOnNotNullOrWhiteSpace(urlEncodedParams, "detailType", inputRequest.DetailType);
        //    CommonHelper.AddOnNotNullOrWhiteSpace(urlEncodedParams, "podTransactionId", inputRequest.OriginalTransactionId);
        //    CommonHelper.AddOnNotNullOrWhiteSpace(urlEncodedParams, "esbTransactionId", RequestTransactionId);
        //    CommonHelper.AddOnNotNullOrWhiteSpace(urlEncodedParams, "referenceNumber", inputRequest.EndToEndId);


        //    return urlEncodedParams;
        //}

    }
}
