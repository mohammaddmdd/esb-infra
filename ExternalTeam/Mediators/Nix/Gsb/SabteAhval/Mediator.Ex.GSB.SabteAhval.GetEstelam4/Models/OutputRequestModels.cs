using Newtonsoft.Json;

namespace Mediator.Ex.GSB.SabteAhval.GetEstelam4.Models;

public class OutputRequest
{
    [JsonProperty("arg0")]
    public string Arg0 { get; set; }

    [JsonProperty("arg1")]
    public string Arg1 { get; set; }

    [JsonProperty("arg2")]
    public string Arg2 { get; set; }

    [JsonProperty("arg3")]
    public string Arg3 { get; set; }

    [JsonProperty("birthDate")]
    public string BirthDate { get; set; }

    [JsonProperty("nin")]
    public string NationalId { get; set; }

    [JsonProperty("name")]
    public string Name { get; set; }

    [JsonProperty("family")]
    public string Family { get; set; }

    [JsonProperty("fatherName")]
    public string FatherName { get; set; }

    [JsonProperty("shenasnameSeri")]
    public string ShenasnameSeri { get; set; }

    [JsonProperty("shenasnameSerial")]
    public string ShenasnameSerial { get; set; }

    [JsonProperty("shenasnameNo")]
    public string ShenasnameNo { get; set; }

    [JsonProperty("gender")]
    public string Gender { get; set; }

    [JsonProperty("bookNo")]
    public string BookNo { get; set; }

    [JsonProperty("bookRow")]
    public string BookRow { get; set; }

    [JsonProperty("nameHasPerfix")]
    public int? NameHasPerfix { get; set; }

    [JsonProperty("nameHasPostfix")]
    public int? NameHasPostfix { get; set; }

    [JsonProperty("familyHasPerfix")]
    public int? FamilyHasPerfix { get; set; }

    [JsonProperty("familyHasPostfix")]
    public int? FamilyHasPostfix { get; set; }

    [JsonProperty("dateHasPostfix")]
    public int? DateHasPostfix { get; set; }

    public static OutputRequest Create(InputRequest inputRequest, string apiUsername, string apiPassword, string keyhanUserId, string keyhanSerialKey)
    {
        if (inputRequest is null) 
            return null;

        return new OutputRequest
        {
            Arg0 = apiUsername,
            Arg1 = apiPassword,
            Arg2 = keyhanUserId,
            Arg3 = keyhanSerialKey,
            ShenasnameSerial = !string.IsNullOrWhiteSpace(inputRequest.ShenasnameSerial) ? inputRequest.ShenasnameSerial : string.Empty,
            ShenasnameSeri = !string.IsNullOrWhiteSpace(inputRequest.ShenasnameSeri) ? inputRequest.ShenasnameSeri : string.Empty,
            ShenasnameNo = !string.IsNullOrWhiteSpace(inputRequest.ShenasnameNo) ? inputRequest.ShenasnameNo : string.Empty,
            FatherName = !string.IsNullOrWhiteSpace(inputRequest.FatherName) ? inputRequest.FatherName : string.Empty,
            BookRow = !string.IsNullOrWhiteSpace(inputRequest.BookRow) ? inputRequest.BookRow : string.Empty,
            Family = !string.IsNullOrWhiteSpace(inputRequest.Family) ? inputRequest.Family : string.Empty,
            Gender = !string.IsNullOrWhiteSpace(inputRequest.Gender) ? inputRequest.Gender : string.Empty,
            BookNo = !string.IsNullOrWhiteSpace(inputRequest.BookNo) ? inputRequest.BookNo : string.Empty,
            Name = !string.IsNullOrWhiteSpace(inputRequest.Name) ? inputRequest.Name : string.Empty,
            FamilyHasPostfix = inputRequest.FamilyHasPostfix,
            FamilyHasPerfix = inputRequest.FamilyHasPerfix,
            NameHasPostfix = inputRequest.NameHasPostfix,
            DateHasPostfix = inputRequest.DateHasPostfix,
            NameHasPerfix = inputRequest.NameHasPerfix,
            NationalId = inputRequest.NationalId,
            BirthDate = inputRequest.BirthDate,
        };
    }
}
