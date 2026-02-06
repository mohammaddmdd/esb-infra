using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Linq;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Options;
using System.Security.Cryptography.X509Certificates;

//esbex-4016
namespace Mediator.Sayad.GetChequeAndDebtInquiry
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();

                var outputRequest = $@"<soap:Envelope xmlns:soap=""http://www.w3.org/2003/05/soap-envelope"" xmlns:tem=""http://tempuri.org/"">
                            <soap:Header>
                                <tem:AuthHeader>                                    
                                    <tem:UserName>{dispatcherMessage.ApiOptions["SayadUserName"]}</tem:UserName>                                    
                                    <tem:Password>{dispatcherMessage.ApiOptions["SayadPassword"]}</tem:Password>
                                </tem:AuthHeader>
                            </soap:Header>
                            <soap:Body>
                                <tem:GetChequeAndDebtInquiry>                                    
                                    <tem:ChequeSerial>{inputRequest.ChequeSerial}</tem:ChequeSerial>                                   
                                </tem:GetChequeAndDebtInquiry>
                            </soap:Body>
                        </soap:Envelope>";

                CalculateReqHeader(dispatcherMessage);

                dispatcherMessage.SecondaryBodyBytes = CalculateOutputRequest(dispatcherMessage, outputRequest, logger, cacheService);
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
                var response = (await dispatcherMessage.EndPointResponse?.XmlDeserialize<Envelope>())?.Body?.GetChequeAndDebtInquiryResponse?.GetChequeAndDebtInquiryResult;
                var message = await requestManager.GetThirdPartyResultMessages("Sayad", response?.ErrorCode.ToSafeString());
                if (message.RsCode == 1 && response != null)
                {
                    dispatcherMessage.EndPointResponse = new
                    {
                        IsSuccess = true,
                        message.RsCode,
                        Message = message.FaMessage,
                        ResultData = new
                        {
                            response.IBAN,
                            response.SerialNo,
                            response.SeriesNo,
                            response.IssuanceDate,
                            response.ExpireDate,
                            response.ChequeDetailStatusTypeCode,
                            response.ChequeDetailStatusTypeName,
                            response.MediaType,
                            response.BranchCode,
                            response.BranchName,
                            response.BranchRequestCode,
                            response.BranchRequestName,
                            AccountOwnerInquiryStatus = response.AccountOwnerInquiryStatus.PersonInquiryStatus
                                .Select(p => new PersonInquiryStatus
                                {
                                    Name = p.Name,
                                    Identifier = p.Identifier,
                                    Reserve1 = p.Reserve1,
                                    Reserve2 = p.Reserve2,
                                    Reserve3 = p.Reserve3,
                                }).ToList()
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
                dispatcherMessage.RequestHeaders.Add("SOAPAction", new[] { $"http://tempuri.org/GetChequeAndDebtInquiry" });
            else
                dispatcherMessage.RequestHeaders["SOAPAction"] = new[] { $"http://tempuri.org/GetChequeAndDebtInquiry" };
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
