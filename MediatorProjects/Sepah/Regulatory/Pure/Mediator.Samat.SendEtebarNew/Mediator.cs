using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Serialization;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.Samat.SendEtebarNew
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            await Task.Run(() =>
            {
                string requestContents = Encoding.UTF8.GetString(dispatcherMessage.BodyBytes);
                var requestItem = requestContents.JsonDeserialize<SendEtebarNewRequest>();

                var sendingXml =
                $@"<?xml version=""1.0"" encoding=""utf-8""?>
                    <soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:tem=""http://tempuri.org/"" xmlns:sam=""http://schemas.datacontract.org/2004/07/Samat.Base.DataContract"">
                        <soapenv:Header/>
                        <soapenv:Body>
                            <tem:SendEtebarNew>
                                <tem:customer>
                                    <sam:CustomerType>{requestItem.customer.CustomerType}</sam:CustomerType>
                                    <sam:LegalId>{requestItem.customer.LegalId}</sam:LegalId>
                                    <sam:NationalCd>{requestItem.customer.NationalCd}</sam:NationalCd>
                                    <sam:Sex>{requestItem.customer.Sex}</sam:Sex>
                                    <sam:ShahabCd>{requestItem.customer.ShahabCd}</sam:ShahabCd>
                                </tem:customer>
                                <tem:etebarNew>
                                    <sam:ArzCode>{requestItem.etebarNew.ArzCode}</sam:ArzCode>
                                    <sam:ArzRate>{requestItem.etebarNew.ArzRate}</sam:ArzRate>
                                    <sam:BankCode>{requestItem.etebarNew.BankCode}</sam:BankCode>
                                    <sam:EconomicDtl>{requestItem.etebarNew.EconomicDtl}</sam:EconomicDtl>
                                    <sam:EconomicPrt>{requestItem.etebarNew.EconomicPrt}</sam:EconomicPrt>
                                    <sam:EtebarAm>{requestItem.etebarNew.EtebarAm}</sam:EtebarAm>
                                    <sam:EtebarDate>{requestItem.etebarNew.EtebarDate}</sam:EtebarDate>
                                    <sam:EtebarType>{requestItem.etebarNew.EtebarType}</sam:EtebarType>
                                    <sam:LastMatDate>{requestItem.etebarNew.LastMatDate}</sam:LastMatDate>
                                    <sam:MaliatNo>{requestItem.etebarNew.MaliatNo}</sam:MaliatNo>
                                    <sam:OwnerType>{requestItem.etebarNew.OwnerType}</sam:OwnerType>
                                    <sam:PersonCount>{requestItem.etebarNew.PersonCount}</sam:PersonCount>
                                    <sam:RequestNum>{requestItem.etebarNew.RequestNum}</sam:RequestNum>
                                    <sam:ShobeCode>{requestItem.etebarNew.ShobeCode}</sam:ShobeCode>
                                    <sam:TasResource>{requestItem.etebarNew.TasResource}</sam:TasResource>
                                 </tem:etebarNew>
                            </tem:SendEtebarNew>
                        </soapenv:Body>
                    </soapenv:Envelope>";

                dispatcherMessage.SecondaryBodyBytes = Encoding.UTF8.GetBytes(sendingXml);
                dispatcherMessage.ContentType = "text/xml; charset=utf-8";
            });
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            object result = new object();
            XmlSerializer serializer = new XmlSerializer(typeof(Envelope));
            Envelope response;
            using (TextReader reader = new StringReader(dispatcherMessage.EndPointResponse))
            {
                response = (Envelope)serializer.Deserialize(reader);
            }
            bool isPure = false;
            if (dispatcherMessage.RequestHeaders.Any(a => a.Key == "IsPure"))
                isPure = dispatcherMessage.RequestHeaders["IsPure"].First().ToSafeBool();

            if (isPure)
            {
                result = response.Body.SendEtebarNewResponse.SendEtebarNewResult;
            }
            else
            if (!response.Body.SendEtebarNewResponse.SendEtebarNewResult.HasError.ToSafeBool())
            {
                result = new
                {
                    EndPointResponse = response.Body.SendEtebarNewResponse.SendEtebarNewResult,
                    IsSuccess = true,
                    Message = (await requestManager.GetResultMessageByRsCode(1)).FaMessage,
                    RsCode = 1,
                    ResultData = response.Body.SendEtebarNewResponse.SendEtebarNewResult.ReturnValue,
                };
            }
            else
            {
                var resultMessage = await requestManager.GetThirdPartyResultMessages("Samat", response.Body.SendEtebarNewResponse.SendEtebarNewResult.Errors.Error[0].ErrorCd);
                result = new
                {
                    EndPointResponse = response.Body.SendEtebarNewResponse.SendEtebarNewResult,
                    IsSuccess = false,
                    Message = resultMessage.FaMessage,
                    RsCode = resultMessage.RsCode,
                    ResultData = response.Body.SendEtebarNewResponse.SendEtebarNewResult.ReturnValue
                };
            }

            dispatcherMessage.EndPointResponse = result.ToJson();
            dispatcherMessage.ContentType = "application/json";
        }
    }
}
