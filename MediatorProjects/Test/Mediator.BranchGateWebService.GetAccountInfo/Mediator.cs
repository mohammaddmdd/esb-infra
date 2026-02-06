using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System.Threading.Tasks;
using System.Threading;

namespace Mediator.BranchGateWebService.CardManagerWebService.getShetabCardInfo
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {           
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var result = $@"<S:Envelope xmlns:S=""http://schemas.xmlsoap.org/soap/envelope/"">
                            <S:Header>
                                <WorkContext xmlns=""http://oracle.com/weblogic/soap/workarea/"">rO0ABXoAAAHWABp3ZWJsb2dpYy5hcHAuQVNBcHBsaWNhdGlvbgAAAN...>
                            </S:Header>
                            <S:Body>
                                <ns0:getShetabCardInfoResponse xmlns:ns0=""http://ws/"">
                                    <return>
                                        <additionalReceiptInfo/>
                                        <controllingData>00000000</controllingData>
                                        <defaultAccount/>
                                        <firstName>فهيمه محبي</firstName>
                                        <lastName></lastName>
                                    </return>
                                </ns0:getShetabCardInfoResponse>
                            </S:Body>
                        </S:Envelope>";

            dispatcherMessage.EndPointResponse = result;
            dispatcherMessage.ContentType = "text/xml; charset=utf-8";
        }
    }
}
