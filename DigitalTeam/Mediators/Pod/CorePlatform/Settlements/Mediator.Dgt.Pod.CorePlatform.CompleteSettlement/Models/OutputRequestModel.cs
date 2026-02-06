using Mediator.Dgt.Pod.CorePlatform.CompleteSettlement.Helpers;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;

namespace Mediator.Dgt.Pod.CorePlatform.CompleteSettlement.Models
{
    public class OutputRequest
    {
        public static Dictionary<string, string> Create(InputRequest inputRequest, string transactionId, ILogger logger,
            bool isBranch , string toolCode, string returnDepositNumber)
        {
            if (inputRequest == null)
                return null;

            var queryString = new Dictionary<string, string>()
            {
                { "userId" , inputRequest.UserId},
                { "firstName" , inputRequest.FirstName},
                { "lastName" , inputRequest.LastName},
                { "amount" , inputRequest.Amount.ToSafeString()},
                { "currency" , inputRequest.Currency},
                { "toolCode" , toolCode},
                //{ "transactionId" , transactionId},
                { "uniqueId" , transactionId},
                { "toolId" , inputRequest.DestinationToolId},
            };
            if (isBranch)
                CommonHelper.AddOnNotNullOrEmpty(queryString, "branchCode", inputRequest.BranchCode);

            CommonHelper.AddOnNotNullOrEmpty(queryString, "guildCode", inputRequest.GuildCode);
            CommonHelper.AddOnNotNullOrEmpty(queryString, "wallet", inputRequest.Wallet);
            CommonHelper.AddOnNotNullOrEmpty(queryString, "description", inputRequest.Description);
            CommonHelper.AddOnNotNull(queryString, "sendSms", inputRequest.SendSms);
            CommonHelper.AddOnNotNullOrEmpty(queryString, "paymentId", inputRequest.PaymentId);
            CommonHelper.AddOnNotNull(queryString, "verificationNeeded", inputRequest.VerificationNeeded);
            CommonHelper.AddOnNotNull(queryString, "autoVerify", inputRequest.AutoVerify);
            //CommonHelper.AddOnNotNullOrEmpty(queryString, "uniqueId", inputRequest.UniqueId);
            CommonHelper.AddOnNotNullOrEmpty(queryString, "returnDepositNumber", returnDepositNumber);
            CommonHelper.AddOnNotNullOrEmpty(queryString, "detailType", inputRequest.DetailType);
            CommonHelper.AddOnNotNullOrEmpty(queryString, "sourceDescription", inputRequest.SourceDescription);
            CommonHelper.AddOnNotNullOrEmpty(queryString, "extraInfo", inputRequest.ExtraInfo);


            return queryString;
        }
    }
}