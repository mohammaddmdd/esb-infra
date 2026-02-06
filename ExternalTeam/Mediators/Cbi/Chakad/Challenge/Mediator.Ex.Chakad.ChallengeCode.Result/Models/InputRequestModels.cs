namespace Mediator.Ex.Chakad.ChallengeCode.Result.Models
{
    public class InputRequest
    {
        public string RequestId { get; set; }
        public string CustomerNationalCode { get; set; }
        public string OrganizationNationalCode { get; set; }
        public int TokenType { get; set; }
        public int RequestType { get; set; }
        public int SignTokenType { get; set; }
        public int SigningStatus { get; set; }
        public string SimlessIdentifier { get; set; }
        public string ClientId { get; set; }
    }

}
