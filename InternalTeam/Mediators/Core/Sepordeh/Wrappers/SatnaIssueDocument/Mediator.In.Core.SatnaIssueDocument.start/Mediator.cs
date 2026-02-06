using Mediator.In.Core.SatnaIssueDocument.start.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.In.Core.SatnaIssueDocument.start
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();


                var billnumber = inputRequestModel.DocumentItem.Where(b => b.DocumentItemType.ToUpper() == "DEPOSIT" && !string.IsNullOrEmpty(b.BillNumber)).Select(i => i.BillNumber?.Trim()).ToList();
                if (billnumber.AnyNotNull())
                    dispatcherMessage.SecondaryBodyBytes = GetDepositNumberByIbanRequestModel.CreateGetIbanRequest(inputRequestModel).ToJson().ConvertToBytes();
                else
                {
                    dispatcherMessage.MediatorIndex++;
                    dispatcherMessage.IsPreMediationStep = true;


                    inputRequestModel.DocumentItem.Where(b => b.DocumentItemType.ToUpper() != "DEPOSIT" && !string.IsNullOrEmpty(b.BillNumber))
                        .ToList().ForEach(t => t.BillNumber = "*" + t.BillNumber);

                    dispatcherMessage.SetExtraValue("IssueModel", inputRequestModel.ToJson());
                }

                if (inputRequestModel.IsOutgoingRequest.ToSafeBool())
                    dispatcherMessage.Irreversible = !inputRequestModel.Reversible;
                else
                    dispatcherMessage.Irreversible = true;

                dispatcherMessage.ContentType = "application/json";
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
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
                var responseModel = dispatcherMessage.EndPointResponse.JsonDeserialize<GenerateBillSerialNumber>();
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();
                var items = inputRequest.DocumentItem.Where(t => t.DocumentItemType.ToUpper() == "DEPOSIT" && !string.IsNullOrEmpty(t.BillNumber)).ToList();

                for (int i = 0; i < items.Count; i++)
                {
                    if (responseModel != null && responseModel.IsSuccess && responseModel.ResultData[i].IsSuccess)
                        inputRequest.DocumentItem.First(t => t == items[i]).BillNumber = responseModel.ResultData[i].ResultData.SerialNumber;

                    else

                        inputRequest.DocumentItem.First(t => t == items[i]).BillNumber = "*" + inputRequest.DocumentItem.First(t => t == items[i])?.BillNumber;
                }

                inputRequest.DocumentItem.Where(b => b.DocumentItemType.ToUpper() != "DEPOSIT" && !string.IsNullOrEmpty(b.BillNumber))
                       .ToList().ForEach(t => t.BillNumber = "*" + t.BillNumber);

                dispatcherMessage.FlowState = true;
                dispatcherMessage.SetExtraValue("IssueModel", inputRequest.ToJson());
                dispatcherMessage.ContentType = "application/json";
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch("OutFlowException", ex);
                throw new MediatorException("OutFlowException", 0);
            }
        }
    }
}
