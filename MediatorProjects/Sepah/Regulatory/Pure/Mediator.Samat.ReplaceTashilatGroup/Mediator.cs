using System;
using System.Collections.Generic;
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

namespace Mediator.Samat.ReplaceTashilatGroup
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            await Task.Run(() =>
            {
                string requestContents = Encoding.UTF8.GetString(dispatcherMessage.BodyBytes);
                var requestItem = requestContents.JsonDeserialize<ReplaceTashilatGroupRequest>();
                var sendingXml =
                $@"<?xml version=""1.0"" encoding=""utf-8""?>
                    <soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:tem=""http://tempuri.org/"" xmlns:sam=""http://schemas.datacontract.org/2004/07/Samat.Base.DataContract"">
                       <soapenv:Header/>
                       <soapenv:Body>
                          <tem:ReplaceTashilatGroup>
                             <tem:bankCode>{requestItem.bankCode}</tem:bankCode>
                             <tem:shobeCode>{requestItem.shobeCode}</tem:shobeCode>
                             <tem:requestNum>{requestItem.requestNum}</tem:requestNum>
                             <tem:newCustomer>
                                <sam:CustomerType>{requestItem.newCustomer.CustomerType}</sam:CustomerType>
                                <sam:LegalId>{requestItem.newCustomer.LegalId}</sam:LegalId>
                                <sam:NationalCd>{requestItem.newCustomer.NationalCd}</sam:NationalCd>
                                <sam:Sex>{requestItem.newCustomer.Sex}</sam:Sex>
                                <sam:ShahabCd>{requestItem.newCustomer.ShahabCd}</sam:ShahabCd>
                             </tem:newCustomer>
                             <tem:grpType>{requestItem.grpType}</tem:grpType>
                             <tem:dltCstmrType>{requestItem.dltCstmrType}</tem:dltCstmrType>
                             <tem:dltCstmrShenase>{requestItem.dltCstmrShenase}</tem:dltCstmrShenase>
                          </tem:ReplaceTashilatGroup>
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
                result = response.Body.ReplaceTashilatGroupResponse.ReplaceTashilatGroupResult;
            }
            else
            if (!response.Body.ReplaceTashilatGroupResponse.ReplaceTashilatGroupResult.HasError.ToSafeBool())
            {
                result = new
                {
                    EndPointResponse = response.Body.ReplaceTashilatGroupResponse.ReplaceTashilatGroupResult,
                    IsSuccess = true,
                    Message = (await requestManager.GetResultMessageByRsCode(1)).FaMessage,
                    RsCode = 1,
                    ResultData = response.Body.ReplaceTashilatGroupResponse.ReplaceTashilatGroupResult.ReturnValue,
                };
            }
            else
            {
                var resultMessage = await requestManager.GetThirdPartyResultMessages("Samat", response.Body.ReplaceTashilatGroupResponse.ReplaceTashilatGroupResult.Errors.Error[0].ErrorCd);
                result = new
                {
                    EndPointResponse = response.Body.ReplaceTashilatGroupResponse.ReplaceTashilatGroupResult,
                    IsSuccess = false,
                    Message = resultMessage.FaMessage,
                    RsCode = resultMessage.RsCode,
                    ResultData = response.Body.ReplaceTashilatGroupResponse.ReplaceTashilatGroupResult.ReturnValue
                };
            }

            dispatcherMessage.EndPointResponse = result.ToJson();
            dispatcherMessage.ContentType = "application/json";
        }
    }
}
