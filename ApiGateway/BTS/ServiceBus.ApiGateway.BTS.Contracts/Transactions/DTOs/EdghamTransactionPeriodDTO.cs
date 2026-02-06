using Newtonsoft.Json;
using System.Collections.Generic;
using System.Text;

namespace ServiceBus.ApiGateway.BTS.Contracts.Transactions.DTOs
{
    public class EdghamTransactionPeriodDTO
    {
        [JsonProperty("UID")]
        public string UID { get; set; }
        [JsonProperty("ServiceType")]
        public string ServiceType { get; set; }
        [JsonProperty("Status")]
        public string Status { get; set; }
        [JsonProperty("Date")]
        public string Date { get; set; }
        [JsonProperty("Amount")]
        public string Amount { get; set; }

        //public static List<EdghamTransactionPeriodModel> Set(List<Transaction> models)
        //{
        //    if (models == null || !models.Any())
        //        return null;

        //    var result = new List<EdghamTransactionPeriodModel>();
        //    foreach (var model in models)
        //    {
        //        if (model.IssueTransactions != null && model.IssueTransactions.Any())
        //            SetIssueModel(model, result);
        //        else if (model.InstallmentPaymentTransactions != null && model.InstallmentPaymentTransactions.Any())
        //            SetInstallmentModel(model, result);
        //        else if (model.ChequeWithrawTransactions != null && model.ChequeWithrawTransactions.Any())
        //            SetChequeWithrawModel(model, result);
        //    }
        //    return result;
        //}
    }
}
