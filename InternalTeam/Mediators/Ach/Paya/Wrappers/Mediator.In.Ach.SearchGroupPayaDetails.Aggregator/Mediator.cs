using Mediator.In.Ach.SearchGroupPayaDetails.Aggregator.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.In.Ach.SearchGroupPayaDetails.Aggregator
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var aggregateResultData = new ResultDataModel { SearchGroupPaya = new List<ResultSearchGroupPaya>() };
                var responseSearchGroupPayaDetailsFromCore = dispatcherMessage.GetExtraValue<string>($"RESPONSE-Mediator.In.Ach.SearchGroupPayaDetailsFromCore".ToUpper());
                if (!string.IsNullOrEmpty(responseSearchGroupPayaDetailsFromCore))
                {
                    var searchGroupPayaDetailsFromCoreResponseModel = responseSearchGroupPayaDetailsFromCore.JsonDeserialize<ResultModel>();
                    if (searchGroupPayaDetailsFromCoreResponseModel.IsSuccess && searchGroupPayaDetailsFromCoreResponseModel.ResultData.SearchGroupPaya.Any())
                    {
                        aggregateResultData.SearchGroupPaya.AddRange(searchGroupPayaDetailsFromCoreResponseModel.ResultData.SearchGroupPaya);
                    }
                }

                var responseSearchPayaDetails = dispatcherMessage.GetExtraValue<string>($"RESPONSE-Mediator.In.Ach.SearchPayaDetails".ToUpper());
                if (!string.IsNullOrEmpty(responseSearchPayaDetails))
                {
                    var searchPayaDetailsResponseModel = responseSearchPayaDetails.JsonDeserialize<ResponseModel>();
                    if (searchPayaDetailsResponseModel.IsSuccess && searchPayaDetailsResponseModel.ResultData.Any())
                    {
                        var result = searchPayaDetailsResponseModel.ResultData
                            .Select(item => new ResultSearchGroupPaya
                            {
                                EndNew = item.EndToEndIdentification,
                                Amount = item.Amount.ToString(),
                                DestinationIban = item.CreditorIban,
                                TransactionId = item.TransactionId,
                                NewFormatState = item.NewFormatState,
                                IsSuccess = (!string.IsNullOrEmpty(item.ForeignState) &&
                                (item.ForeignState.ToUpper() == "ACH_CT_CANCEL_STATE" || item.ForeignState.ToUpper() == "ACH_CT_CANCEL_IN_ACH_BRANCH_STATE")) ? "false" : "true",//searchPayaDetailsResponseModel.IsSuccess.ToString().ToLower(),
                                SrcTMBillNumber = item.SourceTMBillNumber
                            })
                            .ToList();

                        aggregateResultData.SearchGroupPaya.AddRange(result);
                    }
                }


                Message message = aggregateResultData.SearchGroupPaya.Any()
                    ? await requestManager.GetResultMessageByRsCode(1)
                    : await requestManager.GetResultMessageByRsCode(1122);

                dispatcherMessage.EndPointResponse = ResultModel.Create(message, aggregateResultData);

                dispatcherMessage.ContentType = "application/json";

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