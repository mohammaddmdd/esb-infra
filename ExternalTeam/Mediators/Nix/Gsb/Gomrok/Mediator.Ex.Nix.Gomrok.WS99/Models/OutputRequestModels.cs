using Newtonsoft.Json;

namespace Mediator.Ex.Nix.Gomrok.WS99.Models;

public class OutputRequest
{
    [JsonProperty("bankGuaranteeNo")]
    public string BankGuaranteeNo { get; set; }

    [JsonProperty("expirationDate")]
    public string ExpirationDate { get; set; }

    [JsonProperty("payeeAccountNumber")]
    public string PayeeAccountNumber { get; set; }

    [JsonProperty("goodsOwnerNationalNo")]
    public string GoodsOwnerNationalNo { get; set; }

    [JsonProperty("totalAmount")]
    public double? TotalAmount { get; set; }

    [JsonProperty("uniqueSEPAMNumber")]
    public string UniqueSEPAMNumber { get; set; }

    [JsonProperty("issuingBankGuaranteeSerialNumber")]
    public string IssuingBankGuaranteeSerialNumber { get; set; }

    public static OutputRequest Create(InputRequest inputRequest)
    {
        if (inputRequest == null)
            return null;

        return new OutputRequest()
        {
            BankGuaranteeNo = inputRequest.BankGuaranteeNo,
            ExpirationDate = inputRequest.ExpirationDate,
            GoodsOwnerNationalNo = inputRequest.GoodsOwnerNationalNo,
            TotalAmount = inputRequest.TotalAmount,
            IssuingBankGuaranteeSerialNumber = inputRequest.IssuingBankGuaranteeSerialNumber,
            PayeeAccountNumber = inputRequest.PayeeAccountNumber,
            UniqueSEPAMNumber = inputRequest.UniqueSEPAMNumber
        };
    }
}
