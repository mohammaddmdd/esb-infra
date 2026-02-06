using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using System;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Helper;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.SearchAssurance
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestContent = dispatcherMessage.BodyBytes.ConvertToString();
                var requestItem = requestContent.JsonDeserialize<SearchAssuranceRequest>();

                var mediatorOptions = dispatcherMessage.ApiOptions;
                var username = mediatorOptions["CoreHttpUsecaseRunnerUsername"];
                var password = mediatorOptions["CoreHttpUsecaseRunnerPassword"];
                var ip = mediatorOptions["CoreHttpUsecaseRunnerIP"];
                var currentBranch = mediatorOptions["CoreHttpUsecaseRunnerCurrentBranch"];

                dispatcherMessage.X_Www_Form_Urlencoded_Content = $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                                            <list version=""2"">
                                             <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
                                                <usecase name=""search-assurance-external-insurance"">
                                                    <parameter key=""serial"" value=""{requestItem.Serial}""/>
                                                </usecase>
                                             </usecases>
                                            </list> ";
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
            try
            {
                var input = dispatcherMessage.EndPointResponse;
                GeneralVO serializedResult = null;

                await Policy<GeneralVO>
                  .Handle<InvalidOperationException>()
                  .FallbackAsync(async cancellationToken => serializedResult = await input.XmlDeserialize<GeneralVO>())
                  .ExecuteAsync(async () => serializedResult = await input.XmlDeserialize<SearchAssuranceVO>());

                var resultMessage = string.Empty;
                Message message;
                switch (serializedResult)
                {
                    case SearchAssuranceVO result:

                        message = await requestManager.GetThirdPartyResultMessages("Core", result.rsCode);

                        if (message.RsCode == 1 && result.assuranceVOs?.AssuranceVO != null)
                        {
                            var cityCode =
                                long.TryParse(result.assuranceVOs.AssuranceVO.cityCode, out var longCityCode)
                                    ? longCityCode
                                    : 0;
                            resultMessage = new
                            {
                                message.RsCode,
                                Message = message.FaMessage,
                                IsSuccess = true,
                                ResultData = new
                                {
                                    Address = result.assuranceVOs.AssuranceVO.address,
                                    AssurancePrice = result.assuranceVOs.AssuranceVO.assurancePrice,
                                    CityCode = cityCode,
                                    CreateDate = result.assuranceVOs.AssuranceVO.createDate,
                                    ExpireDate = result.assuranceVOs.AssuranceVO.expireDate,
                                    MortgageDuration = result.assuranceVOs.AssuranceVO.mortgageDuration.ToSafeLong(),
                                    PostalCode = result.assuranceVOs.AssuranceVO.postalCode,
                                    StateCode = result.assuranceVOs.AssuranceVO.stateCode,
                                    NationalityCode = result.assuranceVOs.AssuranceVO.nationalityCode,
                                    CustomerTitle = result.assuranceVOs.AssuranceVO.customerTitle,
                                    CustomerNumber = result.assuranceVOs.AssuranceVO.customerNumber,
                                    AssuranceTypeCode = result.assuranceVOs.AssuranceVO.assuranceTypeCode,
                                    AssuranceTypeName = result.assuranceVOs.AssuranceVO.assuranceTypeName,
                                    RemainingPrice = result.assuranceVOs.AssuranceVO.remainingPrice,
                                    FileNumbers = result.assuranceVOs.AssuranceVO.fileNumber,
                                    IsLoanSubject = result.assuranceVOs.AssuranceVO.isLoanSubject
                                }
                            }.ToJson();
                        }
                        else
                        {
                            resultMessage = new
                            {
                                message.RsCode,
                                Message = result.errorMessage,
                                IsSuccess = false
                            }.ToJson();
                        }
                        break;
                    case GeneralVO generalVo:
                        message = await requestManager.GetThirdPartyResultMessages("Core", generalVo.rsCode);
                        resultMessage = new
                        {
                            message.RsCode,
                            Message = generalVo.errorMessage,
                            IsSuccess = false
                        }.ToJson();
                        break;
                }

                dispatcherMessage.EndPointResponse = resultMessage;
                dispatcherMessage.ContentType = "application/json";
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }
    }
}
