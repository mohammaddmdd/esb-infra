using Newtonsoft.Json;

namespace Mediator.Ex.Nix.Gomrok.WS97.Models;

public class OutputRequest
{
    [JsonProperty("remainingAmount")]
    public double? RemainingAmount { get; set; }

    [JsonProperty("bankGuaranteeNo")]
    public string BankGuaranteeNo { get; set; }

    public static OutputRequest Create(InputRequest inputRequest)
    {
        if (inputRequest is null)
            return null;

        return new OutputRequest()
        {
            RemainingAmount = inputRequest.RemainingAmount,
            BankGuaranteeNo = inputRequest.BankGuaranteeNo
        };
    }
}
