using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Linq;
using ServiceBus.ApiGateway.Core.Business.Enums;
using System.Net;
 

namespace Mediator.Hamyari.GetRequestDeposit
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {

            var requestItem = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();
            dispatcherMessage.RequestHeaders.Add("ClientIP", new string[] { dispatcherMessage.ClientIp });

            dispatcherMessage.EndPointModel.QueryStrings = new Dictionary<string, string>() {
                {"serialNumber", requestItem.SerialNumber}};

            dispatcherMessage.HttpMethod = HttpMethodType.Get;
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            string endpointResponse;
            try
            {
                if (dispatcherMessage.StatusCode == HttpStatusCode.OK)
                {
                    var response = dispatcherMessage.EndPointResponse.JsonDeserialize<SuccessResponseModel>();
                    var message = await requestManager.GetResultMessageByRsCode(1);
                    endpointResponse = SetSuccessResult(message, response);
                }
                else
                {
                    var response = dispatcherMessage.EndPointResponse.JsonDeserialize<ErrorResult>();
                    var message = await requestManager.GetThirdPartyResultMessages("Hamyari", response.ErrorCode.ToString());
                    endpointResponse = SetErrorResult(message, response.Message);
                }

            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException("CastingExcception", 0);
            }

            dispatcherMessage.EndPointResponse = endpointResponse;
            dispatcherMessage.StatusCode = HttpStatusCode.OK;
            dispatcherMessage.ContentType = "application/json";
        }
        public string SetSuccessResult(Message message, SuccessResponseModel responseModel)
        {
            return new ResultModel
            {
                IsSuccess = true,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ResultData = new Resultdata
                {
                    Customers = responseModel.customers.SelectMany(ctm => new List<ResultCustomer>
                    {
                    new ResultCustomer
                    {
                        Name = ctm.name ,
                        Number = ctm.number
                    }
                    }).ToArray(),
                    NoeHesab = MaResponseClassToResultClass(responseModel.noeHesab),
                    NewDepositNumber = responseModel.sepordehJadid,
                    Amount = responseModel.amount,
                    DepositNumber = responseModel.hesabeBardashteMablagheEftetah,
                    State = responseModel.state,
                    CreateTime = responseModel.createTime,
                    StateTime = responseModel.stateTime,
                    Comment = responseModel.comment,
                    AgentBranchCode = responseModel.agentBranchCode,
                    SerialNumber = responseModel.serialNumber,
                    CreatorPanelType =  responseModel.creatorPanelType,
                    ApproverSupervisor = MaResponseClassToResultClass(responseModel.approverSupervisor),
                    Project = MaResponseClassToResultClass(responseModel.project),
                    Banker = MaResponseClassToResultClass(responseModel.banker),
                    CreatorKanon = MaResponseClassToResultClass(responseModel.creatorKanon),
                    CreatorHamyar = MaResponseClassToResultClass(responseModel.creatorHamyar),
                    ReferenceKanon = MaResponseClassToResultClass(responseModel.referenceKanon),
                    ReferenceHamyar = MaResponseClassToResultClass(responseModel.referenceHamyar),
                    RequestVersion = responseModel.requestVersion,

                    CommentForCustomer = responseModel.commentForCustomer,
                    CreatorDesk = MaResponseClassToResultClass( responseModel.creatorDesk),
                    ReferenceDesk = MaResponseClassToResultClass(responseModel.referenceDesk),
                    IncapableWithdrawToolsTypes = responseModel.incapableWithdrawToolsTypes,
                    IncapableCustomerModels = responseModel.incapableCustomerModels?.Select(x=> new IncapableCustomer 
                    { Name = x.name,
                     Number = x.number,
                    Portion = x.portion,
                    RelationType = x.relationType
                    }).ToList()
                }
            }.ToJson();
        }
        public BaseResultClass MaResponseClassToResultClass(BaseClass baseClass)
        {
           if( baseClass==null) return null;
            else
            return new BaseResultClass
            {
                Code = baseClass.code,
                Name = baseClass.name,
                Status = baseClass.status,
            };
        }
        public string SetErrorResult(Message message, string errorMessage)
        {
            return new
            {
                IsSuccess = false,
                message.RsCode,
                Message = errorMessage
            }.ToJson();
        }

    }
}
