using Mediator.Dgt.Erp.CallCenter.GetBranchEmployeeInfo.Models.ResponseModels;

namespace Mediator.Dgt.Erp.CallCenter.GetBranchEmployeeInfo.Models.ResultModels;

public class ResultCallCenterEmployeeInfo
{
    public long? EmployeeId { get; set; }

    public string FirstName { get; set; }

    public string LastName { get; set; }

    public long? PersonnelCode { get; set; }

    public string FullNameWithPersonnelCode { get; set; }

    public string JobName { get; set; }

    public string Phone { get; set; }

    public bool? IsSetad { get; set; }

    public long? EmployeeWorkPlaceCode { get; set; }

    public string EmployeeWorkPlaceName { get; set; }

    public string EmployeeWorkPlaceProvince { get; set; }

    public string EmployeeWorkPlaceCirty { get; set; }


    public static ResultCallCenterEmployeeInfo Create(ResponseCallCenterEmployeeInfo data)
    {
        if (data == null)
            return null;

        return new ResultCallCenterEmployeeInfo
        {
            EmployeeId = data.EmployeeID,
            FirstName = data.FirstName,
            LastName = data.LastName,
            PersonnelCode = data.PersonnelCode,
            FullNameWithPersonnelCode = data.FullNameWithPersonnelCode,
            JobName = data.JobName,
            Phone = data.Phone,
            IsSetad = data.IsSetad,
            EmployeeWorkPlaceCode = data.EmployeeWorkPlaceCode,
            EmployeeWorkPlaceName = data.EmployeeWorkPlaceName,
            EmployeeWorkPlaceProvince = data.EmployeeWorkPlaceProvince,
            EmployeeWorkPlaceCirty = data.EmployeeWorkPlaceCirty

        };
    }
}