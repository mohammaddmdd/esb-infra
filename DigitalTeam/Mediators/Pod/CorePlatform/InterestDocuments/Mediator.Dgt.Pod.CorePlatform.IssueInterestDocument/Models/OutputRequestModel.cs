
namespace Mediator.Dgt.Pod.CorePlatform.IssueInterestDocument.Models
{
    public class OutputRequest
    {
        public static Dictionary<string, string> Create(InputRequest inputRequest, string requestTransactionId)
        {
            if (inputRequest == null)
                return null;

          
            var queryString = new Dictionary<string, string>()
            {
                { "transactionType", inputRequest.TransactionType},
                {"uniqueId",$"{requestTransactionId}&" +
                $"debtor=true&amount={inputRequest.Amount}&description={inputRequest.SourceDescription}&depositNumber={inputRequest.SourceDepositNumber}&" +
                $"debtor=false&amount={inputRequest.Amount}&description={inputRequest.DestinationDescription}&depositNumber={inputRequest.DestinationDepositNumber}&" + 
                $"detailType={inputRequest.DetailType}"
                }

            };

            return queryString;
        }

    }
}