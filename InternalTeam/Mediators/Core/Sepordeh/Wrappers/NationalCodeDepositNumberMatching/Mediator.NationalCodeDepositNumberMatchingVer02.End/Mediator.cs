using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using System;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.NationalCodeDepositNumberMatchingVer02.End
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var accountInfoResponse = dispatcherMessage.GetExtraValue<string>("AccountInfoResponse");
            try
            {
                if (!string.IsNullOrEmpty(accountInfoResponse))
                {
                    var accountInfo = accountInfoResponse.JsonDeserialize<AccountInfoResponseModel>();

                    if (accountInfo.IsSuccess)
                    {
                        var message = await requestManager.GetResultMessageByRsCode(1);
                        dispatcherMessage.EndPointResponse = new
                        {
                            IsSuccess = true,
                            message.RsCode,
                            Message = message.FaMessage,
                            ResultData = new
                            {
                                accountInfo.ResultData.CreateBranchCode,
                                accountInfo.ResultData.TrusteeBranchCode
                            }
                        }.ToJson();
                    }
                    else
                        dispatcherMessage.EndPointResponse = SetUnsuccessResponse(accountInfo.RsCode, accountInfo.Message);
                }
                else
                {
                    logger.MediatorInFlowCatch("extraValueIsEmpty");
                    var message = await requestManager.GetResultMessageByRsCode(0);
                    dispatcherMessage.EndPointResponse = SetUnsuccessResponse(message.RsCode, message.FaMessage);
                }
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException("DeserializeErr", 0);
            }
        }

        private string SetUnsuccessResponse(int rsCode, string message)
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
