using Mediator.Ex.Nix.Gomrok.WS96.Shared;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Text;

namespace Mediator.Ex.Nix.Gomrok.WS96.Models
{
    public class OutputRequest
    {      
        public static string Create(InputRequest inputRequest)
        {
            if (inputRequest is null)
                return null;

            var outputRequest = new StringBuilder($"/");
            outputRequest.Append(inputRequest.RemainingAmount);
            outputRequest.Append("/");
            outputRequest.Append(inputRequest.BankGuaranteeNo);

            return outputRequest.ToSafeString();
        }
    }
}
