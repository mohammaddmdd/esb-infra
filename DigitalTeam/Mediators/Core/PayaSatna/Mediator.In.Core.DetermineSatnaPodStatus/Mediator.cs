using Mediator.In.Core.DetermineSatnaPodStatus.Models;
using Mediator.In.Core.DetermineSatnaPodStatus.Shared;
using Microsoft.Extensions.Logging;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Mediator.In.Core.DetermineSatnaPodStatus
{
    /// <summary>
    /// ESBDGT-567
    /// تعیین وضعیت ساتنای پادی
    /// </summary>
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();
                ValidateRequest(requestModel, logger);

                var getTransactionResult = await dispatcherMessage.GetTransactionIdVer02();
                if (!getTransactionResult.IsSuccess)
                    throw new MediatorException("Check input TrxId or BTM", getTransactionResult.RsCode);


                dispatcherMessage.X_Www_Form_Urlencoded_Content = GenerateXmlRequest(requestModel, dispatcherMessage, getTransactionResult.RequestTransactionId);
                dispatcherMessage.ContentType = ConstVariables.ContentTypeUrlEncoded;
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                AddTransactionAsync(dispatcherMessage, requestModel);
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception exception)
            {
                logger.MediatorInFlowCatch(exception.Message, exception);
                throw new MediatorException("InFlowException", (int)RsCodeTypes.UnknownError);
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

                string endpointResponse;
                if (deserializedResult is ResponseModel responseModel)
                {
                    var message = await requestManager.GetThirdPartyResultMessages(ConstVariables.CoreSource, responseModel.RsCode);

                    if (message.RsCode == (int)RsCodeTypes.SuccessResult)
                    {
                        endpointResponse = ResultModel.Set(true, message.FaMessage, message.RsCode, responseModel);
                        CompleteSuccessTransaction(dispatcherMessage, (int)RsCodeTypes.SuccessResult, responseModel, message.FaMessage);
                    }
                    else
                    {
                        endpointResponse = ResultModel.Set(false, responseModel.ErrorMessage, message.RsCode);
                        CompleteFailedTransaction(dispatcherMessage, message.RsCode, responseModel.RsCode, message.FaMessage);
                    }
                }
                else
                {
                    var result = deserializedResult as GeneralVO;
                    var message = await requestManager.GetThirdPartyResultMessages(ConstVariables.CoreSource, result?.rsCode);
                    endpointResponse = ResultModel.Set(false, message.FaMessage, message.RsCode);
                    CompleteFailedTransaction(dispatcherMessage, message.RsCode, result?.rsCode, result.errorMessage);
                }
                dispatcherMessage.EndPointResponse = endpointResponse;
                dispatcherMessage.ContentType = ConstVariables.ContentTypeApplicationJson;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeTypes.UnknownError);
            }
        }
        #region Private Methods
        private void ValidateRequest(RequestModel requestItem, ILogger logger)
        {
            try
            {
                var fromDate = PersianDateTimeHelper.ParseShort(requestItem.FromDate);
                var toDate = PersianDateTimeHelper.ParseShort(requestItem.ToDate);
                var nowDate = PersianDateTimeHelper.Now;

                if (fromDate > nowDate)
                    throw new MediatorException("Invalid FromDate", (int)RsCodeTypes.WrongInputParameters,
                        new List<ErrorItem> { new ErrorItem { Code = (int)RsCodeTypes.WrongInputParameters, Desc = "", ParamName = "FromDate" } });

                if (toDate > nowDate || toDate < fromDate)
                    throw new MediatorException("Invalid ToDate", (int)RsCodeTypes.WrongInputParameters,
                        new List<ErrorItem> { new ErrorItem { Code = (int)RsCodeTypes.WrongInputParameters, Desc = "", ParamName = "ToDate" } });
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException("Invalid Date Format", (int)RsCodeTypes.WrongInputParameters, new List<ErrorItem>
                {
                    new ErrorItem {Code = (int)RsCodeTypes.WrongInputParameters, Desc = "", ParamName = "FromDate"},
                    new ErrorItem {Code = (int)RsCodeTypes.WrongInputParameters, Desc = "", ParamName = "ToDate"},
                });
            }
        }
        private string GenerateXmlRequest(RequestModel requestModel, DispatcherMessage dispatcherMessage, string requestTrasnactionId)
        {
            var username = dispatcherMessage.ApiOptions[Settings.Username];
            var password = dispatcherMessage.ApiOptions[Settings.Password];
            var ip = dispatcherMessage.ApiOptions[Settings.IP];
            var currentBranch = dispatcherMessage.ApiOptions[Settings.CurrentBranch];

            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                    <list version=""2"">
                        <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
                            <usecase name=""determine-satna-pod-status"" transactionId=""{requestTrasnactionId}"">
                                <parameter key=""referenceNumber"" value=""{requestModel.ReferenceNumber}"" type=""constant""/>
                                <parameter key=""depositNumber"" value=""{requestModel.DepositNumber}"" type=""constant""/>
                                <parameter key=""fromDate"" value=""{requestModel.FromDate}"" type=""constant""/>
                                <parameter key=""toDate"" value=""{requestModel.ToDate}"" type=""constant""/>
                                <parameter key=""fromTime"" value=""{requestModel.FromTime}"" type=""constant""/>
                                <parameter key=""toTime"" value=""{requestModel.ToTime}"" type=""constant""/>
                            </usecase>
                        </usecases>
                    </list>";
        }

        private void AddTransactionAsync(DispatcherMessage dispatcherMessage, RequestModel request)
        {
            var transactionObj = new SatnaTransaction
            {
                TransactionId = request.TransactionId,
                UserReferenceNumber = request.ReferenceNumber,
                SourceDepositNumber = request.DepositNumber,
                Date = $"{request.FromDate}-{request.ToDate}"
            };
            var transaction = new Transaction<SatnaTransaction>(request.TransactionId, dispatcherMessage.ClientId, transactionObj, TransactionKind.DetermineSatnaState);
            dispatcherMessage.Transactions.Add(transaction);
        }

        private void CompleteSuccessTransaction(IDispatcherMessage dispatcherMessage, int rsCode, ResponseModel model, string erorMessage)
        {
            var transaction = dispatcherMessage.Transactions.Last();
            transaction.RsCode = rsCode;

            var transactionObject = (SatnaTransaction)transaction.TransactionObject;
            transactionObject.IsSuccess = true;
            transactionObject.ErrorCode = model.RsCode;
            transactionObject.Message = erorMessage;
            transactionObject.Amount = model.TotalCost;
            transactionObject.TransactionCode = model.TransactionCode;


        }

        private void CompleteFailedTransaction(IDispatcherMessage dispatcherMessage, int esbRsCode, string modelRsCode, string erorMessage)
        {
            var transaction = dispatcherMessage.Transactions.Last();
            transaction.RsCode = esbRsCode;
            var transactionObject = (SatnaTransaction)transaction.TransactionObject;
            transactionObject.IsSuccess = false;
            transactionObject.ErrorCode = modelRsCode;
            transactionObject.Message = erorMessage;
        }
        #endregion
    }
}