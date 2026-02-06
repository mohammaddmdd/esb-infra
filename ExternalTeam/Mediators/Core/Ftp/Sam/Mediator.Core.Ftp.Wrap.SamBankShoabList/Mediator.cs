using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using Mediator.Core.Ftp.SamBankShoabList.Models;
using ServiceBus.ApiGateway.Core.Business.Options;

namespace Mediator.Core.Ftp.SamBankShoabList
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var reqBody = dispatcherMessage.GetExtraValue<string>("RESPONSE-MEDIATOR.CBIREST.GETBANKSHOABLIST");

                if (string.IsNullOrEmpty(reqBody))
                    throw new MediatorException("CheckInput", 0);

                var inputRequest = reqBody.JsonDeserialize<InternalRequest>();

                if (inputRequest.IsSuccess)
                {
                    var outputRequest = OutputRequest.Create(
                                         dispatcherMessage.GetEndPoint(),
                                      dispatcherMessage.ApiOptions["FtpCorePathSamBankShoab"],
                                      $@"{DateTime.Now:yyyyMMddHHmmssfff}.json",
                                       dispatcherMessage.GetRequestTimeout().TotalMilliseconds,
                                      inputRequest.ResultData.ToJson());

                    dispatcherMessage.SetExtraValue("REQUEST-MEDIATOR.EX.FTP.UPLOADFILE", outputRequest.ToJson());
                    dispatcherMessage.IsPreMediationStep = true;
                }
                else
                {
                    dispatcherMessage.EndPointResponse = reqBody;
                    dispatcherMessage.ContentType = "application/json";
                }
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }
    }
}