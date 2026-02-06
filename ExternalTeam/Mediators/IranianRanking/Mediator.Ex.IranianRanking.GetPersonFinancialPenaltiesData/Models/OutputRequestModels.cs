namespace Mediator.Ex.IranianRanking.GetPersonFinancialPenaltiesData.Models
{
    public class OutputRequest
    {
        public string NationalCode { get; set; }

        public string RequestTrackingToken { get; set; }

        public static Dictionary<string, string> Create(InputRequest inputRequest)
        {
            if (inputRequest is null)
                return null;

            var outputRequest = new Dictionary<string, string>()
            {
                {nameof(NationalCode),inputRequest.NationalCode},
                {nameof(RequestTrackingToken),inputRequest.RequestTrackingToken},
            };
            return outputRequest;
        }
    }
}
