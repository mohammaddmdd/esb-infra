using Newtonsoft.Json;

namespace Mediator.Ex.Nix.SabteAhval.GetEstelam14.Models;

public class OutputRequest
{
    /// <summary>
    /// نام کاربری سرویس گیرنده
    /// </summary>
    [JsonProperty("arg0")]
    public string Arg0 { get; set; }

    /// <summary>
    /// رمز عبور سرویس گیرنده
    /// </summary>
    [JsonProperty("arg1")]
    public string Arg1 { get; set; }

    /// <summary>
    /// کیهان UserId
    /// </summary>
    [JsonProperty("arg2")]
    public string Arg2 { get; set; }

    /// <summary>
    /// کیهان SerialId
    /// </summary>
    [JsonProperty("arg3")]
    public string Arg3 { get; set; }

    [JsonProperty("nin")]
    public string NationalId { get; set; }

    [JsonProperty("birthDate")]
    public string BirthDate { get; set; }

    [JsonProperty("endUserIp")]
    public string EndUserIp { get; set; }

    [JsonProperty("endUserName")]
    public string EndUserName { get; set; }
    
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
            BirthDate = inputRequest.BirthDate,
            EndUserIp = inputRequest.EndUserIp,
            NationalId = inputRequest.NationalId,
            EndUserName = inputRequest.EndUserName,
        };
    }
}
