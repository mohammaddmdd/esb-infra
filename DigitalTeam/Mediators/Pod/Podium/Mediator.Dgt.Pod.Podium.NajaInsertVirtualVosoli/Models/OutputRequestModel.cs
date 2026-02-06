using System.Collections.Generic;

namespace Mediator.Dgt.Pod.Podium.NajaInsertVirtualVosoli.Models
{
    public class OutputRequest
    {
        public static List<KeyValuePair<string, string>> CreateRequest(InputRequest inputRequest, string scProductId, string scApiKey, string bankCode , string responseType)
        {
            var outputParams = new List<KeyValuePair<string, string>>();
            outputParams.AddRange(new List<KeyValuePair<string, string>>()
                                    {
                                         new KeyValuePair<string, string>("scProductId", scProductId),
                                         new KeyValuePair<string, string>("scApiKey", scApiKey),
                                         new KeyValuePair<string, string>("responseType",responseType),
                                         new KeyValuePair<string, string>("billId",inputRequest.BillId),
                                         new KeyValuePair<string, string>("paymentId",inputRequest.PaymentId),
                                         new KeyValuePair<string, string>("bankCode",bankCode),
                                         new KeyValuePair<string, string>("branchCode",inputRequest.BankBranchCode),
                                         new KeyValuePair<string, string>("terminalCode",inputRequest.PaymentDeviceTypeId),
                                         new KeyValuePair<string, string>("paymentDate",inputRequest.PaymentDate),
                                         new KeyValuePair<string, string>("refCode",inputRequest.ConsistencyCode),
                                         new KeyValuePair<string, string>("receivedDate",inputRequest.ReceivedDate),
                                         new KeyValuePair<string, string>("price",inputRequest.Amount)
                                    });
            return outputParams;
        }
    }
}
