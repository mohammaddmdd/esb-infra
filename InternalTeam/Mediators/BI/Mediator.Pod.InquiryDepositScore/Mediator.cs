using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using System.Linq;
using ServiceBus.ApiGateway.Core.Business.Models;
using System;
using ServiceBus.ApiGateway.Core.Business.Options;

namespace Mediator.Pod.InquiryDepositScore
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var model = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();
                if (IsBadRequest(model))
                {
                    var message = await requestManager.GetResultMessageByRsCode(1038);
                    dispatcherMessage.EndPointResponse = SetUnSuccessResult(message.FaMessage, message.RsCode);
                    return;
                }
                dispatcherMessage.EndPointModel.EndPointUri += dispatcherMessage.ApiOptions["DepositScoreReportKey"];

                dispatcherMessage.EndPointModel.QueryStrings = new Dictionary<string, string>
                {
                   {"v_from_date_v",model.FromDate},
                   {"v_to_date_v", model.ToDate},
                   {"v_customer_number_v",model.CustomerNumber},
                   {"v_contain_block_amount_v", model.ConsideredBlockAmount.ToString() },
                   {"v_base_calc_amout_v", model.MinAmount.ToString("#") }
                };
                if (!string.IsNullOrEmpty(model.DepositNumber))
                    dispatcherMessage.EndPointModel.QueryStrings.Add("v_deposit_number_v", model.DepositNumber);

                dispatcherMessage.HttpMethod = HttpMethodType.Get;
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }

        private bool IsBadRequest(RequestModel model)
        {
            try
            {
                var fromDate = PersianDateTimeHelper.ParseShort(model.FromDate).ToDateTime();
                var toDate = PersianDateTimeHelper.ParseShort(model.ToDate).ToDateTime();
                if (toDate.Date < fromDate.Date)
                    return true;
            }
            catch
            {
                return true;
            }
            return model.MinAmount != Math.Floor(model.MinAmount) || (model.ConsideredBlockAmount != 0 && model.ConsideredBlockAmount != 1);
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                string result;
                if (dispatcherMessage.IsSuccessStatusCode)
                {
                    var model = dispatcherMessage.EndPointResponse.JsonDeserialize<ResponseModel>();
                    Message message;
                    if (model.Report.Any())
                        message = await requestManager.GetResultMessageByRsCode(1);
                    else
                        message = await requestManager.GetResultMessageByRsCode(1016);

                    result = SetSuccessResult(message, model.Report);
                }
                else
                {
                    var message = await requestManager.GetResultMessageByRsCode(0);
                    result = SetUnSuccessResult(message.FaMessage, message.RsCode);
                }

                dispatcherMessage.EndPointResponse = result;
                dispatcherMessage.ContentType = "application/json";
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }
        private static string SetSuccessResult(Message message, List<Report> reports)
        {
            return new
            {
                IsSuccess = true,
                message.RsCode,
                Message = message.FaMessage,
                ResultData = reports.Select(data => new
                {
                    DepositScore = data.DataDataSource_SCORE,
                    DepositNumber = data.DataDataSource_DEPOSIT_NUMBER,
                    DepositType = data.DataDataSource_DEPOSIT_TYPE_NAME,
                    DepositState = data.DataDataSource_DEPOSIT_STATUS,
                    DepositClosingDate = data.DataDataSource_DEPOSIT_CLOSE_DATE,
                    CustomerNumber = data.DataDataSource_CUSTOMER_NUMBER,
                    StatusId = data.DataDataSource_STATUS_ID,
                    DepositTypeCode = data.DataDataSource_DEPOSITTYPE_NUMBER,

                })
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
