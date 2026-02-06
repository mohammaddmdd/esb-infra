using Mediator.Dgt.Erp.Hrm.GetBranchManagerInfo.Models.ResultModels;

namespace Mediator.Dgt.Erp.Hrm.GetBranchManagerInfo.Models;

public class ResultData
{
    public List<ResultBranchManagerInfo> ResultBranchManagerInfos { get; set; }

    public string ReferenceNumber { get; set; }

    public static ResultData Create(Response data)
    {
        if (data == null)
            return null;

        return new ResultData
        {
            ResultBranchManagerInfos = data.Data?.Select(ResultBranchManagerInfo.Create).ToList(),
            ReferenceNumber = data.LogIdentity
        };
    }
}