namespace Mediator.Ex.Chakad.ChallengeCode.Result.Models.SubModels
{
    public class ChallengeCodeInput
    {
        public int TokenType { get; set; }
        public int RequestType { get; set; }
        public CustomerActivation Customer { get; set; }
        public OrganizationActivation Organization { get; set; }
        public int LegalStamp { get; set; }
        public string BankCode { get; set; }
        public string MobileNumber { get; set; }
        public string SimlessIdentifier { get; set; }
        public string RequestDateTime { get; set; }
    }
    public class ChallengeCodeResult : Result
    {
        public ChallengeCodeResultData ResultData { get; set; }
    }
}
