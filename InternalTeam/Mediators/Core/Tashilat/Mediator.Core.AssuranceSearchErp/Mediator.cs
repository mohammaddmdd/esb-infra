using Microsoft.Extensions.Logging;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Mediator.Core.AssuranceSearchErp
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestItem = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();

                if (string.IsNullOrEmpty(requestItem.CustomerNumber) &&
                    string.IsNullOrEmpty(requestItem.AssuranceTypeCode))
                    throw new MediatorException("InvalidInputData", 1038);

                var options = dispatcherMessage.ApiOptions;
                var userName = options["CoreHttpUsecaseRunnerUsername"];
                var password = options["CoreHttpUsecaseRunnerPassword"];
                var ip = options["CoreHttpUsecaseRunnerIP"];
                var branch = options["CoreHttpUsecaseRunnerCurrentBranch"];

                dispatcherMessage.X_Www_Form_Urlencoded_Content = $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                            <list version=""2"">
                                <usecases username=""{userName}"" password=""{password}"" ip=""{ip}"" currentBranch=""{branch}"">
                                    <usecase name=""search-assurance-erp-1"">
                                        <parameter key=""customerNumber"" value=""{requestItem.CustomerNumber}""/>
                                        <parameter key=""assuranceTypeCode"" value=""{requestItem.AssuranceTypeCode}""/>
                                    </usecase>
                                </usecases>
                            </list>";

                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.ContentType = "application/x-www-form-urlencoded";
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception exception)
            {
                logger.MediatorInFlowCatch(exception.Message, exception);
                throw new MediatorException(exception.Message, 0);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            dynamic serializeResult = null;
            await Policy<dynamic>
                 .Handle<InvalidOperationException>()
                 .FallbackAsync(async cancellationToken => serializeResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<GeneralVO>())
                 .ExecuteAsync(async () => serializeResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<SearchAssuranceVO>());
            string endpointResponse;
            try
            {
                if (serializeResult is SearchAssuranceVO assuranceVO)
                {
                    var message = await requestManager.GetThirdPartyResultMessages("Core", assuranceVO.RsCode);
                    if (message.RsCode == 1)
                        endpointResponse = SetSuccessResult(message, assuranceVO);
                    else
                    {
                        endpointResponse = new
                        {
                            IsSuccess = false,
                            Message = assuranceVO.ErrorMessage,
                            message.RsCode
                        }.ToJson();
                    }
                }
                else
                {
                    var model = serializeResult as GeneralVO;
                    var message = await requestManager.GetThirdPartyResultMessages("Core", model.rsCode);
                    endpointResponse = new
                    {
                        IsSuccess = false,
                        Message = model.errorMessage,
                        message.RsCode
                    }.ToJson();
                }

            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }

            dispatcherMessage.EndPointResponse = endpointResponse;
            dispatcherMessage.ContentType = "application/json";
        }
        private static string SetSuccessResult(Message message, SearchAssuranceVO searchAssurance)
        {
            return new ResultModel
            {
                IsSuccess = true,
                RsCode = message.RsCode,
                Message = message.FaMessage,
                ResultData = searchAssurance.AssuranceVOs == null ?
                                    new List<ResultData>()
                                    : searchAssurance.AssuranceVOs.AssuranceVO.Select(q => new ResultData
                                    {
                                        Serial = q.Serial,
                                        AssuranceTypeCode = q.AssuranceTypeCode,
                                        AssuranceTypeName = q.AssuranceTypeName,
                                        AssurancePrice = q.AssurancePrice,
                                        MortgagePrice = q.MortgagePrice,
                                        RemainingPrice = q.RemainingPrice,
                                        UsedMortgagePrice = q.UsedMortgagePrice,
                                        ActualUsedMortgagePrice = q.ActualUsedMortgagePrice,
                                        MortgageDuration = q.MortgageDuration,
                                        EstateMainPlaqueNumber = q.EstateMainPlaqueNumber,
                                        EstateSecondaryPlaqueNumber = q.EstateSecondaryPlaqueNumber,
                                        CurrencySwiftCode = q.CurrencySwiftCode,
                                        CreateDate = q.CreateDate,
                                    }).ToList()
            }.ToJson();
        }

    }
}
