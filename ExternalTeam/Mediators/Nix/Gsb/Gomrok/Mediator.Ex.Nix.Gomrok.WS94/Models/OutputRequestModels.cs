using Newtonsoft.Json;

namespace Mediator.Ex.Nix.Gomrok.WS94.Models;

public class OutputRequest
{
    [JsonProperty("bankGuaranteeNo")]
    public string BankGuaranteeNo { get; set; }

    [JsonProperty("expirationDate")]
    public string ExpirationDate { get; set; }

    [JsonProperty("payeeAccountNumber")]
    public string PayeeAccountNumber { get; set; }

    [JsonProperty("guarantorNationalNo")]
    public string GuarantorNationalNo { get; set; }

    [JsonProperty("guaranteeAmount")]
    public double? GuaranteeAmount { get; set; }

    [JsonProperty("uniqueSEPAMNumber")]
    public string UniqueSEPAMNumber { get; set; }

    [JsonProperty("issuingBankGuaranteeSerialNumber")]
    public string IssuingBankGuaranteeSerialNumber { get; set; }

    public static OutputRequest Create(InputRequest inputRequest)
    {
        if (inputRequest is null)
            return null;

        return new OutputRequest()
        {
            BankGuaranteeNo = inputRequest.BankGuaranteeNo,
            ExpirationDate = inputRequest.ExpirationDate,
            GuaranteeAmount = inputRequest.GuaranteeAmount,
            GuarantorNationalNo = inputRequest.GuarantorNationalNo,
            IssuingBankGuaranteeSerialNumber = inputRequest.IssuingBankGuaranteeSerialNumber,
            PayeeAccountNumber = inputRequest.PayeeAccountNumber,
            UniqueSEPAMNumber = inputRequest.UniqueSEPAMNumber
        };
    }
}
