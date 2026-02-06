using Mediator.In.Core.ReverseAddSignatureFormulaToDeposit.Models;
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
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Mediator.In.Core.ReverseAddSignatureFormulaToDeposit
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {

                var inputModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();
                var transactionResult = await requestManager.CheckTransactionIdFormat(inputModel.TransactionId, dispatcherMessage.Client);
                if (!transactionResult.IsSuccess)
                {
                    throw new MediatorException("InvalidTrxFormat", 1038, new List<ErrorItem>()
                    {
                        new ErrorItem { Code = transactionResult.rsCode,
                        ParamName = "TransactionId",
                        ParamPath="TransactionId"
                        }
                    }
                    );
                }
                dispatcherMessage.X_Www_Form_Urlencoded_Content = await OutputRequestModel.Create(dispatcherMessage, inputModel,requestManager);
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.ContentType = "application/x-www-form-urlencoded";
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch("UnHandeledInflowExc", ex);
                throw new MediatorException("UnHandeledInflowExc", 0);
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
                    .ExecuteAsync(async () => serializeResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<ReverseAddSignatureFormulaToDepositVO>());
                if (serializeResult is ReverseAddSignatureFormulaToDepositVO reverseAddSignatureFormulaToDeposit)
                {
                    var message = await requestManager.GetThirdPartyResultMessages("Core", reverseAddSignatureFormulaToDeposit.RsCode);

                    if (!string.IsNullOrEmpty(reverseAddSignatureFormulaToDeposit.Message))
                        message.FaMessage = reverseAddSignatureFormulaToDeposit.Message;
                    else
                        if (!string.IsNullOrEmpty(reverseAddSignatureFormulaToDeposit.ErrorMessage))
                        message.FaMessage = reverseAddSignatureFormulaToDeposit.ErrorMessage;

                    dispatcherMessage.EndPointResponse = ResultModel.Set(message);

                }
                else
                {
                    var model = serializeResult as GeneralVO;
                    var message = await requestManager.GetThirdPartyResultMessages("Core", model.rsCode);
                    if (!string.IsNullOrEmpty(model.errorMessage))
                        message.FaMessage = model.errorMessage;
                    dispatcherMessage.EndPointResponse = ResultModel.Set(message);
                }

                dispatcherMessage.ContentType = "application/json";
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch("UnHandeledOutflowExc", ex);
                throw new MediatorException("UnHandeledOutflowExc", 0);
            }
        }
    }
}
