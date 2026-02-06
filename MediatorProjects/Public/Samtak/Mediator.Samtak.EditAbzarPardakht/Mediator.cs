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


namespace Mediator.Samtak.EditAbzarPardakht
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
                string pardakhtList = FillPardakhList(requestItem);
                string samtakSwiftKargozarList = FillSamtakSwiftKargozarList(requestItem);
                string sanadList = FillSanadList(requestItem);

                var sendingXml =
                $@"<soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:web=""http://webservice/"">
                            <soapenv:Header/>
                            <soapenv:Body>
                                <web:editAbzarPardakht>
                                    <arg0>
                                    <abzarPardakhtTypeCode>{requestItem.AbzarPardakht.AbzarPardakhtTypeCode}</abzarPardakhtTypeCode>
                                    <bankShobehCode>{requestItem.AbzarPardakht.BankShobehCode}</bankShobehCode>
                                    <bedounPardakhtOrSanad>{requestItem.AbzarPardakht.BedounPardakhtOrSanad}</bedounPardakhtOrSanad>
                                    <bedounTaahod>{requestItem.AbzarPardakht.BedounTaahod}</bedounTaahod>
                                    <hadeaghalAsnad>{requestItem.AbzarPardakht.HadeaghalAsnad}</hadeaghalAsnad>
                                    <havalehGheyreBanki>{requestItem.AbzarPardakht.HavalehGheyreBanki}</havalehGheyreBanki>
                                    <mablaghArzi>{requestItem.AbzarPardakht.MablaghArzi}</mablaghArzi>
                                    {nahveyePardakhtList} 
                                    {pardakhtList}
                                    {samtakSwiftKargozarList}
                                    {sanadList}
                                    <shenasehParvandeh>{requestItem.AbzarPardakht.ShenasehParvandeh}</shenasehParvandeh>
                                    <shomarehAbzar>{requestItem.AbzarPardakht.ShomarehAbzar}</shomarehAbzar>
                                    <shomarehSabtSefaresh>{requestItem.AbzarPardakht.ShomarehSabtSefaresh}</shomarehSabtSefaresh>
                                    <tarikhGoshayesh>{requestItem.AbzarPardakht.TarikhGoshayesh}</tarikhGoshayesh>
                                    <tarikhSarresid>{requestItem.AbzarPardakht.TarikhSarresid}</tarikhSarresid>
                                    <vaziyatAbzarCode>{requestItem.AbzarPardakht.VaziyatAbzarCode}</vaziyatAbzarCode>
                                    </arg0>
                                    <arg1>{userName}</arg1>
                                    <arg2>{password}</arg2>
                                </web:editAbzarPardakht>
                            </soapenv:Body>
                        </soapenv:Envelope>";

                dispatcherMessage.SecondaryBodyBytes = Encoding.UTF8.GetBytes(sendingXml);
                dispatcherMessage.ContentType = "text/xml; charset=utf-8";
            });
        }

        private static string FillSanadList(Request requestItem)
        {
            string sanadList = string.Empty;
            foreach (var item in requestItem.AbzarPardakht.SanadList)
            {
                sanadList +=
                $@"
                        <sanadList>
                            <bankShobehCode>{item.BankShobehCode}</bankShobehCode>
                            <mablaghBazrasi>{item.MablaghBazrasi}</mablaghBazrasi>
                            <mablaghFOB>{item.MablaghFOB}</mablaghFOB>
                            <mablaghHaml>{item.MablaghHaml}</mablaghHaml>
                            <mablaghSayer>>{item.MablaghSayer}</mablaghSayer>
                            <mablaghTakhfif>{item.MablaghTakhfif}</mablaghTakhfif>
                            <mablaghTashilat>{item.MablaghTashilat}</mablaghTashilat>
                            <meghdarVaznSum>{item.MeghdarVaznSum}</meghdarVaznSum>
                            <shomarehAbzar>{item.ShomarehAbzar}</shomarehAbzar>
                            <shomarehRadif>{item.ShomarehRadif}</shomarehRadif>
                            <tarikhBarnameh>{item.TarikhBarnameh}</tarikhBarnameh>
                            <tarikhMoameleh>{item.TarikhMoameleh}</tarikhMoameleh>
                            <tarikhSarresidPardakht>{item.TarikhSarresidPardakht}</tarikhSarresidPardakht>
                            <vaznKhalesSum>{item.VaznKhalesSum}</vaznKhalesSum>
                            <vaznNaKhalesSum>{item.VaznNaKhalesSum}</vaznNaKhalesSum>
                            <vosouli>{item.Vosouli}</vosouli>
                        </sanadList>
                      ";
            }
            return sanadList;
        }

        private string FillSamtakSwiftKargozarList(Request requestItem)
        {
            var samtakSwiftKargozarList = string.Empty;
            foreach (var item in requestItem.AbzarPardakht.SamtakSwiftKargozarList)
            {
                samtakSwiftKargozarList +=
                $@"
                     <samtakSwiftKargozarList>
                         <kargozarTypeCode>{item.KargozarTypeCode}</kargozarTypeCode>
                         <swiftCode>{item.SwiftCode}</swiftCode>
                     </samtakSwiftKargozarList>
                 ";

            }
            return samtakSwiftKargozarList;
        }

        private static string FillNahveyePardakhtList(Request requestItem)
        {
            var nahveyePardakhtList = string.Empty;
            foreach (var item in requestItem.AbzarPardakht.NahveyePardakhtList)
            {
                nahveyePardakhtList +=
                $@"
                            <nahveyePardakhtList>
                                <mablagh>{item.Mablagh}</mablagh>
                                <mahalTaminArz>{item.MahalTaminArz}</mahalTaminArz>
                                <modatBeMah>{item.ModatBeMah}</modatBeMah>
                                <pardakhtTypeCode>{item.PardakhtTypeCode}</pardakhtTypeCode>
                            </nahveyePardakhtList>
                    ";
            }

            return nahveyePardakhtList;
        }

        private static string FillPardakhList(Request requestItem)
        {
            var pardakhtList = string.Empty;
            foreach (var item in requestItem.AbzarPardakht.PardakhtList)
            {
                pardakhtList +=
                $@"
                        <pardakhtList>
                                <arzCode>{item.ArzCode}</arzCode>
                                <bankShobehCode>{item.BankShobehCode}</bankShobehCode>
                                <mablagh>{item.Mablagh}</mablagh>
                                <mablaghMoadelBeArzSabtSefaresh>{item.MablaghMoadelBeArzSabtSefaresh}</mablaghMoadelBeArzSabtSefaresh>
                                <mahalTaminArz>{item.MahalTaminArz}</mahalTaminArz>
                                <onvanPardakhtCode>{item.OnvanPardakhtCode}</onvanPardakhtCode>
                                <shomarehAbzar>{item.ShomarehAbzar}</shomarehAbzar>
                                <shomarehRadif>{item.ShomarehRadif}</shomarehRadif>
                                <shomarehRadifSanad>{item.ShomarehRadifSanad}</shomarehRadifSanad>
                                <shomarehSanadITRS>{item.ShomarehSanadITRS}</shomarehSanadITRS>
                                <tarikhPardakht>{item.TarikhPardakht}</tarikhPardakht>
                            </pardakhtList>
                      ";
            }
            return pardakhtList;
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var result = await dispatcherMessage.EndPointResponse.XmlDeserialize<Envelope>();
            if (result.Body.EditAbzarPardakhtResponse != null)
                dispatcherMessage.EndPointResponse = result.Body.EditAbzarPardakhtResponse?.Return.ToSafeJson();
            else
                dispatcherMessage.EndPointResponse = result.Body.Fault?.FaultString.ToSafeJson();
        }

    }
}
