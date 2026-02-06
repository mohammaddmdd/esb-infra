using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Enums;
using System;
using System.Threading.Tasks;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.Core.AssuranceSearchIb
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var re =dispatcherMessage.BodyBytes.ConvertToString();  
                var requestItem = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();
                var options = dispatcherMessage.ApiOptions;
                var userName = options["CoreHttpUsecaseRunnerUsername"];
                var password = options["CoreHttpUsecaseRunnerPassword"];
                var ip = options["CoreHttpUsecaseRunnerIP"];
                var branch = options["CoreHttpUsecaseRunnerCurrentBranch"];

                dispatcherMessage.X_Www_Form_Urlencoded_Content = $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                                    <list version=""2"">
                                        <usecases username=""{userName}"" password=""{password}"" ip=""{ip}"" currentBranch=""{branch}"">
                                            <usecase name=""search-assurance-ib-1"">
                                                <parameter key=""serial"" value=""{requestItem.Serial}""/>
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
                    {
                        endpointResponse = SetSuccessResult(message, assuranceVO);
                    }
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
        private string SetSuccessResult(Message message, SearchAssuranceVO searchAssurance)
        {
            return new ResultModel
            {
                IsSuccess = true,
                RsCode = message.RsCode,
                Message = message.FaMessage,
                ResultData = new ResultData
                {
                    AssurancePrice = searchAssurance.AssurancePrice,
                    MortgagePrice = searchAssurance.MortgagePrice,
                    UsedMortgagePrice = searchAssurance.UsedMortgagePrice,
                    BranchCode = searchAssurance.BranchCode,
                    AssuranceTypeCode = searchAssurance.AssuranceTypeCode,
                    AssuranceType = searchAssurance.AssuranceType,
                    CurrencySwiftCode = searchAssurance.CurrencySwiftCode,
                }
            }.ToJson();
        }


    }
}
