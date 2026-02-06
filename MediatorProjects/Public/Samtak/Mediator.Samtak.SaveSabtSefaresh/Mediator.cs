using System;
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


namespace Mediator.Samtak.SaveSabtSefaresh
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
                string kalaList = FillKalaList(requestItem);

                var sendingXml =
                $@"<soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:web=""http://webservice/"">
                               <soapenv:Header/>
                               <soapenv:Body>
                                  <web:saveSabtSefaresh>
                                     <arg0>
                                        <arzCode>{requestItem.SabtSefaresh.arzCode}</arzCode>
                                        <bankShobehCode>{requestItem.SabtSefaresh.bankShobehCode}</bankShobehCode>
                                        <codeEghtesadiMotaghazi>{requestItem.SabtSefaresh.codeEghtesadiMotaghazi}</codeEghtesadiMotaghazi>
                                        <codeMelliMotaghazi>{requestItem.SabtSefaresh.codeMelliMotaghazi}</codeMelliMotaghazi>
                                        <faaliatMotaghazi>{requestItem.SabtSefaresh.faaliatMotaghazi}</faaliatMotaghazi>
                                        <gharardadType>{requestItem.SabtSefaresh.gharardadType}</gharardadType>
                                        <gomrokeMaghsad>{requestItem.SabtSefaresh.gomrokeMaghsad}</gomrokeMaghsad>
                                        <hamlBeDafeat>{requestItem.SabtSefaresh.hamlBeDafeat}</hamlBeDafeat>
                                        {kalaList}
                                        <keshvarZinaf>{requestItem.SabtSefaresh.keshvarZinaf}</keshvarZinaf>
                                        <mablaghKolProforma>{requestItem.SabtSefaresh.mablaghKolProforma}</mablaghKolProforma>
                                        <malekiatMotaghazi>{requestItem.SabtSefaresh.malekiatMotaghazi}</malekiatMotaghazi>
                                        <nameForoushandeh>{requestItem.SabtSefaresh.nameForoushandeh}</nameForoushandeh>
                                        <nameMotaghazi>{requestItem.SabtSefaresh.nameMotaghazi}</nameMotaghazi>
                                        <sabtSefareshType>{requestItem.SabtSefaresh.sabtSefareshType}</sabtSefareshType>
                                        <shenasehForoushandeh>{requestItem.SabtSefaresh.shenasehForoushandeh}</shenasehForoushandeh>
                                        <shenasehMelliMotaghazi>{requestItem.SabtSefaresh.shenasehMelliMotaghazi}</shenasehMelliMotaghazi>
                                        <shomarehKartBazarganiMotaghazi>{requestItem.SabtSefaresh.shomarehKartBazarganiMotaghazi}</shomarehKartBazarganiMotaghazi>
                                        <shomarehMobileMotaghazi>{requestItem.SabtSefaresh.shomarehMobileMotaghazi}</shomarehMobileMotaghazi>
                                        <shomarehProforma>{requestItem.SabtSefaresh.shomarehProforma}</shomarehProforma>
                                        <shomarehSabtSefaresh>{requestItem.SabtSefaresh.shomarehSabtSefaresh}</shomarehSabtSefaresh>
                                        <tarigheHaml>{requestItem.SabtSefaresh.tarigheHaml}</tarigheHaml>
                                        <tarikhEnghezaProforma>{requestItem.SabtSefaresh.tarikhEnghezaProforma}</tarikhEnghezaProforma>
                                        <tarikhProforma>{requestItem.SabtSefaresh.tarikhProforma}</tarikhProforma>
                                     </arg0>
                                     <arg1>{userName}</arg1>
                                     <arg2>{password}</arg2>
                                  </web:saveSabtSefaresh>
                               </soapenv:Body>
                            </soapenv:Envelope>";

                dispatcherMessage.SecondaryBodyBytes = Encoding.UTF8.GetBytes(sendingXml);
                dispatcherMessage.ContentType = "text/xml; charset=utf-8";
            });
        }

        private static string FillKalaList(Request requestItem)
        {
            string kalaList = string.Empty;
            foreach (var item in requestItem.SabtSefaresh.kalaList)
            {
                kalaList +=
                $@"
                        <kalaList>
                            <mablaghFOB>{item.mablaghFOB}</mablaghFOB>
                            <shomarehTarefeh>{item.shomarehTarefeh}</shomarehTarefeh>
                            <tedadOrMeghdar>{item.tedadOrMeghdar}</tedadOrMeghdar>
                            <vahedCode>{item.vahedCode}</vahedCode>
                        </kalaList>
                      ";
            }
             return kalaList;
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var result = await dispatcherMessage.EndPointResponse.XmlDeserialize<Envelope>();
            if (result.Body.SaveSabtSefareshResponse != null)
                dispatcherMessage.EndPointResponse = result.Body.SaveSabtSefareshResponse?.Return.ToSafeJson();
            else
                dispatcherMessage.EndPointResponse = result.Body.Fault?.FaultString.ToSafeJson();
        }

    }
}
