using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Serialization;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;


namespace Mediator.Samtak.GetAbzarPardakhtByShomarehSabtSefaresh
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
                                              <web:getAbzarPardakhtByShomarehSabtSefaresh>
                                                 <arg0>{requestItem.ShomarehSabtSefaresh}</arg0>
                                                 <arg1>{userName}</arg1>
                                                 <arg2>{password}</arg2>
                                              </web:getAbzarPardakhtByShomarehSabtSefaresh>
                                           </soapenv:Body>
                                        </soapenv:Envelope>";

                dispatcherMessage.SecondaryBodyBytes = Encoding.UTF8.GetBytes(sendingXml);
                dispatcherMessage.ContentType = "text/xml; charset=utf-8";
                dispatcherMessage.EndPointModel.MethodName = "";
            });
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var result = await dispatcherMessage.EndPointResponse.XmlDeserialize<Envelope>();
            if (result.Body.GetAbzarPardakhtByShomarehSabtSefareshResponse != null)
                dispatcherMessage.EndPointResponse = result.Body.GetAbzarPardakhtByShomarehSabtSefareshResponse?.Return.ToSafeJson();
            else
                dispatcherMessage.EndPointResponse = result.Body.Fault?.FaultString.ToSafeJson();
        }

    }
}
