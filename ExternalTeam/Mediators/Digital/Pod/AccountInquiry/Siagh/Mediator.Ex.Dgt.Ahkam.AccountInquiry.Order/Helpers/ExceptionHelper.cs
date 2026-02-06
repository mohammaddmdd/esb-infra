using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.Ex.Dgt.Ahkam.AccountInquiry.Order.Helpers
{
    public class ExceptionHelper
    {
        public static async Task GenerateExceptionWithMessage(IRequestManager requestManager, int sourceCode)
        {
            var message = await requestManager.GetResultMessageByRsCode(sourceCode);
            throw new MediatorException(message.FaMessage, sourceCode);
        }
    }
}
