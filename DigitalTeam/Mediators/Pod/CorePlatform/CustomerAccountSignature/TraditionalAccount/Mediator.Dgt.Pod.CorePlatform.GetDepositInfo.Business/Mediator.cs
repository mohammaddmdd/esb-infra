using Mediator.Dgt.Pod.CorePlatform.GetDepositInfo.Business.Models;
using Mediator.Dgt.Pod.CorePlatform.GetDepositInfo.Business.Shared;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.Dgt.Pod.CorePlatform.GetDepositInfo.Business
{
    /// <summary>
    /// ESBDGT-937
    ///یکپارچکی کورسنتی و دیجیتال به همراه نمایش امضا 
    /// </summary>
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();

                if (inputRequestModel == null)
                    throw new MediatorException("GetDepositInfoBusinessIsNull", (int)RsCodeTypes.UnknownError);


                var output = OutputRequest.Create(inputRequestModel).ToSafeJson();
                dispatcherMessage.SecondaryBodyBytes = output.ConvertToBytes();
                dispatcherMessage.ContentType = ConstVariables.ContentTypeApplicationJson;
                dispatcherMessage.HttpMethod = HttpMethodType.Post;

            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch($"Unhandled - {ex.Message}", ex);
                throw new MediatorException(ex.Message, (int)RsCodeTypes.UnknownError);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {


                var response = dispatcherMessage.EndPointResponse?.JsonDeserialize<Response>();
                if (response == null)
                    throw new MediatorException(ConstVariables.MediatorExceptionMessage, (int)RsCodeTypes.UnknownError);

                if (response.IsSuccess)
                {
                    dispatcherMessage.EndPointResponse = Result.CreateSuccess(response, logger).ToSafeJson();
                    dispatcherMessage.ContentType = ConstVariables.ContentTypeApplicationJson;
                    dispatcherMessage.SetExtraValue($"{ConstVariables.PrefixResponse}-{ConstVariables.GetDepositInfoResultMediator}", response.ToSafeJson());
                    dispatcherMessage.SetExtraValue($"{ConstVariables.PrefixResponse}-{ConstVariables.AccountIntegrityWithSignResultMediator}", dispatcherMessage.EndPointResponse.ToSafeString());

                }
                else
                {
                    var result = Result.CreateUnSuccess(response);
                    dispatcherMessage.EndPointResponse = result.ToSafeJson();
                    dispatcherMessage.ContentType = ConstVariables.ContentTypeApplicationJson;
                    dispatcherMessage.SetExtraValue($"{ConstVariables.PrefixResponse}-{ConstVariables.AccountIntegrityWithSignResultMediator}", dispatcherMessage.EndPointResponse.ToSafeString());

                }


            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {

                logger.MediatorOutFlowCatch($"Unhandled - {ex.Message}", ex);
                throw new MediatorException(ex.Message, (int)RsCodeTypes.UnknownError);
            }
        }
    }
}
