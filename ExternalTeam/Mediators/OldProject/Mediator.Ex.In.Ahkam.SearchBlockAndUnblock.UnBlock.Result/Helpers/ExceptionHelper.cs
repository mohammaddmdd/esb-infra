using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.Ex.In.Ahkam.SearchBlockAndUnblock.Unblock.Result.Helpers
{
    public static class ExceptionHelper
    {
        public static async Task GenerateExceptionWithMessage(IRequestManager requestManager, string sourceName, int sourceCode)
        {
            var message = await requestManager.GetThirdPartyResultMessages(sourceName, sourceCode.ToString());
            throw new MediatorException(message.FaMessage, sourceCode);
        }
        public static async Task GenerateExceptionWithMessage(IRequestManager requestManager, int esbSourceCode, int sourceCode)
        {
            var message = await requestManager.GetResultMessageByRsCode(esbSourceCode);
            throw new MediatorException(message.FaMessage, sourceCode);
        }
        public static async Task GenerateExceptionWithMessage(IRequestManager requestManager, int sourceCode)
        {
            var message = await requestManager.GetResultMessageByRsCode(sourceCode);
            throw new MediatorException(message.FaMessage, sourceCode);
        }
    }
}