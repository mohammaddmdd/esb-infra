using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Text;

namespace Mediator.Ex.Nix.Gomrok.WS98.Models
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
            outputRequest.Append(inputRequest.Date);
            outputRequest.Append("/");
            outputRequest.Append(inputRequest.Houre);
            outputRequest.Append("/");
            outputRequest.Append(inputRequest.Minute);
            outputRequest.Append("/");
            outputRequest.Append(inputRequest.Second);
            return outputRequest.ToSafeString();
        }
    }
}
