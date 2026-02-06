using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Options;

namespace Mediator.RayanMehrPin.RMRegisterVoucher
{
    public class RequestModel
    {
        [JsonProperty(Required = Required.Always)]
        public long ReferenceId { get; set; }
        public string NationalCode { get; set; }
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "Range(1::)=>2087")]
        public int Count { get; set; }
        [JsonProperty(Required = Required.Always)]
        public int ProductId { get; set; }
        [JsonConverter(typeof(ESBJsonConverter), "Length(:20)")]
        public string UserTid { get; set; }
        [JsonConverter(typeof(ESBJsonConverter), "Length(:12)")]
        public string MobileNumber { get; set; }

        public byte[] GenerateXMLRequest()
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
                                <tem:RegisterVoucher>                                       
                                    <tem:request>     
                                         <ray:Count>{Count}</ray:Count>          
                                         <ray:MerchantId>{(string.IsNullOrWhiteSpace(merchantId) ? "0" : merchantId)}</ray:MerchantId>                                                        
                                         <ray:MobileNumber>{MobileNumber}</ray:MobileNumber>                     
                                         <ray:NationalCode>{NationalCode}</ray:NationalCode>                                                                 
                                         <ray:OptionalMerchantData>{UserTid}</ray:OptionalMerchantData>                              
                                         <ray:ProductId>{ProductId}</ray:ProductId>                                   
                                         <ray:ReferenceId>{ReferenceId}</ray:ReferenceId>                                        
                                    </tem:request>                                         
                                </tem:RegisterVoucher>                                          
                            </soapenv:Body>
                        </soapenv:Envelope>";
            return xmlRequest.ConvertToBytes();
        }
    }
}
