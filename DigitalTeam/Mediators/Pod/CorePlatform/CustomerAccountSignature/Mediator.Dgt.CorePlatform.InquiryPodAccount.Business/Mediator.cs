using Mediator.Dgt.CorePlatform.InquiryPodAccount.Business.Models;
using Mediator.Dgt.CorePlatform.InquiryPodAccount.Business.Shared;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.Dgt.CorePlatform.InquiryPodAccount.Business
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
                    throw new MediatorException(ConstVariables.ResponseInquiryPodAccount, (int)RsCodeTypes.UnknownError);

                if(!response.IsSuccess)
                    throw new MediatorException(ConstVariables.ResponseInquiryPodAccountUnsuccess, response.RsCode);

                dispatcherMessage.SetExtraValue($"{ConstVariables.PrefixResponse}-{ConstVariables.InquiryPodAccountMediator}", response.ResultData?.PodAccount?.DepositNumber.ToSafeString());
                logger.LogInformation($"ExtraValue: {ConstVariables.PrefixResponse}-{ConstVariables.InquiryPodAccountMediator} => {response.ResultData?.PodAccount?.DepositNumber.ToSafeString()}");

                dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.IndexOf(ConstVariables.PodServiceMediator);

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
