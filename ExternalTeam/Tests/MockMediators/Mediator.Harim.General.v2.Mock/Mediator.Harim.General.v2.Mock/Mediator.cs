using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Xml.Linq;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Enums;

namespace Mediator.Harim.General.v2.Mock
{

    public class Mediator : IMediator
    {
        public enum MethodType
        {
            Acquiry,
            Issuary,
            Tosan
        }
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var mediatorOptions = await requestManager.GetMediatorServiceOptions();
               
                var cmsUrl = mediatorOptions["CmsUrl"];
                var podCmsUrl = mediatorOptions["PodCmsUrl"];
                var bankName = mediatorOptions["BankName"];
                var firstBin = mediatorOptions["FirstBin"];
                var secondBin = mediatorOptions["SecondBin"];
                var cmsHttpUsername = mediatorOptions["CMSHttpUsername"];
                var cmsHttpPassword = mediatorOptions["CMSHttpPassword"];
                var taavonTosanBin = mediatorOptions["TaavonTosanBin"];
               
                var request = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<HarimInputData>();
               
                if ((request.CardNumber.StartsWith(firstBin) || request.CardNumber.StartsWith(secondBin)) && (string.IsNullOrWhiteSpace(taavonTosanBin) || !request.CardNumber.StartsWith(taavonTosanBin)))
                {
                    if (bankName == "Pasargad")
                    {
                        var podProductList = mediatorOptions["PodProductList"].Split(',').ToList();
                        if (podProductList.Contains(request.CardNumber.Substring(6, 2)))
                            cmsUrl = podCmsUrl;
                    }


                    dispatcherMessage.EndPointModel.EndPointUri = $"{cmsUrl}?" +
                                                                  "serviceName=generateOTP&" +
                                                                  $"userName={cmsHttpUsername}&" +
                                                                  $"password={cmsHttpPassword}&" +
                                                                  $"cardPAN={request.CardNumber}&" +
                                                                  $"trace={(await cacheService.GetSequenceNumber()).ToString().PadLeft(8, '0')}&" +
                                                                  $"amount={request.Amount}";
                    
                    dispatcherMessage.EndPointModel.MethodName = "";
                    dispatcherMessage.SecondaryBodyBytes = new byte[] { };
                    dispatcherMessage.SetExtraValue("MethodType", MethodType.Issuary);
                }
                else
                {
                    var message = await requestManager.GetResultMessageByRsCode(11);

                    dispatcherMessage.EndPointResponse = new
                    {
                        IsSuccess = false,
                        Message = message.FaMessage,
                        message.RsCode
                    }.ToJson();
                    dispatcherMessage.FlowState = false;
                }
              
            }
            catch (Exception e)
            {
                logger.MediatorInFlowCatch(e.Message, e);
                var message = await requestManager.GetResultMessageByRsCode(0);
                dispatcherMessage.EndPointResponse = new
                {
                    IsSuccess = false,
                    Message = message.FaMessage,
                    message.RsCode
                }.ToJson();
            }
            dispatcherMessage.ContentType = "application/json";
        }
        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var harimResponse = dispatcherMessage.EndPointResponse.ToSafeString();
            var methodType = dispatcherMessage.GetExtraValue<MethodType>("MethodType");
            logger.MediatorOutFlowData($"MethodType: {methodType}");

            if (methodType == MethodType.Acquiry || methodType == MethodType.Tosan)
            {
                var response = harimResponse.JsonDeserializeUnsafe<HarimResponse>();
                var message = await requestManager.GetResultMessageByRsCode(response.status == "0" ? 1 : 0);
                dispatcherMessage.EndPointResponse = new
                {
                    IsSuccess = message.RsCode == 1,
                    Rscode = message.RsCode,
                    Message = message.FaMessage,
                    MobileNumber = string.Empty,
                    OtpTimeout = string.Empty,
                    Otp = string.Empty
                }.ToJson();
            }
            else
            {
                var xmlElement = XElement.Load(new MemoryStream(Encoding.UTF8.GetBytes(dispatcherMessage.EndPointResponse)));
                var dataValidUntilTimestamp = xmlElement.GetXmlPropValue("dataValidUntilTimestamp");
                var mobileNumber = xmlElement.GetXmlPropValue("mobileNumber");
                var inputData = xmlElement.GetXmlPropValue("inputData");
                var rsCode = xmlElement.GetXmlPropValue("rsCode");
                var code = xmlElement.GetXmlPropValue("code");
                if (inputData == "General" && rsCode == "Success")
                {
                    if (string.IsNullOrEmpty(code))
                        dispatcherMessage.EndPointResponse = new
                        {
                            IsSuccess = true,
                            Message = "عملیات با موفقیت انجام شد",
                            RsCode = 1,
                            MobileNumber = mobileNumber.Substring(0, 4) + "*****" + mobileNumber.Substring(mobileNumber.Length - 2, 2),
                            OtpTimeout = dataValidUntilTimestamp,
                            Otp = string.Empty

                        }.ToJson();
                    else
                        dispatcherMessage.EndPointResponse = new
                        {
                            IsSuccess = true,
                            Message = "عملیات با موفقیت انجام شد",
                            RsCode = 1,
                            MobileNumber = mobileNumber.Substring(0, 4) + "*****" + mobileNumber.Substring(mobileNumber.Length - 2, 2),
                            OtpTimeout = dataValidUntilTimestamp,
                            Otp = code
                        }.ToJson();
                }
                else if (inputData == "MobileNumber" && rsCode == "MobileNotConfirmed")
                {
                    var message = await requestManager.GetResultMessageByRsCode(1670);
                    dispatcherMessage.EndPointResponse = new
                    {
                        IsSuccess = false,
                        Message = message.FaMessage,
                        message.RsCode
                    }.ToJson();
                }
                else if (inputData == "PinValidationType" && rsCode == "BusinessException")
                {
                    var message = await requestManager.GetResultMessageByRsCode(1671);
                    dispatcherMessage.EndPointResponse = new
                    {
                        IsSuccess = false,
                        Message = message.FaMessage,
                        message.RsCode
                    }.ToJson();
                }
                else
                {
                    var message = await requestManager.GetResultMessageByRsCode(7);
                    dispatcherMessage.EndPointResponse = new
                    {
                        IsSuccess = false,
                        Message = message.FaMessage,
                        message.RsCode
                    }.ToJson();
                }
            }
            logger.MediatorOutFlowData("HarimGeneral finished.");
            dispatcherMessage.ContentType = "application/json";
        }

        public string GenerateBasicAuth(string sharedSecret, string harimUserName)
        {
            var unixTimestamp = ((int)DateTime.UtcNow.Subtract(new DateTime(1970, 1, 1)).TotalSeconds).ToString(CultureInfo.InvariantCulture);
            //var time = "1551355599";
            //var sharedSecret = "A829A51DC2C13832";
            //((long)System.DateTime.UtcNow.Subtract(new DateTime(1970, 1, 1)).TotalMilliseconds).ToString().Select(a=>int.Parse(a.ToString() )).Aggregate((a,b)=> a +b);

            var password = "v1," + unixTimestamp + "," + unixTimestamp.ToHMAC_SHA256(sharedSecret);
            var authorization = $"Basic {Convert.ToBase64String(Encoding.UTF8.GetBytes(harimUserName + ":" + password))}";
            return authorization;
        }
    }
}
