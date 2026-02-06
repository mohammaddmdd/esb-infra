using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Enums;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using ServiceBus.ApiGateway.Core.Business.Models;
using System;
using Mediator.Pod.GetBranchDebit.Helpers;

namespace Mediator.Pod.GetBranchDebit
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var requestContent = Encoding.UTF8.GetString(dispatcherMessage.BodyBytes);
            var model = requestContent.JsonDeserialize<RequestModel>();

            if (IsBadRequest(model))
            {
                var message = await requestManager.GetResultMessageByRsCode(1038);
                dispatcherMessage.EndPointResponse = SetUnSuccessResult(message.FaMessage, message.RsCode);
            }
            else
            {
                var requestModel = new
                {
                    BILL_IDENTIFIER = model.BillIdentifier,
                    MobileNo = model.MobileNumber
                };

                var mediatorOptions = await requestManager.GetMediatorServiceOptions();

                var debitApiKey = CommonHelper.GetConfig(dispatcherMessage,logger, "BranchDebitApiKey");
                var branchDebitApiKey = !string.IsNullOrWhiteSpace(debitApiKey) ? debitApiKey : mediatorOptions["BranchDebitApiKey"];

                var pid = CommonHelper.GetConfig(dispatcherMessage, logger, "BranchDebitProductId");
                var getBranchDebitProductId = !string.IsNullOrWhiteSpace(pid) ? pid : "41056";
                
                var token = CommonHelper.GetConfig(dispatcherMessage, logger, "PodToken");
                var podToken = !string.IsNullOrWhiteSpace(token) ? token : mediatorOptions["PodToken"];

                if (!dispatcherMessage.RequestHeaders.ContainsKey("_token_"))
                    dispatcherMessage.RequestHeaders.Add("_token_", new string[] { podToken });
                else
                    dispatcherMessage.RequestHeaders["_token_"] = new string[] { podToken };

                if (!dispatcherMessage.RequestHeaders.ContainsKey("_token_issuer_"))
                    dispatcherMessage.RequestHeaders.Add("_token_issuer_", new string[] { "1" });
                else
                    dispatcherMessage.RequestHeaders["_token_issuer_"] = new string[] { "1" };

                dispatcherMessage.UrlEncodeParams = new List<KeyValuePair<string, string>>
                    {
                         new KeyValuePair<string, string>("scProductId", getBranchDebitProductId),
                         new KeyValuePair<string, string>("scApiKey", branchDebitApiKey),
                         new KeyValuePair<string, string>("body", requestModel.ToJson())
                    };
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.ContentType = "application/x-www-form-urlencoded";
            }
        }

        private bool IsBadRequest(RequestModel model)
        {
            return model.BillIdentifier.Length > 13 || model.MobileNumber.Length < 11;
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            string result;
            var model = dispatcherMessage.EndPointResponse.JsonDeserialize<ResponseModel>();

            if (model.result != null && model.hasError.ToLower() != "true")
            {
                var branchDebitModel = model.result?.result.JsonDeserialize<BranchDebitModel>();
                if (branchDebitModel.status == "200")
                {
                    if (branchDebitModel.data.payment_identifier.Length < 6)
                    {
                        var message = await requestManager.GetResultMessageByRsCode(1763);
                        result = SetUnSuccessResult(message.FaMessage, message.RsCode);
                    }
                    else
                    {
                        var message = await requestManager.GetResultMessageByRsCode(1);
                        result = SetSuccessResult(message, branchDebitModel.data);
                    }
                }
                else
                {
                    var message = await requestManager.GetThirdPartyResultMessages("Pod", branchDebitModel.error.First().errorCode);
                    var errorMessage = string.IsNullOrEmpty(branchDebitModel.error.FirstOrDefault().errorMsg) ? branchDebitModel.message : branchDebitModel.error.FirstOrDefault().errorMsg;
                    result = SetUnSuccessResult(errorMessage, message.RsCode);
                }
            }
            else
            {
                var message = await requestManager.GetThirdPartyResultMessages("Pod", model.errorCode);
                result = SetUnSuccessResult(model.message, message.RsCode);
            }

            dispatcherMessage.EndPointResponse = result;
            dispatcherMessage.ContentType = "application/json";
        }
        private static string SetSuccessResult(Message message, Data data)
        {
            return new
            {
                IsSuccess = true,
                message.RsCode,
                Message = message.FaMessage,
                BillIdentifier = data.bill_identifier,
                LastReadDate = data.last_read_date.ToSafeString().Replace("-", "/").Replace("T", " ").Replace("Z", ""),
                OtherAccountDebt = data.other_account_debt,
                PaymentDeadLine = data.payment_dead_line.ToSafeString().Replace("-", "/").Replace("T", " ").Replace("Z", ""),
                PaymentIdentifier = data.payment_identifier,
                TotalBillDebt = data.total_bill_debt,
                TotalRegisterDebt = data.total_register_debt
            }.ToJson();
        }
        private string SetUnSuccessResult(string message, int rsCode)
        {
            return new
            {
                IsSuccess = false,
                RsCode = rsCode,
                Message = message
            }.ToJson();
        }
    }
}
