
namespace Mediator.Ex.IranianRanking.GetLastStatusOfPersonCheque.Models
{
    public class OutputRequest
    {
        public string NationalCode { get; set; }

        public string RequestTrackingToken { get; set; }

        public static Dictionary<string, string> Create(InputRequest inputRequest)
        {
            if (inputRequest is null)
                return null;

            var dictionary = new Dictionary<string, string>();

            if (!string.IsNullOrWhiteSpace(inputRequest.NationalCode))
                dictionary.Add(nameof(NationalCode), inputRequest.NationalCode);

            if (!string.IsNullOrWhiteSpace(inputRequest.RequestTrackingToken))
                dictionary.Add(nameof(RequestTrackingToken), inputRequest.RequestTrackingToken);

            return dictionary;
        }
    }
}
