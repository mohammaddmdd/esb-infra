using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using Mediator.Ex.PodIpg.ListDeligationRuleBrief.Helpers;

namespace Mediator.Ex.PodIpg.ListDeligationRuleBrief.Models
{
    public class OutputRequest
    {
        internal static Dictionary<string, string> CreateRequest(InputRequest inputRequest)
        {
            if (inputRequest == null)
                return null;

            var outputParams = new Dictionary<string, string>();

            CommonHelper.CheckNullString(outputParams, "id", inputRequest.Id.ToSafeString());
            CommonHelper.CheckNullString(outputParams, "delegatorId", inputRequest.DelegatorId.ToSafeString());
            CommonHelper.CheckNullString(outputParams, "GuildCode", inputRequest.GuildCode);
            CommonHelper.CheckNullString(outputParams, "wallet", inputRequest.Wallet);
            CommonHelper.CheckNullString(outputParams, "periodCode", inputRequest.PeriodCode);
            CommonHelper.CheckNullString(outputParams, "fromStartDate", inputRequest.FromStartDate);
            CommonHelper.CheckNullString(outputParams, "toStartDate", inputRequest.ToStartDate);
            CommonHelper.CheckNullString(outputParams, "fromExpireDate", inputRequest.FromExpireDate);
            CommonHelper.CheckNullString(outputParams, "toExpireDate", inputRequest.ToExpireDate);
            CommonHelper.CheckNullString(outputParams, "fromAmount", inputRequest.FromAmount);
            CommonHelper.CheckNullString(outputParams, "toAmount", inputRequest.ToAmount);
            CommonHelper.CheckNullString(outputParams, "description", inputRequest.Description);
            CommonHelper.CheckNullString(outputParams, "userId", inputRequest.UserId);
            CommonHelper.CheckNullString(outputParams, "permittedGuildCode", inputRequest.PermittedGuildCode);
            CommonHelper.CheckNullString(outputParams, "permittedBusinessId", inputRequest.PermittedBusinessId);
            CommonHelper.CheckNullString(outputParams, "permittedProductId", inputRequest.PermittedProductId);
            CommonHelper.CheckNullString(outputParams, "currencyCode", inputRequest.CurrencyCode);
            CommonHelper.CheckNullString(outputParams, "offset", inputRequest.Offset.ToSafeString());
            CommonHelper.CheckNullString(outputParams, "size", inputRequest.Size.ToSafeString());
            CommonHelper.CheckNullString(outputParams, "firstName", inputRequest.FirstName);
            CommonHelper.CheckNullString(outputParams, "lastName", inputRequest.LastName);
            CommonHelper.CheckNullString(outputParams, "nationalCode", inputRequest.NationalCode);
            CommonHelper.CheckNullString(outputParams, "hash", inputRequest.Hash);
            CommonHelper.CheckNullString(outputParams, "active", inputRequest.Active);
            CommonHelper.CheckNullString(outputParams, "order", inputRequest.Order);
            CommonHelper.CheckNullString(outputParams, "userName", inputRequest.UserName);
            CommonHelper.CheckNullString(outputParams, "cellphoneNumber", inputRequest.CellphoneNumber);
            CommonHelper.CheckNullString(outputParams, "email", inputRequest.Email);
            CommonHelper.CheckNullString(outputParams, "default", inputRequest.Default);
            CommonHelper.CheckNullString(outputParams, "creditBlockId", inputRequest.CreditBlockId);
            CommonHelper.CheckNullString(outputParams, "uniqueId", inputRequest.UniqueId);

            return outputParams;
        }
    }
}
