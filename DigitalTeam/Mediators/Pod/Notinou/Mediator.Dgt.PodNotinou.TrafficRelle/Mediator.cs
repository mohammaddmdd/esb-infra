using Mediator.Dgt.PodNotinou.TrafficRelle.Helpers;
using Mediator.Dgt.PodNotinou.TrafficRelle.Models;
using Mediator.Dgt.PodNotinou.TrafficRelle.Shared;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Threading.Tasks;

namespace Mediator.Dgt.PodNotinou.TrafficRelle
{
    /// <summary>
    /// ارائه سرویس دریافت پیامک مشتری
    /// ESBDGT-205,ESBDGT-289
    /// </summary>
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = InputRequest.Create((NameValueCollection)dispatcherMessage.RequestResponse.QueryString);


                List<ErrorItemWithValue> errors = new List<ErrorItemWithValue>();

                CommonHelper.IsNullOrEmpty(inputRequest.To, nameof(InputRequest.To), ref errors);
                CommonHelper.IsNullOrEmpty(inputRequest.From, nameof(InputRequest.From), ref errors);
                CommonHelper.IsNullOrEmpty(inputRequest.Text, nameof(InputRequest.Text), ref errors);

                if (errors.Any())
                    throw new MediatorException("InputRequestPropertyNullOrEmpty", (int)RsCodeTypes.WrongInputParameters, errors);

                var relleMapConfig = JsonConvert.DeserializeObject<Dictionary<string, List<RelleMap>>>(dispatcherMessage.ApiOptions[Settings.RelleMapDictionary]);
                var isPossibleToPush = relleMapConfig.Any(e => e.Key == inputRequest.To && e.Value.Any(e => e.Url.ToLower() == dispatcherMessage.EndPointModel.EndPointUri.ToLower()));

                if (isPossibleToPush)
                {
                    dispatcherMessage.EndPointModel.QueryStrings = OutputRequest.Create(inputRequest);
                    dispatcherMessage.ContentType = ConstVariables.ContentTypeTextPlain;
                    dispatcherMessage.HttpMethod = HttpMethodType.Get;
                }
                else
                {
                    if (dispatcherMessage.MediatorIndex + 1 < dispatcherMessage.ModuleApiSteps.Count)
                        dispatcherMessage.MediatorIndex += 1;

                    logger.LogWarning($"SarShomareh:{inputRequest.To} NotFoundInConfig");
                }

            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeTypes.UnknownError);
            }
        }
        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                if (dispatcherMessage.IsSyncQueueRequest == false)
                {
                    var message = dispatcherMessage.IsSuccessStatusCode
                    ? await requestManager.GetResultMessageByRsCode((int)RsCodeTypes.SuccessResult)
                    : await requestManager.GetResultMessageByRsCode(dispatcherMessage.ApiOptions[Settings.AsyncErrorCode].ToSafeInt());
                    dispatcherMessage.EndPointResponse = Result.Create(message).ToSafeJson();
                    dispatcherMessage.ContentType = ConstVariables.ContentTypeApplicationJson;
                }

            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeTypes.UnknownError);
            }
        }
    }
}
