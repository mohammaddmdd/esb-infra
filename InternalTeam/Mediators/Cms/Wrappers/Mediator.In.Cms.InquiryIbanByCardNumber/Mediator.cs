using Mediator.In.Cms.InquiryIbanByCardNumber.Models;
using Mediator.In.Cms.InquiryIbanByCardNumber.Models.InquiryPodAccountModels;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Mediator.In.Cms.InquiryIbanByCardNumber
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var isPod = dispatcherMessage.GetExtraValue<bool>("IsPod");
                ResponseModel responseModel = new ResponseModel();
                if (!isPod)
                {

                    responseModel.AccountStatus = new AccountStatus();
                    responseModel.MainAccountNumber = dispatcherMessage.GetExtraValue<string>("MainAccountNumber");

                    var accountInfoResponse = dispatcherMessage.GetExtraValue<string>("AccountInfoResponse");
                    if (!string.IsNullOrEmpty(accountInfoResponse) && !string.IsNullOrEmpty(responseModel.MainAccountNumber))
                    {
                        var accountInfo = accountInfoResponse.JsonDeserialize<AccountInfoResponseModel>();
                        if (accountInfo.IsSuccess)
                        {
                            responseModel.Iban = accountInfo?.ResultData?.Iban;
                            responseModel.AccountStatus.Code = accountInfo?.ResultData?.AccountStatus?.Code;
                            responseModel.AccountStatus.Name = accountInfo?.ResultData?.AccountStatus?.Name;
                            responseModel.AccountStatus.Description = accountInfo?.ResultData?.AccountStatus?.Description;

                            var message = await requestManager.GetResultMessageByRsCode(1);
                            dispatcherMessage.EndPointResponse = ResultModel.Create(message, responseModel);
                        }
                        else
                        {
                            var message = await requestManager.GetResultMessageByRsCode(accountInfo.RsCode);
                            dispatcherMessage.EndPointResponse = ResultModel.Create(message);
                        }
                    }
                    else
                    {
                        var message = await requestManager.GetResultMessageByRsCode(0);
                        dispatcherMessage.EndPointResponse = ResultModel.Create(message);
                    }
                    dispatcherMessage.HttpMethod = HttpMethodType.Post;
                    dispatcherMessage.ContentType = "application/json";
                }
                else
                {
                    var accountInfoResponse = dispatcherMessage.GetExtraValue<string>("RESPONSE-MEDIATOR.EX.POD.INQUIRYPODACCOUNT");
                    if (!string.IsNullOrEmpty(accountInfoResponse))
                    {
                        var accountInfo = accountInfoResponse.JsonDeserialize<Result>();
                        if (accountInfo.IsSuccess)
                        {
                            responseModel.Iban = accountInfo?.ResultData?.PodAccount?.Sheba;
                            responseModel.MainAccountNumber = accountInfo?.ResultData?.PodAccount?.DepositAccountNumber;

                            responseModel.AccountStatus = new AccountStatus()
                            {
                                Code = null,
                                Name = accountInfo?.ResultData?.PodAccount?.AccountState,
                                Description = null
                            };

                            var message = await requestManager.GetResultMessageByRsCode(1);
                            dispatcherMessage.EndPointResponse = ResultModel.Create(message, responseModel);
                        }
                        else
                        {
                            var message = await requestManager.GetResultMessageByRsCode(accountInfo.RsCode);
                            dispatcherMessage.EndPointResponse = ResultModel.Create(message);
                        }
                    }
                    else
                    {
                        var message = await requestManager.GetResultMessageByRsCode(0);
                        dispatcherMessage.EndPointResponse = ResultModel.Create(message);
                    }
                    dispatcherMessage.HttpMethod = HttpMethodType.Post;
                    dispatcherMessage.ContentType = "application/json";
                }
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception exception)
            {
                logger.MediatorInFlowCatch("InFlowException", exception);
                throw new MediatorException("InFlowException", 0);
            }
        }
    }
}
