using System;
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
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Mediator.In.Core.ReceiveInstallmentOffline.Models;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using System.Linq;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.In.Core.ReceiveInstallmentOffline
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();
                CheckEffectiveDate(requestModel);
                dispatcherMessage.X_Www_Form_Urlencoded_Content = GenerateCoreXmlRequest(dispatcherMessage, requestModel);
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.ContentType = "application/x-www-form-urlencoded";

                await AddTransactionAsync(dispatcherMessage, requestModel);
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
                dynamic serializeResult = null;
                await Policy<dynamic>
                    .Handle<InvalidOperationException>()
                    .FallbackAsync(async secondCancellationToken => serializeResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<GeneralVO>())
                    .ExecuteAsync(async () => serializeResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<ResponseModel>());

                if (serializeResult is ResponseModel responseModel)
                {
                    var message = await requestManager.GetThirdPartyResultMessages("Core", responseModel.SearchLoanFileVO.RsCode);
                    if (message.RsCode == 1)
                    {
                        var transactionId = UpdateTransaction(dispatcherMessage, message.RsCode, responseModel.SearchLoanFileVO.RsCode, message.FaMessage, responseModel.SearchLoanFileVO.TransactionCode);
                        dispatcherMessage.EndPointResponse = ResultModel.Set(message, transactionId, responseModel.SearchLoanFileVO.TransactionCode);
                    }
                    else
                    {
                        message.FaMessage = string.IsNullOrEmpty(responseModel.SearchLoanFileVO.ErrorMessage) ? message.FaMessage : responseModel.SearchLoanFileVO.ErrorMessage;
                        var transactionId = UpdateTransaction(dispatcherMessage, message.RsCode, responseModel.SearchLoanFileVO.RsCode, message.FaMessage);
                        dispatcherMessage.EndPointResponse = ResultModel.Set(message, transactionId);
                    }
                }
                else
                {
                    var model = serializeResult as GeneralVO;

                    var message = await requestManager.GetThirdPartyResultMessages("Core", model?.rsCode);
                    message.FaMessage = string.IsNullOrEmpty(model?.errorMessage) ? message.FaMessage : model.errorMessage;
                    var transactionId = UpdateTransaction(dispatcherMessage, message.RsCode, model.rsCode, message.FaMessage);
                    dispatcherMessage.EndPointResponse = ResultModel.Set(message, transactionId);
                }
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException("OutFlowException", 0);
            }
            dispatcherMessage.ContentType = "application/json";
        }
        private string GenerateCoreXmlRequest(DispatcherMessage dispatcherMessage, RequestModel requestModel)
        {
            var username = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"];
            var password = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"];
            var ip = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"];
            var currentBranch = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"];

            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                         <list version=""2"">
                             <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
                                 <usecase name=""receive-installment-offline""  transactionId=""{requestModel.TransactionId}"">
                                     <parameter key=""glEntity"" value=""{requestModel.AccountNumber}""/>
                                     <parameter key=""type"" value=""{requestModel.AccountType}""/>
                                     <parameter key=""amount"" value=""{requestModel.Amount}""/>
                                     <parameter key=""fileNumber"" value=""{requestModel.FileNumber}""/>
                                     <parameter key=""effectiveDate"" value=""{requestModel.EffectiveDate}""/>
                                     <parameter key=""location"" value=""{requestModel.Location}""/>
                                 </usecase>
                             </usecases>
                         </list>";
        }
        #region PrivateMethods
        private static void CheckEffectiveDate(RequestModel requestModel)
        {
            if (string.IsNullOrEmpty(requestModel.EffectiveDate))
            {
                requestModel.EffectiveDate = PersianDateTimeHelper.Now.ToString("yyyy/MM/dd");
            }
        }
        private async Task AddTransactionAsync(IDispatcherMessage dispatcherMessage, RequestModel request)
        {
            var getTran = await dispatcherMessage.GetTransactionIdVer02(request.TransactionId);
            if (!getTran.IsSuccess)
                throw new MediatorException("Check input TrxId or BTM", getTran.RsCode);

            var transactionObj = new InstallmentPaymentTransaction
            {
                TransactionId = getTran.TransactionId,
                FileNumber = request.FileNumber,
                SourceAccount = request.AccountNumber,
                Amount = Convert.ToInt64(request.Amount),
                EffectiveDate = request.EffectiveDate,
                Type = request.AccountType
            };
            var transaction = new Transaction<InstallmentPaymentTransaction>(getTran.TransactionId, dispatcherMessage.ClientId, transactionObj, TransactionKind.InstallmentOffline);
            dispatcherMessage.Transactions.Add(transaction);
        }
        private string UpdateTransaction(IDispatcherMessage dispatcherMessage, int esbRsCode, string modelRsCode, string erorMessage, string transactionCode = null)
        {
            var transaction = dispatcherMessage.Transactions.Last();
            transaction.RsCode = esbRsCode;

            var transactionObject = (InstallmentPaymentTransaction)transaction.TransactionObject;
            transactionObject.IsSuccess = esbRsCode == 1;
            transactionObject.ErrorCode = modelRsCode;
            transactionObject.Message = erorMessage;
            transactionObject.TransactionCode = transactionCode;
            return transaction.TransactionId;
        }

        #endregion

    }
}
