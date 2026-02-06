using Mediator.In.Core.IssueDocument.Start.Models;
using Mediator.In.Core.IssueDocument.Start.Validator;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Mediator.In.Core.IssueDocument.Start
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();
                CommonHelper.ValidateIsDebtor(inputRequestModel, dispatcherMessage);
                bool isPod;

                //if (inputRequestModel.Creditors != null && inputRequestModel.Creditors.Any())
                //{
                //    var oldPattern = CommonHelper.CreateOldPattern(inputRequestModel);
                //    dispatcherMessage.SetExtraValue("IssueModel", oldPattern.ToJson());
                //}

                if (!string.IsNullOrEmpty(inputRequestModel?.IsPod.ToString()))
                {
                    isPod = inputRequestModel.IsPod.ToSafeBool();
                    CommonHelper.DestinationMediator(inputRequestModel.IsPod, dispatcherMessage, logger, inputRequestModel);
                }
                else
                {
                    isPod = CommonHelper.CheckIsPod(dispatcherMessage, inputRequestModel, logger);
                    CommonHelper.DestinationMediator(isPod, dispatcherMessage, logger, inputRequestModel);
                }

                if (isPod)
                {
                    CommonHelper.ValidateAccountNumber(inputRequestModel);
                    CommonHelper.ValidateAmount(inputRequestModel);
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

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();
                var response = (dispatcherMessage.EndPointResponse?.JsonDeserialize<ResponseModel>()) ?? throw new MediatorException("Digital response is null", 0);
                if (response.IsSuccess)
                {
                    dispatcherMessage.EndPointResponse = ResultModel.Create(response.Message, response.RsCode, response.IsSuccess, response.ResultData.Result.TransactionId, null, false, null);
                }
                else if (response.ErrorList != null && response.ErrorList.Any())
                    dispatcherMessage.EndPointResponse = ResultModel.CreateValidationError(response, inputRequestModel);
                else
                    dispatcherMessage.EndPointResponse = ResultModel.Create(response.Message, response.RsCode, response.IsSuccess, inputRequestModel.TransactionId, null, false, null);

                dispatcherMessage.ContentType = "application/json";
                dispatcherMessage.FlowState = false;
            }
            catch (Exception exception)
            {
                logger.MediatorOutFlowCatch("OutFlowException", exception);
                throw new MediatorException("OutFlowException", 0);
            }
        }
    }
}