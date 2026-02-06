using Microsoft.Extensions.Logging;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;


namespace Mediator.Core.GetCustomerSignature
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var request = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();
                var mediatorOption = dispatcherMessage.ApiOptions;
                var userName = mediatorOption["CoreHttpUsecaseRunnerUsername"];
                var password = mediatorOption["CoreHttpUsecaseRunnerPassword"];
                var ipAddress = mediatorOption["CoreHttpUsecaseRunnerIP"];
                var currentBranch = mediatorOption["CoreHttpUsecaseRunnerCurrentBranch"];

                dispatcherMessage.X_Www_Form_Urlencoded_Content = $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                                        <list>
                                            <usecases username=""{userName}"" password=""{password}"" ip=""{ipAddress}"" currentBranch=""{currentBranch}"" addressmode=""relative"" basedir=""/resources/initialization"">
                                                <usecase pattern=""pattern/customer/get-customer-signatures.txt"" subsystem=""customer"" name=""get-customer-signatures"" >
                                                    <request no=""1"">
                                                        <parameter key=""customerNumber"" value=""{request.CustomerNumber}"" type=""constant""/>
                                                    </request>
                                                </usecase>
                                            </usecases>
                                        </list>";
                dispatcherMessage.ContentType = "application/x-www-form-urlencoded";
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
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
            dynamic deserializedResult = null;

            await Policy<dynamic>
            .Handle<InvalidOperationException>()
            .FallbackAsync(async (cancellationToken) => deserializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<GeneralVO>())
            .ExecuteAsync(async () => deserializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<CustomerSignatureVO>());

            string endpointResponse;
            if (deserializedResult is CustomerSignatureVO signatureVO)
            {
                var message = await requestManager.GetThirdPartyResultMessages("Core", signatureVO.RsCode);

                endpointResponse = message.RsCode == 1 ?
                    SetSucceesReslt(message, signatureVO) :
                    SetUnccessResult(message, signatureVO.ErrorMessage);
            }
            else
            {
                var generalModel = deserializedResult as GeneralVO;
                var message = await requestManager.GetThirdPartyResultMessages("Core", generalModel.rsCode);
                endpointResponse = SetUnccessResult(message, generalModel.errorMessage);
            }

            dispatcherMessage.EndPointResponse = endpointResponse;
            dispatcherMessage.ContentType = "application/json";
        }
        private string SetSucceesReslt(Message message, CustomerSignatureVO customerSignature)
        {
            var result = new ResultModel()
            {
                IsSuccess = true,
                Rscode = message.RsCode,
                Message = message.FaMessage,
                CustomerNumber = customerSignature.CustomerNumber,
                ResultData = new List<ResultData>()
            };
            result.ResultData = customerSignature.CustomerSignatures.SignatureVO.SelectMany(sign => new List<ResultData>
           {
               new ResultData
               {
                 Image = sign.Image,
                 SignatureId = sign.RequestId,
                 Description = sign.Description
               }
           }).ToList();
            var jsonResult = RemoveInvalidChars(result.ToJson());
            return jsonResult;
        }

        private string SetUnccessResult(Message message, string errorMessage)
        {
            return new
            {
                IsSuccess = false,
                message.RsCode,
                Message = errorMessage
            }.ToJson();
        }

        private static string RemoveInvalidChars(string base64String)
        {
            //better choice is write a customConverter For All base64 invalid char remover... 
            base64String = base64String.Replace(@"\n", string.Empty);
            base64String = base64String.Replace(@"\", string.Empty);
            return base64String;
        }

    }

}
