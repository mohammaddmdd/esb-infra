using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Helper;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Enums;

namespace Mediator.ClientInfo.InstallmentContract
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            string requestContent = dispatcherMessage.BodyBytes.ConvertToString();
            RequestObject requestObject = requestContent.JsonDeserialize<RequestObject>();

            var mediatorOptions = dispatcherMessage.ApiOptions;
            string sepahUsername = mediatorOptions["SepahUsername"];
            string sepahPassword = mediatorOptions["SepahPassword"];
            string gateIndex = mediatorOptions["GateIndex"];
            string gateType = mediatorOptions["GateType"];

            var sendingXml =
            $@"<soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:ws=""http://ws/"">
                       <soapenv:Header/>
                          <soapenv:Body>
                             <ws:getStatemantInstallmentsContract>
                                <clientInfo>
                                   <gateIndex>{gateIndex}</gateIndex>
                                   <gateType>{gateType}</gateType>
                                   <sequence>{(await cacheService.GetSequenceNumber()).ToString().PadLeft(8, '0')}</sequence>
                                   <userCredentials>
                                      <userName>{sepahUsername}</userName>
                                      <userPassword>{sepahPassword}</userPassword>
                                   </userCredentials>
                                </clientInfo>
                                <branchCode>{requestObject.BranchCode}</branchCode>
                                <contractNum>{requestObject.ContractNumber}</contractNum>
                                <accountNumber>{requestObject.AccountNumber}</accountNumber>
                             </ws:getStatemantInstallmentsContract>
                          </soapenv:Body>
                    </soapenv:Envelope>";
            dispatcherMessage.HttpMethod=HttpMethodType.Post;
            dispatcherMessage.SecondaryBodyBytes = Encoding.UTF8.GetBytes(sendingXml);
            dispatcherMessage.ContentType = "text/xml; charset=utf-8";

        }
        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            string endPointResponse = dispatcherMessage.EndPointResponse;
            if (string.IsNullOrWhiteSpace(endPointResponse))
            {
                var message = await requestManager.GetResultMessageByRsCode(1038);
                message.EnMessage = "UNSUCCESSFUL";
            }
            else
            {
                dynamic serializedResult = null;
                await Policy<dynamic>
                  .Handle<InvalidOperationException>()
                  .FallbackAsync(async (cancellationToken) => serializedResult = await endPointResponse.XmlDeserialize<GeneralVO>())
                  .ExecuteAsync(async () => serializedResult = await endPointResponse.XmlDeserialize<GetStatemantInstallmentsContractResponse>());

                if (serializedResult is GetStatemantInstallmentsContractResponse)
                {
                }
                else
                {
                }

            }
        }
    }
}
