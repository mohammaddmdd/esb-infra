using Newtonsoft.Json;

namespace Mediator.Dgt.Erp.Hrm.GetBranchManagerInfo.Models.ResponseModels;

public class ResponseBranchManagerInfo
{
    [JsonProperty("PersonnelCode")]
    public long? PersonnelCode { get; set; }

    [JsonProperty("EmployeeName")]
    public string EmployeeName { get; set; }

    [JsonProperty("Phone")]
    public string Phone { get; set; }

    [JsonProperty("CellPhone")]
    public string CellPhone { get; set; }

    [JsonProperty("JobName")]
    public string JobName { get; set; }

    [JsonProperty("BranchCode")]
    public long? BranchCode { get; set; }


}