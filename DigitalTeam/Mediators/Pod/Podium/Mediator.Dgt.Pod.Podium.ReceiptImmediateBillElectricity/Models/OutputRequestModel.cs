
using Mediator.Dgt.Pod.Podium.ReceiptImmediateBillElectricity.Helpers;
using Mediator.Dgt.Pod.Podium.ReceiptImmediateBillElectricity.Shared;
using Microsoft.Extensions.Logging;
using System.Globalization;

namespace Mediator.Dgt.Pod.Podium.ReceiptImmediateBillElectricity.Models;

public class OutputRequest
{
    public static List<KeyValuePair<string, string>> Create(InputRequest inputRequest, string productId, string apiKey, string bankId, ILogger logger)
    {
        if (inputRequest == null)
            return null;

        var urlEncodedParams = new List<KeyValuePair<string, string>>();

        urlEncodedParams.AddRange(new List<KeyValuePair<string, string>>
                                {
                                    new KeyValuePair<string, string>("billId", inputRequest.BillId),
                                    new KeyValuePair<string, string>("payId", inputRequest.PayId),
                                    new KeyValuePair<string, string>("channel", inputRequest.Channel),
                                    new KeyValuePair<string, string>("paymentDate", inputRequest.PaymentDate.ConvertPersianToGregorianDate(ConstVariables.InputDateFormat,logger)?.ToString("yyyy-MM-ddTHH:mm:ss")),
                                    new KeyValuePair<string, string>("rrn", inputRequest.Rrn),
                                    new KeyValuePair<string, string>("scProductId", productId),
                                    new KeyValuePair<string, string>("scApiKey", apiKey),
                                    new KeyValuePair<string, string>("bankId", bankId),
                                });

        CommonHelper.AddOnNotNullOrEmpty(urlEncodedParams, "additionalData", inputRequest.AdditionalData);

        return urlEncodedParams;
    }
}
