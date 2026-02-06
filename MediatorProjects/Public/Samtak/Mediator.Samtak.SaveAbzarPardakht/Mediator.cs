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


namespace Mediator.Samtak.SaveAbzarPardakht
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
                                        <web:saveAbzarPardakht>
                                            <arg0>
                                                <abzarPardakhtTypeCode>{requestItem.AbzarPardakht.abzarPardakhtTypeCode}</abzarPardakhtTypeCode>
                                                <bankShobehCode>{requestItem.AbzarPardakht.bankShobehCode}</bankShobehCode>
                                                <bedounPardakhtOrSanad>{requestItem.AbzarPardakht.bedounPardakhtOrSanad}</bedounPardakhtOrSanad>
                                                <bedounTaahod>{requestItem.AbzarPardakht.bedounTaahod}</bedounTaahod>
                                                <hadeaghalAsnad>{requestItem.AbzarPardakht.hadeaghalAsnad}</hadeaghalAsnad>
                                                <havalehGheyreBanki>{requestItem.AbzarPardakht.havalehGheyreBanki}</havalehGheyreBanki>
                                                <mablaghArzi>{requestItem.AbzarPardakht.mablaghArzi}</mablaghArzi>
                                                {nahveyePardakhtList} 
                                                {pardakhtList}
                                                {samtakSwiftKargozarList}
                                                {sanadList}
                                                <shenasehParvandeh>{requestItem.AbzarPardakht.shenasehParvandeh}</shenasehParvandeh>
                                                <shomarehAbzar>{requestItem.AbzarPardakht.shomarehAbzar}</shomarehAbzar>
                                                <shomarehSabtSefaresh>{requestItem.AbzarPardakht.shomarehSabtSefaresh}</shomarehSabtSefaresh>
                                                <tarikhGoshayesh>{requestItem.AbzarPardakht.tarikhGoshayesh}</tarikhGoshayesh>
                                                <tarikhSarresid>{requestItem.AbzarPardakht.tarikhSarresid}</tarikhSarresid>
                                                <vaziyatAbzarCode>{requestItem.AbzarPardakht.vaziyatAbzarCode}</vaziyatAbzarCode>
                                            </arg0>
                                            <arg1>{userName}</arg1>
                                            <arg2>{password}</arg2>
                                         </web:saveAbzarPardakht>
                                    </soapenv:Body>
                                </soapenv:Envelope>";

                dispatcherMessage.SecondaryBodyBytes = Encoding.UTF8.GetBytes(sendingXml);
                dispatcherMessage.ContentType = "text/xml; charset=utf-8";
            });
        }

        private static string FillSanadList(Request requestItem)
        {
            string sanadList = string.Empty;
            foreach (var item in requestItem.AbzarPardakht.sanadList)
            {
                sanadList +=
                $@"
                        <sanadList>
                            <bankShobehCode>{item.bankShobehCode}</bankShobehCode>
                            <mablaghBazrasi>{item.mablaghBazrasi}</mablaghBazrasi>
                            <mablaghFOB>{item.mablaghFOB}</mablaghFOB>
                            <mablaghHaml>{item.mablaghHaml}</mablaghHaml>
                            <mablaghSayer>{item.mablaghSayer}</mablaghSayer>
                            <mablaghTakhfif>{item.mablaghTakhfif}</mablaghTakhfif>
                            <mablaghTashilat>{item.mablaghTashilat}</mablaghTashilat>
                            <meghdarVaznSum>{item.meghdarVaznSum}</meghdarVaznSum>
                            <shomarehAbzar>{item.shomarehAbzar}</shomarehAbzar>
                            <shomarehRadif>{item.shomarehRadif}</shomarehRadif>
                            <tarikhBarnameh>{item.tarikhBarnameh}</tarikhBarnameh>
                            <tarikhMoameleh>{item.tarikhMoameleh}</tarikhMoameleh>
                            <tarikhSarresidPardakht>{item.tarikhSarresidPardakht}</tarikhSarresidPardakht>
                            <vaznKhalesSum>{item.vaznKhalesSum}</vaznKhalesSum>
                            <vaznNaKhalesSum>{item.vaznNaKhalesSum}</vaznNaKhalesSum>
                            <vosouli>{item.vosouli}</vosouli>
                        </sanadList>
                      ";
            }
            //<sanadList>
            //    <bankShobehCode>{requestItem.AbzarPardakht.sanadList.bankShobehCode}</bankShobehCode>
            //    <mablaghBazrasi>{requestItem.AbzarPardakht.sanadList.mablaghBazrasi}</mablaghBazrasi>
            //    <mablaghFOB>{requestItem.AbzarPardakht.sanadList.mablaghFOB}</mablaghFOB>
            //    <mablaghHaml>{requestItem.AbzarPardakht.sanadList.mablaghHaml}</mablaghHaml>
            //    <mablaghSayer></mablaghSayer>
            //    <mablaghTakhfif>{requestItem.AbzarPardakht.sanadList.mablaghTakhfif}</mablaghTakhfif>
            //    <mablaghTashilat>{requestItem.AbzarPardakht.sanadList.mablaghTashilat}</mablaghTashilat>
            //    <meghdarVaznSum>{requestItem.AbzarPardakht.sanadList.meghdarVaznSum}</meghdarVaznSum>
            //    <shomarehAbzar>{requestItem.AbzarPardakht.sanadList.shomarehAbzar}</shomarehAbzar>
            //    <shomarehRadif>{requestItem.AbzarPardakht.sanadList.shomarehRadif}</shomarehRadif>
            //    <tarikhBarnameh>{requestItem.AbzarPardakht.sanadList.tarikhBarnameh}</tarikhBarnameh>
            //    <tarikhMoameleh>{requestItem.AbzarPardakht.sanadList.tarikhMoameleh}</tarikhMoameleh>
            //    <tarikhSarresidPardakht>{requestItem.AbzarPardakht.sanadList.tarikhSarresidPardakht}</tarikhSarresidPardakht>
            //    <vaznKhalesSum>{requestItem.AbzarPardakht.sanadList.vaznKhalesSum}</vaznKhalesSum>
            //    <vaznNaKhalesSum>{requestItem.AbzarPardakht.sanadList.vaznNaKhalesSum}</vaznNaKhalesSum>
            //    <vosouli>{requestItem.AbzarPardakht.sanadList.vosouli}</vosouli>
            //</sanadList>
            return sanadList;
        }

        private string FillSamtakSwiftKargozarList(Request requestItem)
        {
            var samtakSwiftKargozarList = string.Empty;
            foreach (var item in requestItem.AbzarPardakht.samtakSwiftKargozarList)
            {
                samtakSwiftKargozarList +=
                $@"
                     <samtakSwiftKargozarList>
                         <kargozarTypeCode>{item.kargozarTypeCode}</kargozarTypeCode>
                         <swiftCode>{item.swiftCode}</swiftCode>
                     </samtakSwiftKargozarList>
                 ";

                //<samtakSwiftKargozarList>
                //     <kargozarTypeCode>{requestItem.AbzarPardakht.samtakSwiftKargozarList.kargozarTypeCode}</kargozarTypeCode>
                //     <swiftCode>{requestItem.AbzarPardakht.samtakSwiftKargozarList.swiftCode}</swiftCode>
                // </samtakSwiftKargozarList>

            }
            return samtakSwiftKargozarList;
        }

        private static string FillNahveyePardakhtList(Request requestItem)
        {
            var nahveyePardakhtList = string.Empty;
            foreach (var item in requestItem.AbzarPardakht.nahveyePardakhtList)
            {
                nahveyePardakhtList +=
                $@"
                            <nahveyePardakhtList>
                                <mablagh>{item.mablagh}</mablagh>
                                <mahalTaminArz>{item.mahalTaminArz}</mahalTaminArz>
                                <modatBeMah>{item.modatBeMah}</modatBeMah>
                                <pardakhtTypeCode>{item.pardakhtTypeCode}</pardakhtTypeCode>
                            </nahveyePardakhtList>
                    ";
            }

            //<nahveyePardakhtList>
            //    <mablagh>{requestItem.AbzarPardakht.nahveyePardakhtList.mablagh}</mablagh>
            //    <mahalTaminArz>{requestItem.AbzarPardakht.nahveyePardakhtList.mahalTaminArz}</mahalTaminArz>
            //    <modatBeMah>{requestItem.AbzarPardakht.nahveyePardakhtList.modatBeMah}</modatBeMah>
            //    <pardakhtTypeCode>{requestItem.AbzarPardakht.nahveyePardakhtList.pardakhtTypeCode}</pardakhtTypeCode>
            //</nahveyePardakhtList>
            return nahveyePardakhtList;
        }

        private static string FillPardakhList(Request requestItem)
        {
            var pardakhtList = string.Empty;
            foreach (var item in requestItem.AbzarPardakht.pardakhtList)
            {
                pardakhtList +=
                $@"
                        <pardakhtList>
                                <arzCode>{item.arzCode}</arzCode>
                                <bankShobehCode>{item.bankShobehCode}</bankShobehCode>
                                <mablagh>{item.mablagh}</mablagh>
                                <mablaghMoadelBeArzSabtSefaresh>{item.mablaghMoadelBeArzSabtSefaresh}</mablaghMoadelBeArzSabtSefaresh>
                                <mahalTaminArz>{item.mahalTaminArz}</mahalTaminArz>
                                <onvanPardakhtCode>{item.onvanPardakhtCode}</onvanPardakhtCode>
                                <shomarehAbzar>{item.shomarehAbzar}</shomarehAbzar>
                                <shomarehRadif>{item.shomarehRadif}</shomarehRadif>
                                <shomarehRadifSanad>{item.shomarehRadifSanad}</shomarehRadifSanad>
                                <shomarehSanadITRS>{item.shomarehSanadITRS}</shomarehSanadITRS>
                                <tarikhPardakht>{item.tarikhPardakht}</tarikhPardakht>
                            </pardakhtList>
                      ";
            }
            //< pardakhtList >
            //        <arzCode>{requestItem.AbzarPardakht.pardakhtList.arzCode}</arzCode>
            //        <bankShobehCode>{requestItem.AbzarPardakht.pardakhtList.bankShobehCode}</bankShobehCode>
            //        <mablagh>{requestItem.AbzarPardakht.pardakhtList.mablagh}</mablagh>
            //        <mablaghMoadelBeArzSabtSefaresh>{requestItem.AbzarPardakht.pardakhtList.mablaghMoadelBeArzSabtSefaresh}</mablaghMoadelBeArzSabtSefaresh>
            //        <mahalTaminArz>{requestItem.AbzarPardakht.pardakhtList.mahalTaminArz}</mahalTaminArz>
            //        <onvanPardakhtCode>{requestItem.AbzarPardakht.pardakhtList.onvanPardakhtCode}</onvanPardakhtCode>
            //        <shomarehAbzar>{requestItem.AbzarPardakht.pardakhtList.shomarehAbzar}</shomarehAbzar>
            //        <shomarehRadif>{requestItem.AbzarPardakht.pardakhtList.shomarehRadif}</shomarehRadif>
            //        <shomarehRadifSanad>{requestItem.AbzarPardakht.pardakhtList.shomarehRadifSanad}</shomarehRadifSanad>
            //        <shomarehSanadITRS>{requestItem.AbzarPardakht.pardakhtList.shomarehSanadITRS}</shomarehSanadITRS>
            //        <tarikhPardakht>{requestItem.AbzarPardakht.pardakhtList.tarikhPardakht}</tarikhPardakht>
            //    </pardakhtList>
            return pardakhtList;
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var result = await dispatcherMessage.EndPointResponse.XmlDeserialize<Envelope>();
            if (result.Body.SaveAbzarPardakhtResponse != null)
                dispatcherMessage.EndPointResponse = result.Body.SaveAbzarPardakhtResponse?.Return.ToSafeJson();
            else
                dispatcherMessage.EndPointResponse = result.Body.Fault?.FaultString.ToSafeJson();


        }

    }
}
