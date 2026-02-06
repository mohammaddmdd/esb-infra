using System;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System.Linq;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Options;
using System.Security.Cryptography.X509Certificates;

namespace Mediator.Sayad.UpdateRejectInquiry
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();

                //var splitedRequestCode = requestItem.RequestCode.Split('-');
                //if (requestItem.RequestCode.Length > 35 || splitedRequestCode.Length != 2
                //    || !dispatcherMessage.Client.OrganizationCodes.Any(x => x == splitedRequestCode.FirstOrDefault()))
                //    throw new MediatorException("InvalidRequestCode", 1038);

                var outputRequest = $@"<soap:Envelope xmlns:soap=""http://www.w3.org/2003/05/soap-envelope"" xmlns:tem=""http://tempuri.org/"">
                                           <soap:Header>
                                              <tem:AuthHeader>                                                 
                                                 <tem:UserName>{dispatcherMessage.ApiOptions["SayadUserName"]}</tem:UserName>                                                 
                                                 <tem:Password>{dispatcherMessage.ApiOptions["SayadPassword"]}</tem:Password>
                                              </tem:AuthHeader>
                                           </soap:Header>
                                           <soap:Body>
                                              <tem:UpdateRejectInquiry>                                                 
                                                 <tem:RequestCode>{inputRequest.RequestCode}</tem:RequestCode>
                                              </tem:UpdateRejectInquiry>
                                           </soap:Body>
                                        </soap:Envelope>";

                CalculateReqHeader(dispatcherMessage);

                dispatcherMessage.SecondaryBodyBytes =  CalculateOutputRequest(dispatcherMessage, outputRequest, logger, cacheService);
                dispatcherMessage.ContentType = "text/xml; charset=utf-8";
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
            }
            catch (MediatorException ex)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var response = (await dispatcherMessage.EndPointResponse.XmlDeserialize<Envelope>())?.Body?.UpdateRejectInquiryResponse?.UpdateRejectInquiryResult;
                var message = await requestManager.GetThirdPartyResultMessages("Sayad", response?.Code.ToSafeString());
                dispatcherMessage.EndPointResponse = new
                {
                    IsSuccess = message.RsCode == 1,
                    message.RsCode,
                    Message = message.FaMessage,
                }.ToJson();

                dispatcherMessage.ContentType = "application/json";
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }

        #region PrivateMethods

        private void CalculateReqHeader(DispatcherMessage dispatcherMessage)
        {
            if (!dispatcherMessage.RequestHeaders.ContainsKey("SOAPAction"))
                dispatcherMessage.RequestHeaders.Add("SOAPAction", new[] { $"http://tempuri.org/UpdateRejectInquiry" });
            else
                dispatcherMessage.RequestHeaders["SOAPAction"] = new[] { $"http://tempuri.org/UpdateRejectInquiry" };
        }

        private static byte[] CalculateOutputRequest(DispatcherMessage dispatcherMessage, string request, ILogger logger, IBackendCacheService cacheService)
        {
            /*var sayadCertificateThumpPrint = dispatcherMessage.ApiOptions["SayadCertificate"];
            var certificate = await CertificateManager.ManageCertificate(sayadCertificateThumpPrint, cacheService, logger);*/

            var sayadPfx = CommonHelper.GetConfig(dispatcherMessage, "SayadPfx");
            var sayadCertPass = CommonHelper.GetConfig(dispatcherMessage, "SayadCertPass");

            var rawPfx = Convert.FromBase64String(sayadPfx);
            var certificate = new X509Certificate2(
                rawPfx,
                sayadCertPass,
                X509KeyStorageFlags.Exportable
            );
            return SignatureBuilder.AddSignatureHeader(request, certificate, logger).ConvertToBytes();
        }

        #endregion
    }
}
