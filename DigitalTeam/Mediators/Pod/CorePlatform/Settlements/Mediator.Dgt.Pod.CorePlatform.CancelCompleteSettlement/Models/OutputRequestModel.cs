namespace Mediator.Dgt.Pod.CorePlatform.CancelCompleteSettlement.Models
{
    public class OutputRequest
    {
        public static Dictionary<string, string> Create(string requestTransactionId)
        {
            if (string.IsNullOrWhiteSpace(requestTransactionId))
                return null;

            var queryString = new Dictionary<string, string>()
            {
                {"uniqueId" , requestTransactionId}
            };

            return queryString;
        }
    }
}