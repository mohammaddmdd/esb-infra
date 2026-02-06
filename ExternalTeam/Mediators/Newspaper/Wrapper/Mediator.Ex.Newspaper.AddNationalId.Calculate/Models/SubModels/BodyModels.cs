
namespace Mediator.Ex.Newspaper.AddNationalId.Calculate.AddNationalId.Order.Models.SubModels
{
    public class Body
    {
        public string RequestId { get; set; }
        public string NationalId { get; set; }
        public int? ClientId { get; set; }
        public string CallbackUrl { get; set; }

        public static Body Create(string nationalId, int? clientId, string requestId, string callbackUrl)
        {
            return new Body
            {
                RequestId = requestId,
                ClientId = clientId,
                NationalId = nationalId,
                CallbackUrl = callbackUrl
            };
        }
    }
}
