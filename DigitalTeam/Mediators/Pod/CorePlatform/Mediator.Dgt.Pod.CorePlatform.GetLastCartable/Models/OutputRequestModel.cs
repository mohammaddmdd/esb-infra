using Mediator.Dgt.Pod.CorePlatform.GetLastCartable.Helpers;

namespace Mediator.Dgt.Pod.CorePlatform.GetLastCartable.Models;

public class OutputRequest
{
    /// <summary>
    /// OutputModels : UserId => userId , DepositNumber => depositNumber, TypeCode => typeCode 
    /// OutputModels : Settings => wallet , FromDate => fromDate , ToDate => toDate
    /// </summary>
    public static Dictionary<string, string> Create(InputRequest inputRequest, string wallet)
    {
        if (inputRequest == null)
            return null;

        var queryString = new Dictionary<string, string>()
        {
            {"typeCode" , inputRequest.TypeCode},
            {"wallet" , wallet}
        };

        CommonHelper.AddOnNotNullOrWhiteSpace(queryString, "userId", inputRequest.UserId);
        CommonHelper.AddOnNotNullOrWhiteSpace(queryString, "depositNumber", inputRequest.DepositNumber);
        CommonHelper.AddOnNotNullOrWhiteSpace(queryString, "fromDate", inputRequest.FromDate);
        CommonHelper.AddOnNotNullOrWhiteSpace(queryString, "toDate", inputRequest.ToDate);


        return queryString;
    }

}

