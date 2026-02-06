using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Threading.Tasks;
using Newtonsoft.Json;
using System.Linq;
using System.Text;
using System;
using Polly;

namespace Mediator.Fida.GetNaturalPerson
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestObject>();

                dispatcherMessage.RequestHeaders.Add("Access-Control-Request-Method", new string[] { "" });

                var fidaToken = dispatcherMessage.GetExtraValue<string>("FidaToken");
                if (!dispatcherMessage.RequestHeaders.ContainsKey("Authorization"))
                    dispatcherMessage.RequestHeaders.Add("Authorization", new string[] { fidaToken });
                else
                    dispatcherMessage.RequestHeaders["Authorization"] = new string[] { fidaToken };

                dispatcherMessage.EndPointModel.QueryStrings = new Dictionary<string, string> { { "id", inputRequest.Id } };
                dispatcherMessage.ContentType = "application/json; charset=utf-8";
                dispatcherMessage.HttpMethod = HttpMethodType.Get;
            }
            catch (MediatorException me)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw;
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            bool isPure = false;
            if (dispatcherMessage.RequestHeaders.Any(a => a.Key == "IsPure"))
                isPure = dispatcherMessage.RequestHeaders["IsPure"][0].ToSafeBool();
            try
            {
                if (dispatcherMessage.EndPointResponse.Equals("null", StringComparison.OrdinalIgnoreCase))
                    throw new MediatorException("ResponseBodyNull", 0);               

                try
                {
                    var faildResponse = JsonConvert.DeserializeObject<ResponseMessage>(dispatcherMessage.EndPointResponse);
                    if (faildResponse?.Message != null)
                    {
                        if (faildResponse.Message == "Authorization has been denied for this request.")
                        {
                            await cacheService.DeleteKey("FidaToken");
                            //return to previous mediator 
                            dispatcherMessage.MediatorIndex--;
                            return;
                        }
                        throw new MediatorException(faildResponse.Message, 0);
                    }
                }
                catch (MediatorException)
                {
                    throw;
                }
                catch (Exception)
                {                   
                }
                
                if (!isPure)
                {
                    var successResponse = JsonConvert.DeserializeObject<ResponseObject>(dispatcherMessage.EndPointResponse);
                    var esbMessage = (await requestManager.GetResultMessageByRsCode(successResponse == null ? 0 : 1));
                    dispatcherMessage.EndPointResponse = new
                    {
                        EndPointResponse = dispatcherMessage.EndPointResponse,
                        IsSuccess = successResponse == null ? false : true,
                        Message = esbMessage.FaMessage,
                        RsCode = esbMessage.RsCode,
                        ResultData = dispatcherMessage.EndPointResponse,
                    }.ToJson();
                }        
                
            }
            catch (Exception ex)
            {
                if (!(ex is MediatorException))
                    logger.MediatorOutFlowCatch(ex.Message, ex);

                if (isPure)
                    dispatcherMessage.EndPointResponse = new ResponseObject().ToJson();
                else
                {
                    var esbMessage = await requestManager.GetResultMessageByRsCode(0);
                    dispatcherMessage.EndPointResponse = new
                    {
                        EndPointResponse = dispatcherMessage.EndPointResponse,
                        IsSuccess = false,
                        Message = esbMessage.FaMessage,
                        RsCode = esbMessage.RsCode,
                        ResultData = dispatcherMessage.EndPointResponse,
                    }.ToJson();
                }
            }
            dispatcherMessage.ContentType = "application/json";
        }
    }
}
