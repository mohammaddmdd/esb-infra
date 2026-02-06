using Microsoft.Extensions.Logging;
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
using System.Linq;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using Mediator.Pol.PolPaymentOrder.Models;


//ESBEX-3615
namespace Mediator.Pol.PolPaymentOrder
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                inputRequest.Validate();
                var tid = await CreateTransactionAsync(dispatcherMessage, inputRequest);

                var reqDictionary = new Dictionary<string, string>()
                {
                    {"serviceName", "polPaymentOrder"},
                    {"userName", dispatcherMessage.ApiOptions["CMSHttpUsername"]},
                    {"password", dispatcherMessage.ApiOptions["CMSHttpPassword"]},
                    {"transactionId", tid}
                };

                inputRequest.AddPropertiesAsDictionary(reqDictionary);

                dispatcherMessage.EndPointModel.QueryStrings = reqDictionary;
                dispatcherMessage.HttpMethod = HttpMethodType.Get;
                dispatcherMessage.ContentType = "text/plain";

            }
            catch (MediatorException e)
            {
                throw;
            }
            catch (Exception e)
            {
                logger.MediatorInFlowCatch(e.Message, e);
                throw new MediatorException(e.Message, 0);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var response = await dispatcherMessage.EndPointResponse.XmlDeserialize<Response>();

                var message = await requestManager.GetMessageWithCmsResponse(response.RsCode, response.InputData);
                message.FaMessage = message.RsCode == 1 || string.IsNullOrEmpty(response.Message) ? message.FaMessage : response.Message;

                if (message.RsCode == 1)
                    dispatcherMessage.EndPointResponse = SuccessResult.Create(message, response).ToJson();
                else
                {
                    if (dispatcherMessage.ApiOptions.TryGetValue("Ex-PolPaymentOrder-CmsMsgMappings", out var strCmsMsgMappings) && !string.IsNullOrWhiteSpace(strCmsMsgMappings))
                    {
                        message.FaMessage = ToPersianString(message.FaMessage);
                        var cmsMsgMappings = ToPersianString(strCmsMsgMappings)
                                  .SplitString(";").Select(c => c.SplitString(":"))
                                  .ToDictionary(key => key[0], val => val[1]);

                        foreach (var item in cmsMsgMappings)
                        {
                            if (message.FaMessage.IndexOf(item.Key) >= 0)
                            {
                                message.FaMessage = message.FaMessage.Replace(item.Key, item.Value);
                                break;
                            }
                        }
                    }
                    dispatcherMessage.EndPointResponse = FailedResult.Create(message).ToJson();
                }

                dispatcherMessage.ContentType = "application/json";
                UpdateTransaction(dispatcherMessage, response, message);
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }

        private async Task<string> CreateTransactionAsync(DispatcherMessage dispatcherMessage, InputRequest request)
        {
            var getTransaction = await dispatcherMessage.GetTransactionIdVer02(request.TransactionId);
            if (!getTransaction.IsSuccess)
                throw new MediatorException("Check Input Tid Or BTM", 1038, new List<ErrorItem>() { new ErrorItemWithValue() { Code = getTransaction.RsCode, ParamName = "TransactionId", ParamPath = "TransactionId", Values = new List<object> { request.TransactionId } } });

            var transactionObject = PolPaymentTransaction.Set(request);
            var transaction = new Transaction<PolPaymentTransaction>(getTransaction.TransactionId, dispatcherMessage.ClientId, transactionObject, TransactionKind.PolPaymentOrder);
            dispatcherMessage.Transactions.Add(transaction);
            return getTransaction.TransactionId;
        }

        private void UpdateTransaction(DispatcherMessage dispatcherMessage, Response response, Message message)
        {
            var transaction = dispatcherMessage.Transactions.Last();
            transaction.RsCode = message.RsCode;

            var transactionObject = (PolPaymentTransaction)transaction.TransactionObject;
            transactionObject.ErrorCode = $"{response.RsCode}-{response.InputData}";
            transactionObject.ReferenceNumber = response.ReferenceNumber;
            transactionObject.IsSuccess = message.RsCode == 1;
            transactionObject.Message = message.FaMessage;
        }

        private string ToPersianString(string text)
        {
            var dic = new Dictionary<string, string>() {

                { "ك", "ک" },
                { "دِ", "د" },
                { "بِ", "ب" },
                { "زِ", "ز" },
                { "ذِ", "ذ" },
                { "شِ", "ش" },
                { "سِ", "س" },
                { "ى", "ی" },
                { "ي", "ی" },
                { "١", "۱" },
                { "٢", "۲" },
                { "٣", "۳" },
                { "٤", "۴" },
                { "٥", "۵" },
                { "٦", "۶" },
                { "٧", "۷" },
                { "٨", "۸" },
                { "٩", "۹" },
                { "٠", "۰" }
            };

            foreach (var item in dic)
                text = text.Replace(item.Key, item.Value);

            return text?.Trim();
        }
    }
}
