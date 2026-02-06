using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Options;
using System.Security.Cryptography.X509Certificates;

namespace Mediator.Sayad.ChangePassword
{
    internal class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();

                var username = dispatcherMessage.ApiOptions["SayadUserName"];
                var configOldPass = dispatcherMessage.ApiOptions["SayadPassword"];

                var newPassword = CalculateNewPassword(inputRequest, username, configOldPass);
                dispatcherMessage.SetExtraValue("newPass", newPassword);

                var outputRequest =
                    $@"<soap:Envelope xmlns:soap=""http://www.w3.org/2003/05/soap-envelope"" xmlns:tem=""http://tempuri.org/"">
                                    <soap:Header>
                                       <tem:AuthHeader>
                                          <!--Optional:-->
                                          <tem:UserName>{username}</tem:UserName>
                                          <!--Optional:-->
                                          <tem:Password>{configOldPass}</tem:Password>
                                       </tem:AuthHeader>
                                    </soap:Header>
                                    <soap:Body>
                                       <tem:ChangePassword>
                                          <!--Optional:-->
                                          <tem:NewPassword>{newPassword}</tem:NewPassword>
                                          <!--Optional:-->
                                          <tem:ConfirmNewPassword>{newPassword}</tem:ConfirmNewPassword>
                                       </tem:ChangePassword>
                                    </soap:Body>
                                </soap:Envelope>";

                CalculateReqHeader(dispatcherMessage);

                dispatcherMessage.SecondaryBodyBytes = await CalculateOutputRequest(dispatcherMessage, outputRequest, logger, cacheService);
                dispatcherMessage.ContentType = "text/xml; charset=utf-8";
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
            }
            catch (MediatorException me)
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
                var response = await dispatcherMessage.EndPointResponse.XmlDeserialize<Envelope>();
                var message = await requestManager.GetThirdPartyResultMessages("Sayad", response?.Body?.ChangePasswordResponse?.ChangePasswordResult?.Code.ToSafeString());
                if (message.RsCode == 1)
                {
                    dispatcherMessage.EndPointResponse = new
                    {
                        IsSuccess = true,
                        message.RsCode,
                        Message = message.FaMessage,
                        ResultData = new
                        {
                            Password = dispatcherMessage.GetExtraValue<string>("newPass")
                        }
                    }.ToJson();
                }
                else
                {
                    dispatcherMessage.EndPointResponse = new
                    {
                        IsSuccess = false,
                        message.RsCode,
                        Message = message.FaMessage
                    }.ToJson();
                }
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
                dispatcherMessage.RequestHeaders.Add("SOAPAction", new[] { $"http://tempuri.org/ChangePassword" });
            else
                dispatcherMessage.RequestHeaders["SOAPAction"] = new[] { $"http://tempuri.org/ChangePassword" };
        }

        private async Task<byte[]> CalculateOutputRequest(DispatcherMessage dispatcherMessage, string request, ILogger logger, IBackendCacheService cacheService)
        {
            /* var sayadCertificateThumpPrint = dispatcherMessage.ApiOptions["SayadCertificate"];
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

        private string CalculateNewPassword(RequestModel requestItem, string username, string configOldPass)
        {
            if (requestItem?.OldPassword != configOldPass)
                throw new MediatorException("OldPasswordNotMatched", 1038, new List<ErrorItem> { new ErrorItem { Code = 1636, ParamName = "OldPassword", ParamPath = "OldPassword" } });
            string newPassword;
            do
            {
                newPassword = CommonHelper.ComputePassword();

            } while (newPassword == configOldPass || newPassword == username);

            return newPassword;
        }

        #endregion
    }
}
