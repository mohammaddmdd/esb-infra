using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Serialization;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;


namespace Mediator.Samtak.DeletePardakht
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var mediatorOptions = await requestManager.GetMediatorServiceOptions();
            var userName = mediatorOptions["SamtakUsername"];
            var password = mediatorOptions["SamtakPassword"];

            await Task.Run(() =>
            {
                string requestContents = Encoding.UTF8.GetString(dispatcherMessage.BodyBytes);
                var requestItem = requestContents.JsonDeserialize<Request>();

                if (string.IsNullOrEmpty(userName) || string.IsNullOrEmpty(password))
                {
                    throw new MediatorException("Input data is wrong", 1038);
                }

                var sendingXml =
                $@"<soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:web=""http://webservice/"">
                                           <soapenv:Header/>
                                           <soapenv:Body>
                                              <web:deletePardakht>
                                                 <arg0>{requestItem.BankShobehCode}</arg0>
                                                 <arg1>{requestItem.ShomarehAbzar}</arg1>
                                                 <arg2>{requestItem.ShomarehRadifSanad}</arg2>
                                                 <arg3>{userName}</arg3>
                                                 <arg4>{password}</arg4>
                                              </web:deletePardakht>
                                           </soapenv:Body>
                                        </soapenv:Envelope>";

                dispatcherMessage.SecondaryBodyBytes = Encoding.UTF8.GetBytes(sendingXml);
                dispatcherMessage.ContentType = "text/xml; charset=utf-8";
            });
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            //First
            var result = await dispatcherMessage.EndPointResponse.XmlDeserialize<Envelope>();
            if (result.Body.DeletePardakhtResponse != null)
                dispatcherMessage.EndPointResponse = result.Body.DeletePardakhtResponse?.Return.ToSafeJson();
            else
                dispatcherMessage.EndPointResponse = result.Body.Fault?.FaultString.ToSafeJson();

            //Second
            //Message message;
            //object resultData = null;

            //XmlDocument xmlDoc = new XmlDocument();
            //xmlDoc.LoadXml(dispatcherMessage.EndPointResponse);
            //var returnElement = xmlDoc.GetElementsByTagName("return");
            //var faultElement = xmlDoc.GetElementsByTagName("faultstring");

            //if (faultElement.Count > 0)
            //{
            //    message = await requestManager.GetResultMessageByRsCode(0);//(815);
            //    resultData = faultElement.Item(0).InnerText;
            //}
            //else
            //{
            //    if (returnElement.Count > 0)
            //        resultData = JsonConvert.SerializeObject(returnElement.Item(0));
            //    message = await requestManager.GetResultMessageByRsCode(1);

            //}

            //var resultMessage = new
            //{
            //    RsCode = message.RsCode,
            //    IsSuccess = message.RsCode == 1,
            //    Message = message.FaMessage,
            //    ResultData = resultData
            //}.ToJson();
            //dispatcherMessage.EndPointResponse = resultMessage;


            //Third
            //XmlSerializer serializer = new XmlSerializer(typeof(OperationResult));
            //OperationResult response;
            //using (TextReader reader = new StringReader(dispatcherMessage.EndPointResponse))
            //{
            //    response = (OperationResult)serializer.Deserialize(reader);
            //}

            //var errorResult = response.ErrorList.FirstOrDefault();
            //var result = new
            //{
            //    RsCode = errorResult.Code,
            //    IsSuccess = errorResult.Code == "1",
            //    Message = errorResult.Dsc,
            //    ResultData = response,
            //};

        }

    }

}

