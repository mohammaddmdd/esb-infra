namespace Mediator.Ex.Samat.NotSendingFacilityRepayment.Models
{
    public class OutputRequest
    {
        public string Kind { get; set; }
        public string Body { get; set; }
        public static OutputRequest Create(string bodyStr, string kind)
        {
            if (string.IsNullOrWhiteSpace(bodyStr) || string.IsNullOrWhiteSpace(kind))
                return null;

            return new OutputRequest
            {
                Kind = kind,
                Body = bodyStr
            };
        }
    }
}
