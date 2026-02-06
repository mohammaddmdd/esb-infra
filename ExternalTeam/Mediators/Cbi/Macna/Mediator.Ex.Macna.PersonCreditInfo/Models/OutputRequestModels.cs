using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Ex.Macna.PersonCreditInfo.Models
{
    public class OutputRequest
    {
        public string trace { get; set; }

        public string nationalCode { get; set; }

        public static Dictionary<string, string> Create(InputRequest inputRequest, long traceId)
        {
            if (inputRequest is null || traceId <= 0)
                return null;

            var dictionary = new Dictionary<string, string>
            {
                { nameof(trace), traceId.ToSafeString() },
                { nameof(nationalCode), inputRequest.NationalCode }
            };
           
            return dictionary;
        }
    }
}
