using Mediator.Ex.Chakad.Activation.Callback.Models.SubModels;
using Mediator.Ex.Chakad.Activation.Callback.Shares;
using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace Mediator.Ex.Chakad.Activation.Callback.Models
{
    public class InputRequest
    {
        public string Signature { get; set; }
        
        public string Sign_Date { get; set; }
        
        public void Validate()
        {
            if (string.IsNullOrWhiteSpace(Signature))
                throw new MediatorException("InvalidSignature", (int)RsCodeType.InvalidSignature);
        }
    }

    public class ActivationInputRequest
    {
        public int RequestType { get; set; }
        
        public string MobileNumber { get; set; }
        
        public string SimlessIdentifier { get; set; }
        
        public CustomerActivationInputRequest Customer { get; set; }
        
        public OrganizationActivationInputRequest Organization { get; set; }
        
        public int LegalStamp { get; set; }
       
        public int TokenType { get; set; }
        
        public string BankCode { get; set; }
       
        public string RequestDateTime { get; set; }
        
        public string ChallengeCode { get; set; }
        
        public string ActivationTicketId { get; set; }
       
        public SignActivationInputRequest Sign { get; set; }

        public string TransactionId { get; set; }
    }
}
