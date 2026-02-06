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


namespace Mediator.Samtak.EditPardakhtHavaleh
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
                                  <web:editPardakhtHavaleh>
                                     <arg0>
                                        <arzCode>{requestItem.Pardakht.arzCode}</arzCode>
                                        <bankShobehCode>{requestItem.Pardakht.bankShobehCode}</bankShobehCode>
                                        <mablagh>{requestItem.Pardakht.mablagh}</mablagh>
                                        <mablaghMoadelBeArzSabtSefaresh>{requestItem.Pardakht.mablaghMoadelBeArzSabtSefaresh}</mablaghMoadelBeArzSabtSefaresh>
                                        <mahalTaminArz>{requestItem.Pardakht.mahalTaminArz}</mahalTaminArz>
                                        <onvanPardakhtCode>{requestItem.Pardakht.onvanPardakhtCode}</onvanPardakhtCode>
                                        <shomarehAbzar>{requestItem.Pardakht.shomarehAbzar}</shomarehAbzar>
                                        <shomarehRadif>{requestItem.Pardakht.shomarehRadif}</shomarehRadif>
                                        <shomarehRadifSanad>{requestItem.Pardakht.shomarehRadifSanad}</shomarehRadifSanad>
                                        <shomarehSanadITRS>{requestItem.Pardakht.shomarehSanadITRS}</shomarehSanadITRS>
                                        <tarikhPardakht>{requestItem.Pardakht.tarikhPardakht}</tarikhPardakht>
                                     </arg0>
                                      {nahveyePardakhtList}
                                     <arg2>{userName}</arg2>
                                     <arg3>{password}</arg3>
                                  </web:editPardakhtHavaleh>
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
                            <arg1>
                                <mablagh>{item.mablagh}</mablagh>
                                <mahalTaminArz>{item.mahalTaminArz}</mahalTaminArz>
                                <modatBeMah>{item.modatBeMah}</modatBeMah>
                                <pardakhtTypeCode>{item.pardakhtTypeCode}</pardakhtTypeCode>
                            </arg1>
                    ";
            }

            return nahveyePardakhtList;
        }


        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var result = await dispatcherMessage.EndPointResponse.XmlDeserialize<Envelope>();
            if (result.Body.EditPardakhtHavalehResponse != null)
                dispatcherMessage.EndPointResponse = result.Body.EditPardakhtHavalehResponse?.Return.ToSafeJson();
            else
                dispatcherMessage.EndPointResponse = result.Body.Fault?.FaultString.ToSafeJson();
        }

    }
}
