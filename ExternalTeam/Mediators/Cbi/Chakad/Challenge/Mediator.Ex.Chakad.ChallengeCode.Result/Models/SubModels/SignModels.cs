using Mediator.Ex.Chakad.ChallengeCode.Result.Shares;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;

namespace Mediator.Ex.Chakad.ChallengeCode.Result.Models.SubModels
{
    public class SignActivationInput
    {
        public string Cms { get; set; }
        public int SigningStatus { get; set; }
        public string SignerShahabId { get; set; }
        public int TokenType { get; set; }
        public string SignerOrganizationShahabId { get; set; }
        public int LegalStamp { get; set; }
        public string SignDate { get; set; }

        public static SignActivationInput Create(InputRequest inputRequest, ChallengeCodeInput challengeCodeInputRequest, string dateTime)
        {
            if (inputRequest == null || challengeCodeInputRequest == null) return null;

            var signActivation = new SignActivationInput
            {
                Cms = string.Empty,
                LegalStamp = challengeCodeInputRequest.LegalStamp,
                SignerOrganizationShahabId = challengeCodeInputRequest?.Organization != null ? challengeCodeInputRequest.Organization.ShahabId : string.Empty,
                SignerShahabId = challengeCodeInputRequest?.Customer != null ? challengeCodeInputRequest.Customer.ShahabId : string.Empty,
                SigningStatus = inputRequest.SigningStatus,
                TokenType = inputRequest.TokenType,
                SignDate = dateTime
            };
            return signActivation;
        }
    }
}
