using Newtonsoft.Json;

namespace Test.Unit.Mediators.Cms.CreditCard.GetIssuedStatements.Builders.RequestModelBuilder
{
    internal class OutputRequest
    {
        [JsonProperty("cardAccountGroupCode")]
        public int CardAccountGroupCode { get; set; }

        [JsonProperty("issueDate")]
        public string IssueDate { get; set; }

        [JsonProperty("cardPAN")]
        public string CardPAN { get; set; }

        public static OutputRequest Create(InputRequest inputRequest)
        {
            if (inputRequest == null)
                return null;

            return new OutputRequest
            {
                CardAccountGroupCode = inputRequest.CardAccountGroupCode,
                CardPAN = inputRequest.CardPAN,
                IssueDate = inputRequest.IssueDate
            };
        }
    }
}