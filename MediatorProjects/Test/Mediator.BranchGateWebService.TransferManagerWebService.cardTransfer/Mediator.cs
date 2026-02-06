using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System.Threading.Tasks;
using System.Threading;

namespace Mediator.BranchGateWebService.TransferManagerWebService.cardTransfer
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
         
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var result = $@"S:Envelope xmlns:S=""http://schemas.xmlsoap.org/soap/envelope/"">
                            <S:Header>
                                <WorkContext xmlns=""http://oracle.com/weblogic/soap/workarea/"">rO0ABXoAAANEABp3ZWJsb2dpYy5hcHAuQVNBcHBsaWNhdGlvbgAAAN...>
                            </S:Header>
                            <S:Body>
                                <ns0:transferFromSepahCardToShetabCardWithoutCardResponse xmlns:ns0=""http://ws/"">
                                    <return>
                                        <affectedAccount></affectedAccount>
                                        <affectedDestinationAccount></affectedDestinationAccount>
                                        <authorizationIdentificationResponse>197</authorizationIdentificationResponse>
                                        <cardHolderConversionRate>1.0</cardHolderConversionRate>
                                        <cardHolderNonFractionalAmount>0</cardHolderNonFractionalAmount>
                                        <coreDate>13981015</coreDate>
                                        <coreTime>140002</coreTime>
                                        <remainderSet>
                                            <remainders>
                                                <nonFractionalRemainder>0</nonFractionalRemainder>
                                                <remainderType>ACTUAL_BALANCE</remainderType>
                                            </remainders>
                                            <remainders>
                                                <nonFractionalRemainder>0</nonFractionalRemainder>
                                                <remainderType>AVAILABLE_BALANCE</remainderType>
                                            </remainders>
                                        </remainderSet>
                                        <traceNumber>1207</traceNumber>
                                    </return>
                                </ns0:transferFromSepahCardToShetabCardWithoutCardResponse>
                            </S:Body>
                        </S:Envelope>";

            dispatcherMessage.EndPointResponse = result;
            dispatcherMessage.ContentType = "text/xml; charset=utf-8";
        }
    }
}
