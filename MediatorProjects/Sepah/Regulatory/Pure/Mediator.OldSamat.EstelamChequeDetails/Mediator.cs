using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;
using Mediator.OldSamat.EstelamChequeDetails.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.OldSamat.EstelamChequeDetails
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestContents = dispatcherMessage.BodyBytes.ConvertToString();
                var requestItem = requestContents.JsonDeserialize<InputRequest>();

                var sendingXml = OutputRequest.Set(requestItem,
                    SystemSettings.RequestManagerOptions.MediatorOptions["ChequeStatusUsername"],
                    SystemSettings.RequestManagerOptions.MediatorOptions["ChequeStatusPassword"]);

                dispatcherMessage.BodyBytes = sendingXml.ConvertToBytes();
                dispatcherMessage.ContentType = "text/xml; charset=utf-8";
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
            object result;
            var isPure = false;
            if (dispatcherMessage.RequestHeaders.Any(a => a.Key == "IsPure"))
                isPure = dispatcherMessage.RequestHeaders["IsPure"].First().ToSafeBool();
            try
            {
                var serializer = new XmlSerializer(typeof(Envelope));
                Envelope response;
                using (TextReader reader = new StringReader(dispatcherMessage.EndPointResponse))
                {
                    response = (Envelope)serializer.Deserialize(reader);
                    // nullResponse = (NullEnvelope)serializer.Deserialize(reader);
                }

                var samatResponse = response?.Body?.EstelamChequeDetailsResponse?.EstelamChequeDetailsResult;

                if (samatResponse == null)
                {
                    throw new MediatorException("SamatResponseIsNull", 0);
                }
                else
                {
                    if (isPure)
                    {
                        result = samatResponse;
                    }
                    else if (!samatResponse.HasError.ToSafeBool())
                    {
                        result = new
                        {
                            EndPointResponse = samatResponse,
                            IsSuccess = true,
                            Message = (await requestManager.GetResultMessageByRsCode(1)).FaMessage,
                            RsCode = 1,
                            ResultData = samatResponse.ReturnValue,
                        };
                    }
                    else
                    {
                        var resultMessage = await requestManager.GetThirdPartyResultMessages("Samat", samatResponse.ErrorCode);

                        result = new
                        {
                            EndPointResponse = samatResponse,
                            IsSuccess = false,
                            Message = resultMessage.FaMessage,
                            resultMessage.RsCode,
                            ResultData = samatResponse.ReturnValue
                        };
                    }
                }
            }
            catch (Exception ex)
            {
                if (!(ex is MediatorException))
                    logger.MediatorOutFlowCatch(ex.Message, ex);

                if (isPure)
                    result = new EstelamChequeDetailsResult();
                else
                    result = new
                    {
                        EndPointResponse = new EstelamChequeDetailsResult(),
                        IsSuccess = false,
                        Message = (await requestManager.GetResultMessageByRsCode(0)).FaMessage,
                        RsCode = 0,
                        ResultData = new ReturnValue(),
                    };
            }

            dispatcherMessage.EndPointResponse = result.ToSafeJson();
            dispatcherMessage.ContentType = "application/json";
        }
    }
}