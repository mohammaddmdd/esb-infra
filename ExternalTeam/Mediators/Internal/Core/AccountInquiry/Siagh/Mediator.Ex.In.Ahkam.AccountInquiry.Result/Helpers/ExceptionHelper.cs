using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.Ex.In.Ahkam.AccountInquiry.Result.Helpers
{
    public class ExceptionHelper
    {
        public static async Task GenerateExceptionWithMessage(IRequestManager requestManager, int esbSourceCode, int sourceCode)
        {
            var message = await requestManager.GetResultMessageByRsCode(esbSourceCode);
            throw new MediatorException(message.FaMessage, sourceCode);
        }
    }
}
