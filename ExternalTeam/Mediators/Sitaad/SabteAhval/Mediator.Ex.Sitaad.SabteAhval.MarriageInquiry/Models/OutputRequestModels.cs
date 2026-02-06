using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Ex.Sitaad.SabteAhval.MarriageInquiry.Models;

public class OutputRequest
{
    [JsonProperty("manNin")]
    public string ManNin { get; set; }

    [JsonProperty("manDateOfBirthSun")]
    public string ManDateOfBirthSun { get; set; }

    [JsonProperty("womanNin")]
    public string WomanNin { get; set; }

    [JsonProperty("womanDateOfBirthSun")]
    public string WomanDateOfBirthSun { get; set; }

    [JsonProperty("relationDate")]
    public string RelationDate { get; set; }

    [JsonProperty("marriageUsername")]
    public string MarriageUsername { get; set; }

    [JsonProperty("marriagePassword")]
    public string MarriagePassword { get; set; }

    [JsonProperty("keyhanUsername")]
    public string KeyhanUsername { get; set; }

    [JsonProperty("keyhanSerial")]
    public string KeyhanSerial { get; set; }

    public static OutputRequest Create(InputRequest inputRequest, string marriageUsername, string marriagePassword, string keyhanUsername, string keyhanSerial)
    {
        if (inputRequest is null || string.IsNullOrWhiteSpace(marriageUsername) || string.IsNullOrWhiteSpace(marriagePassword) || string.IsNullOrWhiteSpace(keyhanUsername) || string.IsNullOrWhiteSpace(keyhanSerial))
            return null;

        return new OutputRequest
        {
            ManNin = inputRequest.ManNin.ToSafeString(),
            ManDateOfBirthSun = inputRequest.ManDateOfBirthSun,
            WomanNin = inputRequest.WomanNin.ToSafeString(),
            WomanDateOfBirthSun = inputRequest.WomanDateOfBirthSun,
            RelationDate = inputRequest.RelationDate,
            MarriageUsername = marriageUsername,
            MarriagePassword = marriagePassword,
            KeyhanUsername = keyhanUsername,
            KeyhanSerial = keyhanSerial
        };
    }
}
