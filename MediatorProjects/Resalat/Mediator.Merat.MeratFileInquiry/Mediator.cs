using Microsoft.Extensions.Logging;
using Newtonsoft.Json.Linq;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using model = ServiceBus.ApiGateway.Core.Business.Models;


namespace Mediator.Merat.MeratFileInquiry
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var requestItem = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();

            if (IsBadRequest(requestItem))
            {
                var message = await requestManager.GetResultMessageByRsCode(1038);
                throw new MediatorException(message.FaMessage, message.RsCode);
            }
            var options = await requestManager.GetMediatorServiceOptions();
            var userName = options["MeratUserName"];
            var password = options["MeratPassword"];

            dispatcherMessage.RequestHeaders.Add("user", new string[] { userName });
            dispatcherMessage.RequestHeaders.Add("pass", new string[] { password });
            dispatcherMessage.EndPointModel.QueryStrings = new Dictionary<string, string>
            {
                { "nationalCode" , requestItem.NationalId }
            };
            dispatcherMessage.HttpMethod = HttpMethodType.Get;
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            string endpointResponse;
            try
            {
                var model = dispatcherMessage.EndPointResponse.JsonDeserialize<ResponseModel>();

                if (model.data != null && model.meta != null)
                {


                    if (model.data.result?.message != null)
                    {
                        var message = await requestManager.GetResultMessageByRsCode(1016);
                        endpointResponse = new ResultModel
                        {
                            IsSuccess = true,
                            RsCode = 1,
                            Message = message.FaMessage
                        }.ToJson();
                    }
                    else
                    {
                        if (model.data.result.cheque is JArray)
                            model.data.result.cheque = null;
                        else
                            model.data.result.cheque = model.data.result.cheque.ToString().JsonDeserialize<Cheque>();

                        var message = await requestManager.GetResultMessageByRsCode(1);
                        endpointResponse = SetSuccessResult(message, model);
                    }
                }
                else
                {
                    var message = await requestManager.GetResultMessageByRsCode(0);
                    endpointResponse = new
                    {
                        IsSuccess = false,
                        message.RsCode,
                        Message = model.error.message.fa
                    }.ToJson();
                }
            }
            catch (Exception ex)
            {
                var msg = await requestManager.GetResultMessageByRsCode(0);
                logger.MediatorOutFlowCatch("error in outflow", ex);
                throw new MediatorException(msg.FaMessage, msg.RsCode);
            }

            dispatcherMessage.EndPointResponse = endpointResponse;
            dispatcherMessage.ContentType = "application/json";
        }

        private bool IsBadRequest(RequestModel model)
        {
            return model.NationalId.Length != 10;
        }

        private string SetSuccessResult(model.Message message, ResponseModel responseModel)
        {
            var cheque = (Cheque)responseModel.data.result.cheque;
            return new ResultModel
            {
                IsSuccess = true,
                RsCode = message.RsCode,
                Message = message.FaMessage,
                ResultData = new ResultData
                {
                    Date = responseModel.meta.shamsiDate,
                    MeratFileInformation = new MeratFileInformation
                    {
                        Name = responseModel.data.result.merat.NAME,
                        LastName = responseModel.data.result.merat.FAMILY_NAME,
                        DebitCelling = responseModel.data.result.merat.DEBT_CEILING,
                        NationalId = responseModel.data.result.merat.NATIONAL_CODE,
                        CommitmentCelling = responseModel.data.result.merat.COMMITMENT_CEILING.ToSafeString(),
                        FileNumber = responseModel.data.result.merat.NEW_SHOMARE_PARVANDE.ToSafeString(),
                        ExpireDate = responseModel.data.result.merat.EXPIRE_DATE,
                        RemainDebitCelling = responseModel.data.result.merat.REMAIN_DEBT_CEILING,
                        RepyMonthlyInstallment = responseModel.data.result.merat.REPAY_MONTHLY_INSTALLMENT,
                    },
                    ChequeInformationList = cheque?.chequeList?.Select(q => new ChequeInformation
                    {
                        ChequeId = q.chequeId,
                        BankCode = q.bankCode,
                        BranchCode = q.branchCode,
                        BankBranch = q.bankBranch,
                        AccountNumber = q.accountNumber,
                        ChequeNumber = q.chequeNumber,
                        AmountCheque = q.amountCheque,
                        DateCheque = q.dateCheque,
                        DateBackCheque = q.dateBackCheque,
                    }).ToList(),
                    FacilityInformation = new FacilityInformation
                    {
                        TotalRemainedMashkuk = responseModel.data.result.tas.totalRemainedMashkuk,
                        TotalRemainedSarResid = responseModel.data.result.tas.totalRemainedSarResid,
                        TotalRemainedMoavagh = responseModel.data.result.tas.totalRemainedMoavagh,
                    }
                }
            }.ToJson();

        }
    }
}
