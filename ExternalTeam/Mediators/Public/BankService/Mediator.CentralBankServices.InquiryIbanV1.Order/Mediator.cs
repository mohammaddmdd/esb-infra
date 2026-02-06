using System;
using System.IO;
using System.Xml.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.CentralBankServices.InquiryIbanV1.Order.Shared;
using Mediator.CentralBankServices.InquiryIbanV1.Order.Models;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Helper;

//ESBEX-2696
namespace Mediator.CentralBankServices.InquiryIbanV1.Order
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = XElement.Load(new MemoryStream(dispatcherMessage.BodyBytes));
                var iban = inputRequest.GetXmlPropValue(MediatorConst.IBAN);

                if (iban is null)
                {
                    throw new MediatorException("IBANIsNull", (int)RsCodeType.WrongInputParameters, new List<ErrorItem> { new ErrorItem
                    {
                        Code=(int)RsCodeType.WrongInputParameters,
                        ParamName=MediatorConst.IBAN,
                        ParamPath=MediatorConst.IBAN
                    } });
                }
                else if (string.IsNullOrWhiteSpace(iban))
                {
                    throw new MediatorException("IBANIsEmpty", (int)RsCodeType.WrongInputParameters, new List<ErrorItem> { new ErrorItem
                    {
                        Code = (int)RsCodeType.RequiredParameterIsNotEntered,
                        ParamName = MediatorConst.IBAN,
                        ParamPath=MediatorConst.IBAN
                    } });
                }
                else
                {
                    var inputString = dispatcherMessage.BodyBytes.ConvertToString();
                    var soapVersion = GetSoapVersion(inputString);
                    var paymentCode = inputRequest.GetXmlPropValue(MediatorConst.PaymentCode);
                    var refrenceNumber = inputRequest.GetXmlPropValue(MediatorConst.ReferenceNumber);

                    dispatcherMessage.SetExtraValue(MediatorConst.InquiryV1RefNum, refrenceNumber);
                    dispatcherMessage.SetExtraValue(MediatorConst.InquiryV1Iban, iban);

                    if (dispatcherMessage.ApiOptions.TryGetValue(MediatorConst.UseCache, out var useCache) && useCache.ToSafeBool())
                    {
                        try
                        {
                            var redisKey = $"{MediatorConst.RedisKey}:{soapVersion}:{iban}";
                            var cachedData = await requestManager.GetCachedRequest(redisKey, true);

                            if (!string.IsNullOrWhiteSpace(cachedData?.Response))
                            {
                                dispatcherMessage.ContentType = MediatorConst.XmlContentType;
                                dispatcherMessage.EndPointResponse = cachedData.Response;
                                logger.LogInformation($"FromCachIbanV1AccountStatus:02");

                                if (dispatcherMessage.RequestResponse.EsbResponseMessage == null)
                                    dispatcherMessage.RequestResponse.EsbResponseMessage = new ResponseMessage();

                                if (!dispatcherMessage.RequestResponse.EsbResponseMessage.Headers.ContainsKey("FromCache"))
                                    dispatcherMessage.RequestResponse.EsbResponseMessage.Headers.Add("FromCache", new[] { "true" });
                                else
                                    dispatcherMessage.RequestResponse.EsbResponseMessage.Headers["FromCache"] = new[] { "true" };
                            }
                            else
                            {
                                if (IsPodIban(dispatcherMessage, iban))
                                    SendRequestPod(dispatcherMessage, iban);
                                else
                                    SendRequest(dispatcherMessage, iban, paymentCode);

                                dispatcherMessage.IsPreMediationStep = true;
                                dispatcherMessage.SetExtraValue(MediatorConst.SoapVersion, soapVersion);
                            }
                        }
                        catch (Exception ex)
                        {
                            logger.MediatorInFlowCatch(ex.Message, ex);
                            dispatcherMessage.SetExtraValue(MediatorConst.SoapVersion, soapVersion);
                            dispatcherMessage.IsPreMediationStep = true;
                            SendRequest(dispatcherMessage, iban, paymentCode);
                        }
                    }
                    else
                    {
                        if (IsPodIban(dispatcherMessage, iban))
                            SendRequestPod(dispatcherMessage, iban);
                        else
                            SendRequest(dispatcherMessage, iban, paymentCode);

                        dispatcherMessage.IsPreMediationStep = true;
                        dispatcherMessage.SetExtraValue(MediatorConst.SoapVersion, soapVersion);
                    }
                }
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeType.UnknownError);
            }
        }

        #region private methods

        private static string GetSoapVersion(string inputString)
        {
            return inputString.Contains($"{MediatorConst.Soap12}:", StringComparison.InvariantCultureIgnoreCase) ? MediatorConst.Soap12 : MediatorConst.Soap;
        }

        private static void SendRequest(DispatcherMessage dispatcherMessage, string iban, string paymentCode)
        {
            var outputRequest = OutputRequest.Create(iban, paymentCode);
            dispatcherMessage.SetExtraValue(MediatorConst.InquiryIbanRequest, outputRequest.ToSafeJson());
        }

        private static bool IsPodIban(DispatcherMessage dispatcherMessage, string iban) => iban.Substring(4, 8) == dispatcherMessage.ApiOptions[MediatorConst.IsPodIbanPattern];

        private static void SendRequestPod(DispatcherMessage dispatcherMessage, string iban)
        {
            var outputRequest = PodOutputRequest.CreatePodRequest(iban);
            var mediatorIndex = dispatcherMessage.MediatorNamespaces.FindIndex(f => f.Equals(MediatorConst.PodMediatorName, StringComparison.OrdinalIgnoreCase));
            dispatcherMessage.MediatorIndex = mediatorIndex;
            dispatcherMessage.SetExtraValue($"{MediatorConst.Request}-{MediatorConst.PodMediatorName.ToUpper()}", outputRequest.ToSafeJson());
            dispatcherMessage.SetExtraValue(MediatorConst.IsPodIban, true);
            dispatcherMessage.EndPointModel.EndPointUri = dispatcherMessage.MediadtorEndPoints[mediatorIndex];
        }
        #endregion
    }
}