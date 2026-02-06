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


namespace Mediator.Samtak.DeleteSanad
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
                string nahveyePardakhtList = FillNahveyePardakhtList(requestItem);

                var sendingXml =
                $@"<soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:web=""http://webservice/"">
                                    <soapenv:Header/>
                                    <soapenv:Body>
                                        <web:deleteSanad>
                                            <arg0>{requestItem.BankShobehCode}</arg0>
                                            <arg1>{requestItem.ShomarehAbzar}</arg1>
                                            <arg2>{requestItem.ShomarehRadifSanad}</arg2>
                                            {nahveyePardakhtList}
                                            <arg4>{userName}</arg4>
                                            <arg5>{password}</arg5>
                                        </web:deleteSanad>
                                    </soapenv:Body>
                                </soapenv:Envelope>";

                dispatcherMessage.SecondaryBodyBytes = Encoding.UTF8.GetBytes(sendingXml);
                dispatcherMessage.ContentType = "text/xml; charset=utf-8";
            });
        }

        private static string FillNahveyePardakhtList(Request requestItem)
        {
            var nahveyePardakhtList = string.Empty;
            foreach (var item in requestItem.NahveyePardakhtList)
            {
                nahveyePardakhtList +=
                $@"
                            <arg3>
                                <mablagh>{item.Mablagh}</mablagh>
                                <mahalTaminArz>{item.MahalTaminArz}</mahalTaminArz>
                                <modatBeMah>{item.ModatBeMah}</modatBeMah>
                                <pardakhtTypeCode>{item.PardakhtTypeCode}</pardakhtTypeCode>
                            </arg3>
                    ";
            }

            return nahveyePardakhtList;
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            //XmlDocument xmlDoc = new XmlDocument();
            //xmlDoc.LoadXml(dispatcherMessage.EndPointResponse);
            //dispatcherMessage.EndPointResponse = xmlDoc.ToJson();

            var result = await dispatcherMessage.EndPointResponse.XmlDeserialize<Envelope>();
            if (result.Body.DeleteSanadResponse != null)
                dispatcherMessage.EndPointResponse = result.Body.DeleteSanadResponse?.Return.ToSafeJson();
            else
                dispatcherMessage.EndPointResponse = result.Body.Fault?.FaultString.ToSafeJson();

        }

    }
}
