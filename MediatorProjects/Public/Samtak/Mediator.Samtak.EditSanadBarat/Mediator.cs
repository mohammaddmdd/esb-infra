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


namespace Mediator.Samtak.EditSanadBarat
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
                          <web:editSanadBarat>
                             <arg0>
                                <bankShobehCode>{requestItem.Sanad.bankShobehCode}</bankShobehCode>
                                <mablaghBazrasi>{requestItem.Sanad.mablaghBazrasi}</mablaghBazrasi>
                                <mablaghFOB>{requestItem.Sanad.mablaghFOB}</mablaghFOB>
                                <mablaghHaml>{requestItem.Sanad.mablaghHaml}</mablaghHaml>
                                <mablaghSayer>{requestItem.Sanad.mablaghSayer}</mablaghSayer>
                                <mablaghTakhfif>{requestItem.Sanad.mablaghTakhfif}</mablaghTakhfif>
                                <mablaghTashilat>{requestItem.Sanad.mablaghTashilat}</mablaghTashilat>
                                <meghdarVaznSum>{requestItem.Sanad.meghdarVaznSum}</meghdarVaznSum>
                                <shomarehAbzar>{requestItem.Sanad.shomarehAbzar}</shomarehAbzar>
                                <shomarehRadif>{requestItem.Sanad.shomarehRadif}</shomarehRadif>
                                <tarikhBarnameh>{requestItem.Sanad.tarikhBarnameh}</tarikhBarnameh>
                                <tarikhMoameleh>{requestItem.Sanad.tarikhMoameleh}</tarikhMoameleh>
                                <tarikhSarresidPardakht>{requestItem.Sanad.tarikhSarresidPardakht}</tarikhSarresidPardakht>
                                <vaznKhalesSum>{requestItem.Sanad.vaznKhalesSum}</vaznKhalesSum>
                                <vaznNaKhalesSum>{requestItem.Sanad.vaznNaKhalesSum}</vaznNaKhalesSum>
                                <vosouli>{requestItem.Sanad.vosouli}</vosouli>
                             </arg0>
                             {nahveyePardakhtList}   
                             <arg2>{userName}</arg2>
                             <arg3>{password}</arg3>
                          </web:editSanadBarat>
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
            if (result.Body.EditSanadBaratResponse != null)
                dispatcherMessage.EndPointResponse = result.Body.EditSanadBaratResponse?.Return.ToSafeJson();
            else
                dispatcherMessage.EndPointResponse = result.Body.Fault?.FaultString.ToSafeJson();

        }
    }
}