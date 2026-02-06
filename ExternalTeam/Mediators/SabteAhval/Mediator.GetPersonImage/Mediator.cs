using System;
using System.Linq;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System.Threading.Tasks;
using System.Text;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace Mediator.GetPersonImage
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var mediatorOptions = dispatcherMessage.ApiOptions;
                var requestContent = dispatcherMessage.BodyBytes.ConvertToString();
                var requestItem = requestContent.JsonDeserialize<GetPersonImageRequest>();
                var requestXml = $@"<soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:bran=""https://branch.ebanksepah.ir/"">
                                       <soapenv:Header/>
                                       <soapenv:Body>
                                          <bran:GetPersonImage>
                                              <bran:sabtPerson>
                                                 <bran:IsOnline>{requestItem.IsOnline.ToString().ToLower()}</bran:IsOnline>
                                                 <bran:NationalCode>{requestItem.NationalCode}</bran:NationalCode>
                                                 <bran:SerialNumber>{requestItem.SerialNumber}</bran:SerialNumber>
                                              </bran:sabtPerson>
                                              <bran:authUser>
                                                <bran:WSUserName>Dotin</bran:WSUserName>
                                                <bran:WSUserPassword>dO!Teen#139805</bran:WSUserPassword>
                                                <bran:UserID>{mediatorOptions["SabteAhvalUserID"]}</bran:UserID>
                                                 <bran:UserName>{mediatorOptions["SabteAhvalUserName"]}</bran:UserName>
                                                 <bran:Name>{mediatorOptions["SabteAhvalName"]}</bran:Name>
                                                 <bran:Family>{mediatorOptions["SabteAhvalFamily"]}</bran:Family>
                                             </bran:authUser>
                                          </bran:GetPersonImage>
                                       </soapenv:Body>
                                    </soapenv:Envelope>";
                dispatcherMessage.SecondaryBodyBytes = Encoding.UTF8.GetBytes(requestXml);
                dispatcherMessage.ContentType = "text/xml";
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception exception)
            {
                logger.MediatorInFlowCatch(exception.Message, exception);
                throw new MediatorException(exception.Message, 0);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var serializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<Envelope>();
                var GetPersonImageResult = serializedResult?.Body?.GetPersonImageResponse?.GetPersonImageResult;
                if (GetPersonImageResult != null)
                {
                    dispatcherMessage.EndPointResponse = serializedResult.Body?.GetPersonImageResponse?.GetPersonImageResult.ToJson();

                    if (GetPersonImageResult.ErrorMessage?.ErrorCode == 0)
                    {
                        dispatcherMessage.EndPointResponse = new
                        {
                            Message = "",
                            MessageCode = "",
                            Data = serializedResult.Body?.GetPersonImageResponse?.GetPersonImageResult
                        }.ToJson();
                    }
                    else
                    {
                        dispatcherMessage.EndPointResponse = new
                        {
                            //Message = GetPersonImageResult?.ErrorMessage?.ErrorList.@string,
                            Message = string.Join(",", GetPersonImageResult.ErrorMessage?.ErrorList.FirstOrDefault()),
                            MessageCode = GetPersonImageResult.ErrorMessage?.ErrorCode,
                            Data = serializedResult.Body?.GetPersonImageResponse?.GetPersonImageResult
                        }.ToJson();
                    }
                }
                else
                {
                    dispatcherMessage.EndPointResponse = new
                    {
                        Message = "خطای نامشخص",
                        MessageCode = -1,
                        Data = new
                        {
                            errorMessage = new
                            {
                                ErrorCode = -1,
                                ErrorList = new[]
                                {
                                "خطای نامشخص"
                            }
                            },
                            Result = (object)null
                        }
                    }.ToJson();
                }

            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                dispatcherMessage.EndPointResponse = new
                {
                    Message = "خطای نامشخص",
                    MessageCode = -1,
                    Data = new
                    {
                        errorMessage = new
                        {
                            ErrorCode = -1,
                            ErrorList = new[]
                            {
                                "خطای نامشخص"
                            }
                        },
                        Result = (object)null
                    }
                }.ToJson();
            }
            dispatcherMessage.ContentType = "application/json";
        }

    }
}
