using System.Collections.Generic;

namespace Mediator.Dgt.Pod.Podium.InsertVosoli.Models
{
    public static class OutputRequest
    {
        public static List<KeyValuePair<string, string>> Create(InputRequest inputRequest, string scProductId, string scApiKey)
        {
            if (inputRequest == null)
                return null;

            var urlEncodedParams = new List<KeyValuePair<string, string>>();
            urlEncodedParams.AddRange(new List<KeyValuePair<string, string>>()
            {
                new KeyValuePair<string, string>("scProductId", scProductId),
                new KeyValuePair<string, string>("scApiKey", scApiKey),
                new KeyValuePair<string, string>("p_bank", inputRequest.Bank),
                new KeyValuePair<string, string>("p_pay_date", inputRequest.PayDate),
                new KeyValuePair<string, string>("p_bill_id", inputRequest.BillId),
                new KeyValuePair<string, string>("p_payment_id", inputRequest.PaymentId),
                new KeyValuePair<string, string>("p_ref_code", inputRequest.RefCode),
                new KeyValuePair<string, string>("p_branch", inputRequest.Branch),
                new KeyValuePair<string, string>("p_channel_type", inputRequest.ChannelType),
                new KeyValuePair<string, string>("p_send_date", inputRequest.SendDate)
            });

            return urlEncodedParams;
        }
    }
}