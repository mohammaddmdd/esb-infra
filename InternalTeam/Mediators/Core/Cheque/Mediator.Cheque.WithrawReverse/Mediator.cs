using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using ServiceBus.ApiGateway.Core.Business.Enums;
using System.Net;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.Cheque.WithrawReverse
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            RequestModel requestModel = null;
            try
            {
                requestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();
            }
            catch (Exception)
            {
                logger.MediatorInFlowData("input data is wrong");
                dispatcherMessage.StatusCode = HttpStatusCode.BadRequest;
                CreateFailedResponse(dispatcherMessage, await requestManager.GetResultMessageByRsCode(1038));
            }
            if (requestModel != null)
            {
                string username = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"];
                string password = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"];
                string ip = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"];
                string currentBranch = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"];

                dispatcherMessage.X_Www_Form_Urlencoded_Content = $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                            <list version=""2"">
                            <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
                                <usecase name=""cancel-settle-cheque-for-sepah-merge"">
                                    <parameter key=""transactionCode"" value=""{requestModel.TransactionCode}"" type=""constant""/>
                                </usecase>
                            </usecases>
                            </list>";

                dispatcherMessage.SetExtraValue("TransactionCode", requestModel.TransactionCode);
                dispatcherMessage.ContentType = "application/x-www-form-urlencoded";
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            if (string.IsNullOrEmpty(dispatcherMessage.EndPointResponse))
            {
                if (HttpStatusCode.RequestTimeout == dispatcherMessage.StatusCode)
                {
                    logger.MediatorOutFlowData($"HttpResponse Message is Time Out inside MediateOutFlow.");
                    CreateFailedResponse(dispatcherMessage, await requestManager.GetResultMessageByRsCode(804));
                }
                else
                {
                    logger.MediatorOutFlowData($"HttpResponse Message is Not Success inside MediateOutFlow.");
                    CreateFailedResponse(dispatcherMessage, await requestManager.GetResultMessageByRsCode(805));
                }
            }
            else
            {
                try
                {
                    var model = await dispatcherMessage.EndPointResponse.XmlDeserialize<GeneralVO>();
                    var rsCode = model.rsCode.ToSafeInt(-1);
                    if (rsCode >= 0 && rsCode <= 30)
                    {
                        rsCode = rsCode == 0 ? 1 : (rsCode == 1 || rsCode == 30) ? 0 : rsCode;
                        model.errorMessage = rsCode == 1 ? (await requestManager.GetResultMessageByRsCode(1)).FaMessage : model.errorMessage;
                        dispatcherMessage.EndPointResponse = ResultModel.Set(rsCode, model).ToJson();
                        dispatcherMessage.ContentType = "application/json";
                    }
                    else
                        CreateFailedResponse(dispatcherMessage, await requestManager.GetResultMessageByRsCode(0));

                    var transactionObj = new ChequeWithrawTransaction
                    {
                        TransactionCode = model.transactionCode,
                        ErrorMessage = model.errorMessage,
                        ErrorCode = model?.rsCode,
                        IsSuccess = rsCode == 1
                    };
                    var transaction = new Transaction<ChequeWithrawTransaction>(null, dispatcherMessage.ClientId, transactionObj, TransactionKind.ChequeWithrawReverse)
                    {
                        RsCode = rsCode,
                        ExtraData = dispatcherMessage.GetExtraValue<string>("TransactionCode")
                    };
                    dispatcherMessage.Transactions.Add(transaction);
                }
                catch (Exception ex)
                {
                    logger.MediatorOutFlowCatch(ex.Message, ex);
                    dispatcherMessage.StatusCode = HttpStatusCode.InternalServerError;
                    CreateFailedResponse(dispatcherMessage, await requestManager.GetResultMessageByRsCode(0));
                }
            }
        }
        private void CreateFailedResponse(DispatcherMessage dispatcherMessage, Message message)
        {
            dispatcherMessage.EndPointResponse = new
            {
                IsSuccess = false,
                Message = message.FaMessage,
                RsCode = 0,
            }.ToJson();
            dispatcherMessage.IsSuccessStatusCode = false;
            dispatcherMessage.FlowState = false;
            dispatcherMessage.ContentType = "application/json";
        }
    }
}
