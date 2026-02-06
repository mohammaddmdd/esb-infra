using Mediator.Dgt.Erp.CallCenter.GetBranchEmployeeInfo.Models.ResultModels;

namespace Mediator.Dgt.Erp.CallCenter.GetBranchEmployeeInfo.Models;

public class ResultData
{
    public List<ResultCallCenterEmployeeInfo> CallCenterEmployeeInfos { get; set; }

    public string ReferenceNumber { get; set; }

    public static ResultData Create(Response data)
    {
        if (data == null)
            return null;

        return new ResultData
        {
            CallCenterEmployeeInfos = data.Data?.Select(ResultCallCenterEmployeeInfo.Create).ToList(),
            ReferenceNumber = data.LogIdentity
        };
    }
}