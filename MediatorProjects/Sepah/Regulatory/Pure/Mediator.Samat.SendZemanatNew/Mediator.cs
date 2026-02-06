using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace Mediator.Samat.SendZemanatNew
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            await Task.Run(() =>
            {
                string requestContents = Encoding.UTF8.GetString(dispatcherMessage.BodyBytes);
                var requestItem = requestContents.JsonDeserialize<SendZemanatNewRequest>();

                var sendingXml =
                $@"<?xml version=""1.0"" encoding=""utf-8""?>
                    <soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:tem=""http://tempuri.org/"" xmlns:sam=""http://schemas.datacontract.org/2004/07/Samat.Base.DataContract"">
                    <soapenv:Header/>
                    <soapenv:Body>
                        <tem:SendZemanatNew>
                             <tem:customer>
                                <sam:CustomerType>{requestItem.customer.CustomerType}</sam:CustomerType>
                                <sam:LegalId>{requestItem.customer.LegalId}</sam:LegalId>
                                <sam:NationalCd>{requestItem.customer.NationalCd}</sam:NationalCd>
                                <sam:Sex>{requestItem.customer.Sex}</sam:Sex>
                                <sam:ShahabCd>{requestItem.customer.ShahabCd}</sam:ShahabCd>
                            </tem:customer>
                            <tem:zemanatNew>
                                <sam:ArzCode>{requestItem.zemanatNew.ArzCode}</sam:ArzCode>
                                <sam:ArzRate>{requestItem.zemanatNew.ArzRate}</sam:ArzRate>
                                <sam:BankCode>{requestItem.zemanatNew.BankCode}</sam:BankCode>
                                <sam:EconomicDtl>{requestItem.zemanatNew.EconomicDtl}</sam:EconomicDtl>
                                <sam:EconomicPrt>{requestItem.zemanatNew.EconomicPrt}</sam:EconomicPrt>
                                <sam:LastMatDate>{requestItem.zemanatNew.LastMatDate}</sam:LastMatDate>
                                <sam:MaliatNo>{requestItem.zemanatNew.MaliatNo}</sam:MaliatNo>
                                <sam:OwnerType>{requestItem.zemanatNew.OwnerType}</sam:OwnerType>
                                <sam:PersonCount>{requestItem.zemanatNew.PersonCount}</sam:PersonCount>
                                <sam:RequestNum>{requestItem.zemanatNew.RequestNum}</sam:RequestNum>
                                <sam:ShobeCode>{requestItem.zemanatNew.ShobeCode}</sam:ShobeCode>
                                <sam:TasResource>{requestItem.zemanatNew.TasResource}</sam:TasResource>
                                <sam:ZemanatAm>{requestItem.zemanatNew.ZemanatAm}</sam:ZemanatAm>
                                <sam:ZemanatDate>{requestItem.zemanatNew.ZemanatDate}</sam:ZemanatDate>
                                <sam:ZemanatType>{requestItem.zemanatNew.ZemanatType}</sam:ZemanatType>
                                <sam:ZemanatWithOutMat>{requestItem.zemanatNew.ZemanatWithOutMat}</sam:ZemanatWithOutMat>
                            </tem:zemanatNew>
                        </tem:SendZemanatNew>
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
                result = response.Body.SendZemanatNewResponse.SendZemanatNewResult;
            }
            else
            if (!response.Body.SendZemanatNewResponse.SendZemanatNewResult.HasError.ToSafeBool())
            {
                result = new
                {
                    EndPointResponse = response.Body.SendZemanatNewResponse.SendZemanatNewResult,
                    IsSuccess = true,
                    Message = (await requestManager.GetResultMessageByRsCode(1)).FaMessage,
                    RsCode = 1,
                    ResultData = response.Body.SendZemanatNewResponse.SendZemanatNewResult.ReturnValue,
                };
            }
            else
            {
                var resultMessage = await requestManager.GetThirdPartyResultMessages("Samat", response.Body.SendZemanatNewResponse.SendZemanatNewResult.Errors.Error[0].ErrorCd);
                result = new
                {
                    EndPointResponse = response.Body.SendZemanatNewResponse.SendZemanatNewResult,
                    IsSuccess = false,
                    Message = resultMessage.FaMessage,
                    RsCode = resultMessage.RsCode,
                    ResultData = response.Body.SendZemanatNewResponse.SendZemanatNewResult.ReturnValue
                };
            }

            dispatcherMessage.EndPointResponse = result.ToJson();
            dispatcherMessage.ContentType = "application/json";
        }
    }
}
