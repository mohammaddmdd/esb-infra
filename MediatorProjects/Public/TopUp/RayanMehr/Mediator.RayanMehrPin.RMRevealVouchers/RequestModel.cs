using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Business.Helper;


namespace Mediator.RayanMehrPin.RMRevealVouchers
{
    public class RequestModel
    {
        [JsonProperty(Required = Required.Always)]
        public long ReferenceId { get; set; }

        internal string GenerateXmlRequest()
        {
            var merchantId = SystemSettings.RequestManagerOptions.MediatorOptions["RayanMehrTopupMerchantId"];
            var xmlRequest = $@"<soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:tem=""http://tempuri.org/"" xmlns:ray=""http://schemas.datacontract.org/2004/07/Rayanmehr.eCharge.WebService.DataContracts.Strict.Version7"">
                                    <soapenv:Header>
                                        <wsse:Security xmlns:wsse=""http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-secext-1.0.xsd"">
                                        <wsse:UsernameToken>
                                            <wsse:Username>{SystemSettings.RequestManagerOptions.MediatorOptions["RayanMehrTopupUsername"]}</wsse:Username>
                                            <wsse:Password>{SystemSettings.RequestManagerOptions.MediatorOptions["RayanMehrTopupPassword"]}</wsse:Password>
                                        </wsse:UsernameToken>
                                        </wsse:Security>
                                    </soapenv:Header>
                                    <soapenv:Body>
                                       <tem:RevealVouchers>
                                          <tem:request>
                                             <ray:MerchantId>{(string.IsNullOrWhiteSpace(merchantId) ? "0" : merchantId)}</ray:MerchantId>
                                             <ray:ReferenceId>{ReferenceId}</ray:ReferenceId>
                                          </tem:request>
                                       </tem:RevealVouchers>
                                    </soapenv:Body>
                                </soapenv:Envelope>";
            return xmlRequest;
        }
    }
}
