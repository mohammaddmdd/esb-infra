using Mediator.In.Core.SignatureAdequacy.Models;
using Microsoft.Extensions.Logging;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Mediator.In.Core.SignatureAdequacy
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();
                dispatcherMessage.X_Www_Form_Urlencoded_Content = GenerateXmlRequest(requestModel, dispatcherMessage);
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
                    .Handle<InvalidOperationException>()
                    .FallbackAsync(async (cancellationToken) => deserializedResult =
                        await dispatcherMessage.EndPointResponse.XmlDeserialize<GeneralVO>())
                    .ExecuteAsync(async () =>
                        deserializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<ResponseModel>());


                if (deserializedResult is ResponseModel responseModel)
                {
                    var message = await requestManager.GetThirdPartyResultMessages("Core", responseModel.RsCode);
                    if (!string.IsNullOrEmpty(responseModel.ErrorMessage))
                        message.FaMessage = responseModel.ErrorMessage;

                    dispatcherMessage.EndPointResponse = message.RsCode == 1 ?
                        ResultModel.Set(message, true) :
                        ResultModel.Set(message, false);

                }
                else
                {
                    var result = deserializedResult as GeneralVO;
                    var message = await requestManager.GetThirdPartyResultMessages("Core", result?.rsCode);
                    if (!string.IsNullOrEmpty(result.errorMessage))
                        message.FaMessage = result.errorMessage;

                    dispatcherMessage.EndPointResponse = message.RsCode == 1 ?
                                           ResultModel.Set(message) :
                                           ResultModel.Set(message);
                }
                dispatcherMessage.ContentType = "application/json";
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }
        #region Private Methods

        private string GenerateXmlRequest(RequestModel requestModel, DispatcherMessage dispatcherMessage)
        {
            var username = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"];
            var password = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"];
            var ip = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"];
            var currentBranch = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"];
            string customers = "";
            if (requestModel.CustomerNumbers != null && requestModel.CustomerNumbers.Any())
            {
                customers = string.Join("#", requestModel.CustomerNumbers);
            }
            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                        <list version=""2"">
                        <usecases currentBranch=""{currentBranch}"" ip=""{ip}"" password=""{password}"" username=""{username}"">
                        <usecase name=""signatories-adequacy"">
                        <parameter type=""constant"" value=""{customers}"" key=""customerNumber""/>
                        <parameter type=""constant"" value=""{requestModel.DepositNumberOrIban}"" key=""depositOrIbanNumber""/>
                        <parameter type=""constant"" value=""{requestModel.Amount}"" key=""amount""/>
                        </usecase>
                        </usecases>
                        </list>";
        }

        #endregion
    }
}
