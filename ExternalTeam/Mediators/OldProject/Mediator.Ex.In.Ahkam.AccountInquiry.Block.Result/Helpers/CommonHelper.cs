using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System.Threading.Tasks;

namespace Mediator.Ex.In.Ahkam.AccountInquiry.Block.Result.Helpers
{
    public static class CommonHelper
    {
        public async static Task SetFailedResponse(IRequestManager requestManager, string source, int code)
        {
            var message = await requestManager.GetThirdPartyResultMessages(source, code.ToString());
            throw new MediatorException(message.FaMessage, code);
        }
    }
}
