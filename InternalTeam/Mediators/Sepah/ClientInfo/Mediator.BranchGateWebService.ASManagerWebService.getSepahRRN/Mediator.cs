using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using System.Net;

namespace Mediator.BranchGateWebService.ASManagerWebService.getSepahRRN
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var transactionId = await requestManager.GenerateNewTid(dispatcherMessage.Client);

            try
            {
                logger.LogInformation($"Try to create MediateInFlow for getSepahReferenceRetrievalNumber. transactionId: {transactionId}.");

                await cacheService.SetTransactionId(dispatcherMessage.ClientId + ":" + transactionId);
                dispatcherMessage.EndPointResponse = $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                    <S:Envelope xmlns:S=""http://schemas.xmlsoap.org/soap/envelope/"">
                        <S:Header>
                            <WorkContext xmlns=""http://oracle.com/weblogic/soap/workarea/"">rO0ABXoAAAF2ABp3ZWJsb2dpYy5hcHAuQVNBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgwNDMxLjM3MAAhd2VibG9naWMuYXBwLkFTTWFuYWdlckFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAAMMTM5NzA4MTIuODYyACx3ZWJsb2dpYy5hcHAuV2ViU2VydmljZUJyYW5jaEdhdGVBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgwNzE2LjMwNAAid2VibG9naWMuYXBwLkxvZ1NlcnZpY2VBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQACzEzOTcxMDAyLjc2AAA=</WorkContext>
                        </S:Header>
                        <S:Body>
                            <ns0:getSepahReferenceRetrievalNumberResponse xmlns:ns0=""http://ws/"">
                                <return>{transactionId}</return>
                            </ns0:getSepahReferenceRetrievalNumberResponse>
                        </S:Body>
                    </S:Envelope>";
            }
            catch (Exception ex)
            {
                ex.Data.Add("dispatcherMessage.EndPointResponse", dispatcherMessage.EndPointResponse);
                ex.Data.Add("transactionId", transactionId);
                logger.MediatorInFlowCatch("getSepahReferenceRetrievalNumber failed.", ex);

                object[] exceptionParams = {
                    "description", null,
                    "errorCode", "101003",
                    "errorMessage", "نوع درگاه را ارسال نمایید",
                    "exceptionDate", "",
                    "exceptionTime", "",
                    "refId", null
                };

                throw new ASManagerGateException("101003", ex.Message, "", "", HttpStatusCode.BadRequest, exceptionParams);
            }
        }
    }
}
