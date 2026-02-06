using Mediator.Dgt.Pod.CorePlatform.DepositPodSignList.Business.Models;
using Mediator.Dgt.Pod.CorePlatform.DepositPodSignList.Business.Shared;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System.Collections.Generic;

namespace Mediator.Dgt.Pod.CorePlatform.DepositPodSignList.Business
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
                    throw new MediatorException(ConstVariables.MediatorExceptionMessage, (int)RsCodeTypes.UnknownError);


                var extractData = JsonConvert.DeserializeObject<Result>(dispatcherMessage.GetExtraValue<string>($"{ConstVariables.PrefixResponse}-{ConstVariables.AccountIntegrityWithSignResultMediator}"));

                if (extractData == null)
                    throw new MediatorException("GetDepositInfoBusinessDataIsNull", (int)RsCodeTypes.UnknownError);

               

                if (response.IsSuccess)
                {
                    extractData.ResultData.Sign = new List<string>();
                    extractData.ResultData.Sign.AddRange(response.ResultData.Result.PodDepositSigns.Select(x => x.Sign));

                    dispatcherMessage.EndPointResponse = extractData.ToSafeJson();
                    dispatcherMessage.ContentType = ConstVariables.ContentTypeApplicationJson;
                    dispatcherMessage.SetExtraValue($"{ConstVariables.PrefixResponse}-{ConstVariables.AccountIntegrityWithSignResultMediator}", dispatcherMessage.EndPointResponse.ToSafeString());

                }
                else
                {
                    var result = Result.Create(response);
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
