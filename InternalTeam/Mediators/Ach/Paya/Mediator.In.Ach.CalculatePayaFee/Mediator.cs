using Mediator.In.Ach.CalculatePayaFee.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.In.Ach.CalculatePayaFee
{
    /// <summary>
    /// ESBDGT-793
    /// محاسبه کارمزد پایا
    /// </summary>
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();

                int totalCount = inputRequest.PodTransactionCount + inputRequest.NormalTransactionCount;

                if (totalCount != inputRequest.TotalTransactionCount)
                    throw new MediatorException("Normal And Pod Is Not equal With TotalTransactionCount", 0);


                var ceiling = dispatcherMessage.ApiOptions["ESB-In-BaseGroupPayaFee"].ToSafeInt();
                var maxDiscount = dispatcherMessage.ApiOptions["ESB-In-MaxDiscountPayaFee"].ToSafeInt();

                if (inputRequest.NormalTransactionCount > 0)
                {

                    decimal totalTransactionFee = ceiling * inputRequest.NormalTransactionCount;
                    if (inputRequest.DiscountPercent.GetValueOrDefault(0) > 0 && inputRequest.DiscountPercent.GetValueOrDefault(0) <= maxDiscount)
                        totalTransactionFee -= Convert.ToDecimal(totalTransactionFee * inputRequest.DiscountPercent / 100);

                    totalTransactionFee = Math.Round(totalTransactionFee, MidpointRounding.ToEven);

                    dispatcherMessage.EndPointResponse = new
                    {
                        IsSuccess = true,
                        RsCode = 1,
                        Message = "عملیات با موفقیت انجام شد",
                        ResultData = new
                        {
                            TotalFee = totalTransactionFee
                        }

                    }.ToJson();
                }
                else if (inputRequest.NormalTransactionCount == 0)
                {
                    dispatcherMessage.EndPointResponse = new
                    {
                        IsSuccess = true,
                        RsCode = 1,
                        Message = "عملیات با موفقیت انجام شد",
                        ResultData = new
                        {
                            TotalFee = 0
                        }

                    }.ToJson();
                }

                dispatcherMessage.ContentType = "application/json";
                dispatcherMessage.IsPreMediationStep = true;

            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch("InFlowException", ex);
                throw new MediatorException("InFlowException", 0);
            }
        }

        //public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        //{
        //    try
        //    {
        //        var response = dispatcherMessage.EndPointResponse.JsonDeserialize<ResponseModel>();

        //        if (response.RsCode == 1 && response.IsSuccess)
        //        {
        //            var message = await requestManager.GetResultMessageByRsCode(response.RsCode);
        //            message.FaMessage = string.IsNullOrEmpty(response.Message) ? message.FaMessage : response.Message;
        //            dispatcherMessage.EndPointResponse = ResultModel.Create(response, message);

        //        }
        //        else
        //        {
        //            var message = await requestManager.GetResultMessageByRsCode(response.RsCode);
        //            message.FaMessage = string.IsNullOrEmpty(response.Message) ? message.FaMessage : response.Message;
        //            dispatcherMessage.EndPointResponse = ResultModel.Create(response, message);

        //        }
        //        dispatcherMessage.ContentType = "application/json";

        //    }
        //    catch (Exception ex)
        //    {
        //        logger.MediatorInFlowCatch("OutFlowException", ex);
        //        throw new MediatorException("OutFlowException", 0);
        //    }
        //}
    }
}
