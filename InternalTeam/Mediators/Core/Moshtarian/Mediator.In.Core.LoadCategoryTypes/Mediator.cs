using System;
using System.Threading.Tasks;
using Mediator.In.Core.LoadCategoryTypes.Helper;
using Mediator.In.Core.LoadCategoryTypes.Models;
using Mediator.In.Core.LoadCategoryTypes.Shared;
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

namespace Mediator.In.Core.LoadCategoryTypes
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();
                var categoryName = Validator.ValidateRequest(requestModel);
                dispatcherMessage.X_Www_Form_Urlencoded_Content = OutputRequestModel.GenerateXmlRequest(categoryName, dispatcherMessage, logger);
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.ContentType = Consts.ContentType;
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
                    .FallbackAsync(async (cancellationToken) =>
                        await Policy<dynamic>
                            .Handle<InvalidOperationException>()
                            .FallbackAsync(async (secondCancellationToken) => serializeResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<GeneralVO>())
                            .ExecuteAsync(async () => serializeResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<BasicInfoJobTypeVO>()))
                    .ExecuteAsync(async () => serializeResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<CustomerBasicInfoResultVO>());


                if (serializeResult is CustomerBasicInfoResultVO customerBasicInfoResultVO)
                {
                    var message = await requestManager.GetThirdPartyResultMessages(Consts.SourceName, customerBasicInfoResultVO.RsCode);
                    if (message.RsCode == 1)
                        dispatcherMessage.EndPointResponse = ResultModel<ResultDataModel>.Set(message, customerBasicInfoResultVO?.CustomerBasicInfoVOList?.CustomerBasicInfoVO);
                    else
                    {
                        if (!string.IsNullOrEmpty(customerBasicInfoResultVO.ErrorMessage))
                            message.FaMessage = customerBasicInfoResultVO.ErrorMessage;
                        dispatcherMessage.EndPointResponse = ResultModel<ResultDataModel>.Set(message);
                    };
                }
                else if(serializeResult is BasicInfoJobTypeVO basicInfoJobTypeVO)
                {
                    var message = await requestManager.GetThirdPartyResultMessages(Consts.SourceName, basicInfoJobTypeVO.RsCode);
                    if (message.RsCode == 1)
                        dispatcherMessage.EndPointResponse = ResultModel<ResultDataModelJob>.SetJobResult(message, basicInfoJobTypeVO?.JobTypeVOList?.JobTypeVO);
                    else
                    {
                        if (!string.IsNullOrEmpty(basicInfoJobTypeVO.ErrorMessage))
                            message.FaMessage = basicInfoJobTypeVO.ErrorMessage;
                        dispatcherMessage.EndPointResponse = ResultModel<ResultDataModelJob>.Set(message);
                    };
                }
                else
                {
                    var model = serializeResult as GeneralVO;
                    var message = await requestManager.GetThirdPartyResultMessages(Consts.SourceName, model.rsCode);
                    if (!string.IsNullOrEmpty(model.errorMessage))
                        message.FaMessage = model.errorMessage;
                    dispatcherMessage.EndPointResponse = ResultModel<ResultDataModel>.Set(message);
                }
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch("OutFlowException", ex);
                throw new MediatorException("OutFlowException", 0);
            }
            dispatcherMessage.ContentType =Consts.ESBContentType;
        }

    }
}
