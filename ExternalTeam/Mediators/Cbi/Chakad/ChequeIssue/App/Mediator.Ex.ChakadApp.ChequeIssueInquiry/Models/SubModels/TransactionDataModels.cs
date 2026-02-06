using System.Linq;
using System.Collections.Generic;

namespace Mediator.Ex.ChakadApp.ChequeIssueInquiry.Models.SubModels
{
    public class TransactionData
    {
        public string SayadId { get; set; }

        public List<ChequeIssuesData> ChequeIssues { get; set; } = null;

        public static TransactionData Set(string key, IGrouping<string, Response> response)
        {
            if (string.IsNullOrWhiteSpace(key)) return null;

            var result = new TransactionData
            {
                SayadId = key,
                ChequeIssues = response.Select(ChequeIssuesData.Set).ToList(),
            };

            if (result.ChequeIssues.Count == 1 && result.ChequeIssues[0] is null)
                result.ChequeIssues.RemoveAt(0);

            return result;
        }
    }
}
