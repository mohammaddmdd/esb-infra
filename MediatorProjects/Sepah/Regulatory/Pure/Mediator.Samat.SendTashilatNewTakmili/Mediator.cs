using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.Samat.SendTashilatNewTakmili
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            await Task.Run(() =>
            {
                string requestContents = Encoding.ASCII.GetString(dispatcherMessage.BodyBytes);
                var requestItem = requestContents.JsonDeserialize<SendTashilatNewTakmiliRequest>();
                //if (requestItem == null || string.IsNullOrWhiteSpace(requestItem.bankCode) ||
                //    string.IsNullOrWhiteSpace(requestItem.shobeCode))
                //    throw new MediatorException("input data is wrong", 1038);

                var sendingXml =
                $@"<?xml version=""1.0"" encoding=""utf-8""?>
                   <soapenv:Envelope 
                        xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/""
                        xmlns:tem=""http://tempuri.org/""
                        xmlns:sam=""http://schemas.datacontract.org/2004/07/Samat.Base.DataContract"">
                   <soapenv:Header/>
                   <soapenv:Body>
                      <tem:SendTashilatNewTakmili>
                         <tem:tashilatNewTakmili>
                            <sam:BankPrcnt>{requestItem.tashilatNewTakmili.BankPrcnt}</sam:BankPrcnt>
                            <sam:BoodjeBand>{requestItem.tashilatNewTakmili.BoodjeBand}</sam:BoodjeBand>
                            <sam:BoodjeTbsr>{requestItem.tashilatNewTakmili.BoodjeTbsr}</sam:BoodjeTbsr>
                            <sam:BoodjeYear>{requestItem.tashilatNewTakmili.BoodjeYear}</sam:BoodjeYear>
                            <sam:ConsumeLocCd>{requestItem.tashilatNewTakmili.ConsumeLocCd}</sam:ConsumeLocCd>
                            <sam:EconomicDtl>{requestItem.tashilatNewTakmili.EconomicDtl}</sam:EconomicDtl>
                            <sam:EconomicPrt>{requestItem.tashilatNewTakmili.EconomicPrt}</sam:EconomicPrt>
                            <sam:OwnerType>{requestItem.tashilatNewTakmili.OwnerType}</sam:OwnerType>
                            <sam:PersonCount>{requestItem.tashilatNewTakmili.PersonCount}</sam:PersonCount>
                            <sam:ProgramMade>{requestItem.tashilatNewTakmili.ProgramMade}</sam:ProgramMade>
                            <sam:ProgramNo>{requestItem.tashilatNewTakmili.ProgramNo}</sam:ProgramNo>
                            <sam:QestCount>{requestItem.tashilatNewTakmili.QestCount}</sam:QestCount>
                            <sam:ReceiveGole>{requestItem.tashilatNewTakmili.ReceiveGole}</sam:ReceiveGole>
                            <sam:RequestNum>{requestItem.tashilatNewTakmili.RequestNum}</sam:RequestNum>
                            <sam:TafkikTas>{requestItem.tashilatNewTakmili.TafkikTas}</sam:TafkikTas>
                            <sam:TarhType>{requestItem.tashilatNewTakmili.TarhType}</sam:TarhType>
                            <sam:TasResource>{requestItem.tashilatNewTakmili.TasResource}</sam:TasResource>
                            <sam:UseType>{requestItem.tashilatNewTakmili.UseType}</sam:UseType>
                         </tem:tashilatNewTakmili>
                      </tem:SendTashilatNewTakmili>
                    </soapenv:Body>
                    </soapenv:Envelope>";

                dispatcherMessage.SecondaryBodyBytes = Encoding.UTF8.GetBytes(sendingXml);
                dispatcherMessage.ContentType = "text/xml; charset=utf-8";

                var authHeader = "Basic YnBpXzM0OTI6RFlVQS0zMDU3";
                if (dispatcherMessage.RequestHeaders.Any(a => a.Key == "Authorization"))
                    dispatcherMessage.RequestHeaders["Authorization"] = new string[] { authHeader };
                else
                    dispatcherMessage.RequestHeaders.Add("Authorization", new string[] { authHeader });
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
                result = response.Body.SendTashilatNewTakmiliResponse.SendTashilatNewTakmiliResult;
            }
            else
            if (!response.Body.SendTashilatNewTakmiliResponse.SendTashilatNewTakmiliResult.HasError.ToSafeBool())
            {
                result = new
                {
                    EndPointResponse = response.Body.SendTashilatNewTakmiliResponse.SendTashilatNewTakmiliResult,
                    IsSuccess = true,
                    Message = (await requestManager.GetResultMessageByRsCode(1)).FaMessage,
                    RsCode = 1,
                    ResultData = response.Body.SendTashilatNewTakmiliResponse.SendTashilatNewTakmiliResult.ReturnValue,
                };
            }
            else
            {
                var resultMessage = await requestManager.GetThirdPartyResultMessages("Samat", response.Body.SendTashilatNewTakmiliResponse.SendTashilatNewTakmiliResult.Errors.Error[0].ErrorCd);
                result = new
                {
                    EndPointResponse = response.Body.SendTashilatNewTakmiliResponse.SendTashilatNewTakmiliResult,
                    IsSuccess = false,
                    Message = resultMessage.FaMessage,
                    RsCode = resultMessage.RsCode,
                    ResultData = response.Body.SendTashilatNewTakmiliResponse.SendTashilatNewTakmiliResult.ReturnValue
                };
            }

            dispatcherMessage.EndPointResponse = result.ToJson();
            dispatcherMessage.ContentType = "application/json";
        }
    }
}
