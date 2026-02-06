using System;
using System.Threading.Tasks;
using Mediator.In.Core.GetBillStructureForDeposite.Models;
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
using ResponseModel = Mediator.In.Core.GetBillStructureForDeposite.Models.ResponseModel;
using Mediator.In.Core.GetBillStructureForDeposite.Helper;

namespace Mediator.In.Core.GetBillStructureForDeposite
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger,
            IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                RequestModel requestModel = CommonHelper.GenerateRequestModel(dispatcherMessage);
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

        

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger,
            IRequestManager requestManager, IBackendCacheService cacheService)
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
                    dispatcherMessage.EndPointResponse = message.RsCode == 1 ?
                        ResultModel.Set(true, message.FaMessage, message.RsCode, responseModel.TransferMoneyBillStructure) :
                        ResultModel.Set(false, string.IsNullOrEmpty(responseModel.ErrorMessage) ? message.FaMessage : responseModel.ErrorMessage, message.RsCode);

                }
                else
                {
                    var result = deserializedResult as GeneralVO;
                    var message = await requestManager.GetThirdPartyResultMessages("Core", result?.rsCode);
                    dispatcherMessage.EndPointResponse = ResultModel.Set(false, string.IsNullOrEmpty(result.errorMessage) ? message.FaMessage : result.errorMessage, message.RsCode);
                }
                dispatcherMessage.SetExtraValue($"Response-{dispatcherMessage.GetMediatorName()}".ToUpper(), dispatcherMessage.EndPointResponse);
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
            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                    <list>
                        <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"" addressmode=""relative"" basedir=""/resources/service_patterns"">
                            <usecase usePattern=""true"" pattern=""get-bill-structure-for-deposit.txt"" name=""get-bill-structure-for-deposit"" subsystem=""deposit"">
                                <request no=""1"">
                                <parameter key=""depositNumber"" value=""{requestModel.DepositNumber}"" type=""constant""/>
                                </request>
                            </usecase>
                        </usecases>
                    </list>";
        }

        #endregion
    }
}