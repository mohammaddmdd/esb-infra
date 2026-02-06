using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Text;

namespace Mediator.Ex.Nix.Gomrok.WS93.Models
{
    public class OutputRequest
    {
        public static string Create(InputRequest inputRequest)
        {
            if (inputRequest == null)
                return null;
            var outputRequest = new StringBuilder($"/");
            outputRequest.Append(inputRequest.BankGuaranteeNo);
            outputRequest.Append("/");
            outputRequest.Append(inputRequest.ExpirationDate);
            outputRequest.Append("/");
            outputRequest.Append(inputRequest.PayeeAccountNumber);
            outputRequest.Append("/");
            outputRequest.Append(inputRequest.GuarantorNationalNo);
            outputRequest.Append("/");
            outputRequest.Append(inputRequest.GuaranteeAmount);
            return outputRequest.ToSafeString();
            
        }
    }
}
