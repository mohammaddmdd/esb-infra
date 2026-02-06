using Newtonsoft.Json;

namespace Mediator.Dgt.Erp.CallCenter.GetBranchEmployeeInfo.Models.ResponseModels;

public class ResponseCallCenterEmployeeInfo
{
    [JsonProperty("EmployeeID")]
    public long? EmployeeID { get; set; }

    [JsonProperty("FirstName")]
    public string FirstName { get; set; }

    [JsonProperty("LastName")]
    public string LastName { get; set; }

    [JsonProperty("PersonnelCode")]
    public long? PersonnelCode { get; set; }

    [JsonProperty("FullNameWithPersonnelCode")]
    public string FullNameWithPersonnelCode { get; set; }

    [JsonProperty("JobName")]
    public string JobName { get; set; }

    [JsonProperty("Phone")]
    public string Phone { get; set; }

    [JsonProperty("IsSetad")]
    public bool? IsSetad { get; set; }

    [JsonProperty("EmployeeWorkPlaceCode")]
    public long? EmployeeWorkPlaceCode { get; set; }

    [JsonProperty("EmployeeWorkPlaceName")]
    public string EmployeeWorkPlaceName { get; set; }

    [JsonProperty("EmployeeWorkPlaceProvince")]
    public string EmployeeWorkPlaceProvince { get; set; }

    [JsonProperty("EmployeeWorkPlaceCirty")]
    public string EmployeeWorkPlaceCirty { get; set; }


}