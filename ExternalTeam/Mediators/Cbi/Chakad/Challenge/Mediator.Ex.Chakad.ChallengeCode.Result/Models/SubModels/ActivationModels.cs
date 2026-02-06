using Mediator.Ex.Chakad.ChallengeCode.Result.Shares;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Ex.Chakad.ChallengeCode.Result.Models.SubModels
{
    public class Activation
    {
        public int RequestType { get; set; }
        public string MobileNumber { get; set; }
        public string SimlessIdentifier { get; set; }
        public CustomerActivation Customer { get; set; }
        public OrganizationActivation Organization { get; set; }
        public int LegalStamp { get; set; }
        public int TokenType { get; set; }
        public string BankCode { get; set; }
        public string RequestDateTime { get; set; }
        public string ChallengeCode { get; set; }
        public string ActivationTicketId { get; set; }
        public SignActivationInput Sign { get; set; }

        public static Activation Create(InputRequest inputRequest, ChallengeCodeInput challengeCodeInputRequest, ChallengeCodeResult challengeCodeResult)
        {
            if (inputRequest == null || challengeCodeInputRequest == null || challengeCodeResult?.ResultData == null)
                return null;
            var dateTime = PersianDateTimeHelper.Now.ToString(MediatorConst.DateFormat);
            return new Activation
            {
                ActivationTicketId = challengeCodeResult.ResultData.ActivationTicketId,
                BankCode = challengeCodeInputRequest.BankCode,
                ChallengeCode = challengeCodeResult.ResultData.ChallengeCode,
                Customer = challengeCodeInputRequest.Customer,
                LegalStamp = challengeCodeInputRequest.LegalStamp,
                MobileNumber = challengeCodeInputRequest.MobileNumber,
                Organization = challengeCodeInputRequest.Organization,                
                RequestType = challengeCodeInputRequest.RequestType,
                Sign = SignActivationInput.Create(inputRequest, challengeCodeInputRequest, dateTime),
                SimlessIdentifier = challengeCodeInputRequest.SimlessIdentifier,
                TokenType = challengeCodeInputRequest.TokenType,
                RequestDateTime= dateTime
            };
        }
    }
}
