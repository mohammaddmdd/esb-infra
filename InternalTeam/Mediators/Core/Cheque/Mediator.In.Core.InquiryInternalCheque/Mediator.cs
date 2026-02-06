using ServiceBus.ApiGateway.Core.Business.Mediator;
using System;
using Microsoft.Extensions.Logging;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using System.Threading.Tasks;
using Mediator.In.Core.InquiryInternalCheque.Models;
using System.Linq;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.In.Core.InquiryInternalCheque
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestItem = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();
                dispatcherMessage.X_Www_Form_Urlencoded_Content = GenerateCoreRequest(dispatcherMessage, requestItem);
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
                throw new MediatorException("InFlowException", 0);
            }
        }
        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                dynamic deserializedResult = null;
                await Policy<dynamic>
                .Handle<InvalidOperationException>().FallbackAsync(async (cancellationToken) => deserializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<GeneralVO>())
                .ExecuteAsync(async () => deserializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<ResponseModel>());

                if (deserializedResult is ResponseModel responseModel)
                {
                    var message = await requestManager.GetThirdPartyResultMessages("Core", responseModel.RsCode);
                    dispatcherMessage.EndPointResponse = message.RsCode == 1
                        ? ResultModel.Set(true, message.FaMessage, message.RsCode, responseModel)
                        : ResultModel.Set(false, string.IsNullOrEmpty(responseModel.ErrorMessage) ? message.FaMessage : responseModel.ErrorMessage, message.RsCode);
                }
                else
                {
                    var model = deserializedResult as GeneralVO;
                    var message = await requestManager.GetThirdPartyResultMessages("Core", model.rsCode);
                    dispatcherMessage.EndPointResponse = ResultModel.Set(false, string.IsNullOrEmpty(model.errorMessage) ? message.FaMessage : model.errorMessage, message.RsCode);
                }
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch("outfowExc", ex);
                throw new MediatorException("outfowExc", 0);
            }
        }
        #region Private Methods
        private string GenerateCoreRequest(DispatcherMessage dispatcherMessage, RequestModel requestItem)
        {
            var username = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"];
            var password = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"];
            var ip = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"];
            var currentBranch = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"];
            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                    <list>
                    <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"" addressmode=""relative"" basedir=""/resources/service_patterns"">
                    <usecase name=""inquiry-pichak-cheque-service"" subsystem=""cheque"" pattern=""inquiry-pichak-cheque-service.txt"" >
                    <request no=""1"">
                    <parameter type=""constant"" key=""sayadSerialNumber"" value=""{requestItem.SayadId}""/>
                    <parameter type=""constant"" key=""identificationCode"" value=""{requestItem.NationalCode}""/>
                    </request>
                    </usecase>
                    </usecases>
                    </list>";
        }
        #endregion

    }
}




