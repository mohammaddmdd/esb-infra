using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.Ex.In.Core.BlockUnBlockAmountForSiagh.Order.Helpers
{
    public static class ExceptionHelper
    {
        public static async Task GenerateExceptionWithMessage(IRequestManager requestManager, string sourceName, int sourceCode)
        {
            var message = await requestManager.GetThirdPartyResultMessages(sourceName, sourceCode.ToString());
            throw new MediatorException(message.FaMessage, sourceCode);
        }
    }
}
