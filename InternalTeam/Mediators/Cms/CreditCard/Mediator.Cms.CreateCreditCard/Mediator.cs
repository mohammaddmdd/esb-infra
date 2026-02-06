using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System.Threading.Tasks;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace Mediator.Cms.CreateCreditCard
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var model = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<Request>();

                var (isBadrequest, rsCode) = model.ValidateRequestModel(model);
                if (isBadrequest)
                {
                    var message = await requestManager.GetResultMessageByRsCode(rsCode);
                    throw new MediatorException(message.FaMessage, message.RsCode);
                }

                var username = dispatcherMessage.ApiOptions["CMSHttpUsername"];
                var password = dispatcherMessage.ApiOptions["CMSHttpPassword"];

                var guarantorCustomerNumbers = model.GuarantorCustomerNumbers.IsListHasValue() ? string.Join("&guarantorCustomerNumbers=", model.GuarantorCustomerNumbers) : "";
                var guaranteeSerialNumbers = model.GuaranteeSerialNumbers.IsListHasValue() ? string.Join("&guaranteeSerialNumbers=", model.GuaranteeSerialNumbers) : "";
                var usedCosts = model.UsedCosts.IsListHasValue() ? string.Join("&usedCosts=", model.UsedCosts) : "";
                var isForOthers = model.IsForOthers.IsListHasValue() ? string.Join("&isForOthers=", model.IsForOthers) : "";

                dispatcherMessage.EndPointModel.QueryStrings = new Dictionary<string, string>
                {
                       {"serviceName","registerCardAccountRequest"},
                       {"userName", username},
                       {"password",password},
                       {"customerNumber", model.CustomerNumber},
                       {"depositNumber", model.DepositNumber.ToSafeString()},
                       {"cardAccountGroupCode", model.CardAccountGroupCode},
                       {"cardGroupCode", model.CardGroupCode},
                       {"creditLimit", model.CreditLimit.ToString()},
                       {"branchCode", model.BranchCode},
                       {"feePayType", model.FeePayType.ToString()},
                       {"stampCount", model.StampCount.ToSafeString()},
                       {"requestType", model.RequestType.ToString()}
                };

                if (!string.IsNullOrEmpty(guarantorCustomerNumbers))
                    dispatcherMessage.EndPointModel.QueryStrings.Add("guarantorCustomerNumbers", guarantorCustomerNumbers);
                if (!string.IsNullOrEmpty(guaranteeSerialNumbers))
                {
                    dispatcherMessage.EndPointModel.QueryStrings.Add("guaranteeSerialNumbers", guaranteeSerialNumbers);
                    dispatcherMessage.EndPointModel.QueryStrings.Add("usedCosts", usedCosts);
                    dispatcherMessage.EndPointModel.QueryStrings.Add("isForOthers", isForOthers);
                }

                if (model.GrantInterestRate.HasValue)
                {
                    dispatcherMessage.EndPointModel.QueryStrings.Add("grantInterestRate", model.GrantInterestRate.ToString());
                }
                if (model.GrantInstallmentsCounts.HasValue)
                {
                    dispatcherMessage.EndPointModel.QueryStrings.Add("grantInstallmentsCounts", model.GrantInstallmentsCounts.ToString());
                }
                if (model.AutoDebitPayment.HasValue)
                {
                    dispatcherMessage.EndPointModel.QueryStrings.Add("adjustAutoDebitPayment", model.AutoDebitPayment.ToString());
                }

                dispatcherMessage.HttpMethod = HttpMethodType.Get;
                dispatcherMessage.ContentType = "text/plain";
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, ex.Message);
                throw new MediatorException(ex.Message, 0);
            }
        }


        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var responseModel = await dispatcherMessage.EndPointResponse.XmlDeserialize<ResponseVO>();
                var message = await requestManager.GetMessageWithCmsResponse(responseModel.RsCode, responseModel.InputData);

                if (message.RsCode == 1)
                    dispatcherMessage.EndPointResponse = SetResponse(message.RsCode, message.FaMessage, true);
                else
                    dispatcherMessage.EndPointResponse = SetResponse(message.RsCode, responseModel.Message, false);

            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, ex.Message);
                throw new MediatorException(ex.Message, 0);
            }
        }

        private string SetResponse(int rsCode, string responseMessage, bool isSuccess)
        {
            return new
            {
                IsSuccess = isSuccess,
                RsCode = rsCode,
                Message = responseMessage
            }.ToJson();
        }
    }
}
