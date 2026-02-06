
using Mediator.Dgt.PodDgt.GetAccountBill.Helpers;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Dgt.PodDgt.GetAccountBill.Models;

public class OutputRequest
{
    /// <summary>
    /// OutputModels : Size => size ,Offset => offset, FromDate => dateFrom, ToDate => dateTo, Description => description
    /// OutputModels : FromAmount => amountFrom , GuildCode => guildCode , Block => block , Currencies => currencyCode , Debtor => debtor
    /// OutputModels : WithdrawableAccount => withdrawableAccount, Wallet => wallet , DocumentId => documentId ,EntityType => entityType
    /// OutputModels : EntityId => entityId , DepositNumber => depositNumber
    /// </summary>
    public static Dictionary<string, string> Create(InputRequest inputRequest)
    {
        if (inputRequest == null)
            return null;

        var queryString = new Dictionary<string, string>()
        {
            { "size", inputRequest.Size.ToString() }
        };

        CommonHelper.AddOnNotNullOrEmpty(queryString, "offset", inputRequest.Offset.ToSafeString());
        CommonHelper.AddOnNotNullOrEmpty(queryString, "dateFrom", inputRequest.FromDate);
        CommonHelper.AddOnNotNullOrEmpty(queryString, "dateTo", inputRequest.ToDate);
        CommonHelper.AddOnNotNullOrEmpty(queryString, "description", inputRequest.Description);
        CommonHelper.AddOnNotNullOrEmpty(queryString, "amountFrom", inputRequest.FromAmount.ToSafeString());
        CommonHelper.AddOnNotNullOrEmpty(queryString, "amountTo", inputRequest.ToAmount.ToSafeString());
        CommonHelper.AddOnNotNullOrEmpty(queryString, "guildCode", inputRequest.GuildCode.ToSafeString());
        CommonHelper.AddOnNotNullOrEmpty(queryString, "block", inputRequest.Block.ToSafeString());
        CommonHelper.AddOnNotNullOrEmpty(queryString, "currencyCode", inputRequest.Currencies);
        CommonHelper.AddOnNotNullOrEmpty(queryString, "debtor", inputRequest.Debtor.ToSafeString());
        CommonHelper.AddOnNotNullOrEmpty(queryString, "withdrawableAccount", inputRequest.WithdrawableAccount.ToSafeString());
        CommonHelper.AddOnNotNullOrEmpty(queryString, "wallet", inputRequest.Wallet);
        CommonHelper.AddOnNotNullOrEmpty(queryString, "documentId", inputRequest.DocumentId.ToSafeString());
        CommonHelper.AddOnNotNullOrEmpty(queryString, "entityType", inputRequest.EntityType);
        CommonHelper.AddOnNotNullOrEmpty(queryString, "entityId", inputRequest.EntityId.ToSafeString());
        CommonHelper.AddOnNotNullOrEmpty(queryString, "depositNumber", inputRequest.DepositNumber);

        return queryString;
    }
}