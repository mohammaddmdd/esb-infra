using Mediator.Dgt.Pod.CorePlatform.DepositTypeList.Helpers;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Dgt.Pod.CorePlatform.DepositTypeList.Models;

public class OutputRequest
{
    /// <summary>
    /// OutputModels : Size => size ,Offset => offset, Name => name, Code => code, DepositType => depositType
    /// OutputModels : LongTermPeriod => longTermPeriod , CountAccount => countAccount , CurrencyCode => currencyCode
    /// OutputModels : Id => id , FromDate => fromDate, ToDate => toDate , SayyahCode => sayyahCode 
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
        CommonHelper.AddOnNotNullOrEmpty(queryString, "name", inputRequest.Name);
        CommonHelper.AddOnNotNullOrEmpty(queryString, "code", inputRequest.Code);
        CommonHelper.AddOnNotNullOrEmpty(queryString, "depositType", inputRequest.DepositType);
        CommonHelper.AddOnNotNullOrEmpty(queryString, "longTermPeriod", inputRequest.LongTermPeriod.ToSafeString());
        CommonHelper.AddOnNotNullOrEmpty(queryString, "countAccount", inputRequest.CountAccount.ToSafeString());
        CommonHelper.AddOnNotNullOrEmpty(queryString, "currencyCode", inputRequest.CurrencyCode);
        CommonHelper.AddOnNotNullOrEmpty(queryString, "id", inputRequest.Id.ToSafeString());
        CommonHelper.AddOnNotNullOrEmpty(queryString, "fromDate", inputRequest.FromDate);
        CommonHelper.AddOnNotNullOrEmpty(queryString, "toDate", inputRequest.ToDate);
        CommonHelper.AddOnNotNullOrEmpty(queryString, "sayyahCode", inputRequest.SayyahCode);

        return queryString;
    }
}