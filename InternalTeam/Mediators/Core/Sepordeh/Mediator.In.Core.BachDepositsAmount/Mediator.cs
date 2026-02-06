using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using System;
using System.Threading.Tasks;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;
using Mediator.In.Core.BachDepositsAmount.Models;
using ServiceBus.ApiGateway.Core.Business.Options;

namespace Mediator.In.Core.BachDepositsAmount
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();
                ValidateRequest(requestModel, logger);
                dispatcherMessage.X_Www_Form_Urlencoded_Content = GenerateXmlRequest(requestModel, dispatcherMessage);
                dispatcherMessage.ContentType = "application/x-www-form-urlencoded";
                dispatcherMessage.SetExtraValue("DepositNumber", requestModel.DepositNumber);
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
                .FallbackAsync(async (cancellationToken) => deserializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<GeneralVO>())
                .ExecuteAsync(async () => deserializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<ResponseModel>());

                string endpointResponse;
                if (deserializedResult is ResponseModel responseModel)
                {
                    var depositeNumber = dispatcherMessage.GetExtraValue<string>("DepositNumber");
                    var message = await requestManager.GetThirdPartyResultMessages("Core", responseModel.RsCode);
                    endpointResponse = message.RsCode == 1 ? ResultModel.Set(true, message.FaMessage, message.RsCode, depositeNumber, responseModel) : ResultModel.Set(false, responseModel.ErrorMessage, message.RsCode);

                }
                else
                {
                    var result = deserializedResult as GeneralVO;
                    var message = await requestManager.GetThirdPartyResultMessages("Core", result?.rsCode);
                    endpointResponse = ResultModel.Set(false, message.FaMessage, message.RsCode);

                }
                dispatcherMessage.EndPointResponse = endpointResponse;
                dispatcherMessage.ContentType = "application/json";
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }

        #region Private Methods

        private void ValidateRequest(RequestModel requestItem, ILogger logger)
        {
            try
            {
                if (PersianDateTimeHelper.ParsInt(PersianDateTimeHelper.ParseShort(requestItem.Date)) >= PersianDateTimeHelper.ParsInt(PersianDateTimeHelper.Now))
                    throw new MediatorException("Invalid Date", 1038,
                        new List<ErrorItem> { new ErrorItem { Code = 1038, Desc = "", ParamName = "Date" } });
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException("Invalid Date Format", 1038,
                        new List<ErrorItem> { new ErrorItem { Code = 1038, Desc = "", ParamName = "Date" } });
            }
        }

        private string GenerateXmlRequest(RequestModel requestModel, DispatcherMessage dispatcherMessage)
        {
            var username = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"];
            var password = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"];
            var ip = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"];
            var currentBranch = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranchSatna"];
            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                    <list version=""2"">
                        <usecases username= ""{username}"" password= ""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
                            <usecase name=""get-deposit-remaining-info"">
                                <parameter key=""depositNumber"" value=""{requestModel.DepositNumber}"" type=""constant""/>
                                <parameter key=""isoCode"" value=""{requestModel.IsoCode}"" type=""constant""/>
                                <parameter key=""date"" value=""{requestModel.Date}"" type=""constant""/>
                            </usecase>
                        </usecases>
                    </list>";
        }

        #endregion
    }
}
