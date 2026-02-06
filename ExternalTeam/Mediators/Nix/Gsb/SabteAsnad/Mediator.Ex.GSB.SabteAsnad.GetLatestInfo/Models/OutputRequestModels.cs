using Newtonsoft.Json;

namespace Mediator.Ex.GSB.SabteAsnad.GetLatestInfo.Models;

public class OutputRequest
{
    [JsonProperty("NationalCode")]
    public string NationalCode { get; set; } 
    
    [JsonProperty("Name")]
    public string Name { get; set; }

    [JsonProperty("UserName")]
    public string Username { get; set; }

    [JsonProperty("PassWord")]
    public string Password { get; set; }    

    public static OutputRequest Create(InputRequest inputRequest, string username, string password)
    {
        if (inputRequest is null || string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password)) 
            return null;

        return new OutputRequest
        {
            NationalCode = inputRequest.NationalCode,   
            Name = inputRequest.Name,
            Username = username,    
            Password = password
        };
    }
}
