using Mediator.Dgt.Erp.Hrm.GetBranchManagerInfo.Models.ResponseModels;

namespace Mediator.Dgt.Erp.Hrm.GetBranchManagerInfo.Models.ResultModels;

public class ResultBranchManagerInfo
{
    public long? PersonnelCode { get; set; }

    public string EmployeeName { get; set; }

    public string Phone { get; set; }

    public string CellphoneNumber { get; set; }

    public string JobName { get; set; }

    public long? BranchCode { get; set; }


    public static ResultBranchManagerInfo Create(ResponseBranchManagerInfo data)
    {
        if (data == null)
            return null;

        return new ResultBranchManagerInfo
        {
            PersonnelCode = data.PersonnelCode,
            EmployeeName = data.EmployeeName,
            Phone = data.Phone,
            CellphoneNumber = data.CellPhone,
            JobName = data.JobName,
            BranchCode = data.BranchCode
        };
    }
}