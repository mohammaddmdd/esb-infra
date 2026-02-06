namespace Mediator.Sepam.Models
{
    public class OutputRequest
    {
        public string Kind { get; set; }

        public string Body { get; set; }

        public static OutputRequest Create(string strInputRequest, string kind)
        {
            if (string.IsNullOrWhiteSpace(strInputRequest) || string.IsNullOrWhiteSpace(kind))
                return null;

            return new OutputRequest
            {
                Kind = kind,
                Body = strInputRequest
            };
        }
    }
}
