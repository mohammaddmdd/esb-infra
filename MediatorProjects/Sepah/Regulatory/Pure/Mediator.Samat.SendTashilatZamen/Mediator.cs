using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;


namespace Mediator.Samat.SendTashilatZamen
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            await Task.Run(() =>
            {
                string requestContents = Encoding.UTF8.GetString(dispatcherMessage.BodyBytes);
                var requestItem = requestContents.JsonDeserialize<SendTashilatZamenRequest>();
                if ((requestItem.customer.CustomerType == "1") && (requestItem.customer.LegalId != "0"))
                {
                    throw new MediatorException("LegalId is invalid", 1038);
                }

                var sendingXml =
                $@"<?xml version=""1.0"" encoding=""utf-8""?>
                    <soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:tem=""http://tempuri.org/"" xmlns:sam=""http://schemas.datacontract.org/2004/07/Samat.Base.DataContract"">
                        <soapenv:Header/>
                        <soapenv:Body>
                            <tem:SendTashilatZamen>
                                <tem:bankCode>{requestItem.bankCode}</tem:bankCode>
                                <tem:shobeCode>{requestItem.shobeCode}</tem:shobeCode>
                                <tem:requestNum>{requestItem.requestNum}</tem:requestNum>
                                <tem:zmntPrcnt>{requestItem.zmntPrcnt}</tem:zmntPrcnt>
                                <tem:customer>
                                    <sam:CustomerType>{requestItem.customer.CustomerType}</sam:CustomerType>
                                    <sam:LegalId>{requestItem.customer.LegalId}</sam:LegalId>
                                    <sam:NationalCd>{requestItem.customer.NationalCd}</sam:NationalCd>
                                    <sam:Sex>{requestItem.customer.Sex}</sam:Sex>
                                    <sam:ShahabCd>{requestItem.customer.ShahabCd}</sam:ShahabCd>
                                </tem:customer>
                            </tem:SendTashilatZamen>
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
                result = response.Body.SendTashilatZamenResponse.SendTashilatZamenResult;
            }
            else
            if (!response.Body.SendTashilatZamenResponse.SendTashilatZamenResult.HasError.ToSafeBool())
            {
                result = new
                {
                    EndPointResponse = response.Body.SendTashilatZamenResponse.SendTashilatZamenResult,
                    IsSuccess = true,
                    Message = (await requestManager.GetResultMessageByRsCode(1)).FaMessage,
                    RsCode = 1,
                    ResultData = response.Body.SendTashilatZamenResponse.SendTashilatZamenResult.ReturnValue,
                };
            }
            else
            {
                var resultMessage = await requestManager.GetThirdPartyResultMessages("Samat", response.Body.SendTashilatZamenResponse.SendTashilatZamenResult.Errors.Error[0].ErrorCd);
                result = new
                {
                    EndPointResponse = response.Body.SendTashilatZamenResponse.SendTashilatZamenResult,
                    IsSuccess = false,
                    Message = resultMessage.FaMessage,
                    RsCode = resultMessage.RsCode,
                    ResultData = response.Body.SendTashilatZamenResponse.SendTashilatZamenResult.ReturnValue
                };
            }

            dispatcherMessage.EndPointResponse = result.ToJson();
            dispatcherMessage.ContentType = "application/json";
        }
    }
}
