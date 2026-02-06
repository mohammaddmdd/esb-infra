using Newtonsoft.Json;

namespace Mediator.Ex.Nix.SabteAsnad.InquirySpecialByArchiveName.Models;

public class OutputRequest
{
    [JsonProperty("param")]
    public ParamOutputRequest Param { get; set; }

    public static OutputRequest Create(InputRequest inputRequest, string username, string password)
    {
        if (inputRequest is null || string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            return null;

        return new OutputRequest
        {
            Param = ParamOutputRequest.Create(inputRequest, username, password)
        };
    }
}

public class ParamOutputRequest
{
    [JsonProperty("NationalCode")]
    public string NationalCode { get; set; }

    [JsonProperty("Name")]
    public string Name { get; set; }

    [JsonProperty("Date")]
    public string Date { get; set; }

    [JsonProperty("UserName")]
    public string Username { get; set; }

    [JsonProperty("PassWord")]
    public string Password { get; set; }

    public static ParamOutputRequest Create(InputRequest inputRequest, string username, string password)
    {
        if (inputRequest is null || string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            return null;

        return new ParamOutputRequest
        {
            NationalCode = inputRequest.NationalCode,
            Name = inputRequest.Name,
            Date = inputRequest.Date,
            Username = username,
            Password = password
        };
    }
}
