using Mediator.Dgt.Pod.Podium.ReceiptImmediateBillElectricity.Models.ResponseModels;
using Mediator.Dgt.Pod.Podium.ReceiptImmediateBillElectricity.Models.ResultModels;
using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.Podium.ReceiptImmediateBillElectricity.Models;

public class ResultData
{
    public string ReferenceNumber { get; set; }

    public int? Count { get; set; }

    public string Ott { get; set; }

    [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
    public ResultReceiptBill ResultReceiptBill { get; set; }

    public static ResultData Create(Response data, ResponseInnerResult innerData)
    {
        if (data == null)
            return null;

        return new ResultData
        {
            Count = data.Count,
            Ott = data.Ott,
            ReferenceNumber = data.ReferenceNumber,
            ResultReceiptBill = ResultReceiptBill.Create(innerData?.Result)
        };
    }

}
