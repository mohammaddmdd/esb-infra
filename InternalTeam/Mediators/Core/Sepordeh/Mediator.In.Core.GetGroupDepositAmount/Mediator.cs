using Mediator.In.Core.GetGroupDepositAmount.Models;
using Microsoft.Extensions.Logging;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.In.Core.GetGroupDepositAmount
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();
                ValidateRequest(requestModel);
                dispatcherMessage.X_Www_Form_Urlencoded_Content = GenerateXmlRequest(requestModel, dispatcherMessage);
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.ContentType = "application/x-www-form-urlencoded";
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
                dynamic serializeResult = null;

                await Policy<dynamic>
                    .Handle<InvalidOperationException>()
                    .FallbackAsync(async cancellationToken => serializeResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<GeneralVO>())
                    .ExecuteAsync(async () => serializeResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<List>());
                if (serializeResult is List DepositGroupInfoList)
                {
                    var message = await requestManager.GetResultMessageByRsCode(1);
                    var resulData = await ExtractResultData(requestManager, DepositGroupInfoList.DepositGroupInfoReturnVO);
                    dispatcherMessage.EndPointResponse = ResultModel.Set(true, message, resulData);
                }
                else
                {
                    var model = serializeResult as GeneralVO;
                    var message = await requestManager.GetThirdPartyResultMessages("Core", model.rsCode);
                    if (!string.IsNullOrEmpty(model.errorMessage))
                        message.FaMessage = model.errorMessage;
                    dispatcherMessage.EndPointResponse = ResultModel.Set(false, message);
                }
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch("OutFlowException", ex);
                throw new MediatorException("OutFlowException", 0);
            }
            dispatcherMessage.ContentType = "application/json";
        }

        private async Task<List<ResultData>> ExtractResultData(IRequestManager requestManager, List<DepositGroupInfoReturnVO> depositGroupInfoReturnVOs)
        {
            var resultList = new List<ResultData>();
            foreach (var item in depositGroupInfoReturnVOs)
            {
                var innerMessage = await requestManager.GetThirdPartyResultMessages("Core", item.RsCode);
                resultList.Add(new ResultData
                {
                    IsSuccess = innerMessage.RsCode == 1,
                    RsCode = innerMessage.RsCode,
                    Message = string.IsNullOrEmpty(item.ErrorMessage) ? innerMessage.FaMessage : item.ErrorMessage,
                    DepositNumber = item.DepositNumber,
                    DepositInfoList = item.DepositGroupInfoVOList?.DepositGroupInfoVO?.Select(d => new DepositInfo
                    {
                        CurrencyISOCode = d.CurrencyISOCode,
                        CurrencyName = d.CurrencyName,
                        CurrencySwiftCode = d.CurrencySwiftCode,
                        CurrentAmount = d.CurrentAmount,
                        CurrentWithdrawableAmount = d.CurrentWithdrawableAmount,
                        BlockedAccountAmount = d.BlockedAccountAmount,
                        InterestBlockedAccountAmount = d.InterestBlockedAccountAmount,
                        TotalAvailableAmount = d.TotalAvailableAmount
                    }).ToList()
                });
            }

            return resultList;
        }

        private string GenerateXmlRequest(RequestModel requestModel, DispatcherMessage dispatcherMessage)
        {
            var username = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"];
            var password = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"];
            var ip = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"];
            var currentBranch = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"];

            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                      <list>
                          <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"" addressmode=""relative"" basedir=""/resources/service_patterns/v1"">
                              <usecase subsystem=""deposit"" pattern=""get-deposit-group-info.txt"" name=""get-deposit-group-info"">
                                  <request no=""1"">
                                      <parameter key=""depositList"" value=""{string.Join(",", requestModel.DepositNumbers.Where(x => !string.IsNullOrEmpty(x))).Trim(',')}"" type=""constant""/>
                                  </request>
                              </usecase>
                          </usecases>
                      </list>";
        }

        private void ValidateRequest(RequestModel request)
        {
            if (!request.DepositNumbers.Any(x => !string.IsNullOrEmpty(x)))
                throw new MediatorException("Invalid input", 1038, new List<ErrorItem> { new ErrorItem { Code = 2941, ParamName = "DepositNumbers" } });
        }
    }
}
