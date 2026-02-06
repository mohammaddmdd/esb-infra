using Mediator.In.Core.InquiryClientInfoDbRequest.Commands;
using Mediator.In.Core.InquiryClientInfoDbRequest.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.In.Core.InquiryClientInfoDbRequest
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();

                if (!Enum.IsDefined(inputRequestModel.Zone))
                {
                    var errorList = new List<ErrorItem> { new() { Code = 1038, ParamName = nameof(inputRequestModel.Zone) } };
                    throw new MediatorException("Invalid input request.", 1038, errorList);
                }

                var dbKind = (DbKind)Enum.Parse(typeof(DbKind), dispatcherMessage.ApiOptions["ESB-IN-GroupPaymentDbKind"]);
                dispatcherMessage.DbRequest = DbRequestModel.Create(
                     requestId: dispatcherMessage.RequestId,
                    connectionName: inputRequestModel.Zone == Zone.Trust ? dispatcherMessage.ApiOptions["ESB-IN-GroupPaymentConnectionName"] + "_Trust"
                    : dispatcherMessage.ApiOptions["ESB-IN-GroupPaymentConnectionName"] + "_Untrust",
                     timeOut: dispatcherMessage.ApiOptions["ESB-IN-GroupPaymentTimeOutCommand"].ToSafeInt(),
                     maxRetryCount: dispatcherMessage.ApiOptions["ESB-IN-GroupPaymentMaxRetryCount"].ToSafeInt(),
                     commandText: Command.CreateOracleCommandRequest(),
                     parameters: new Dictionary<string, object>() { { "ApiKey", inputRequestModel.ApiKey } },
                     dbKind: dbKind,
                     commandOperator: DbCommandOperator.QueryAsync,
                     useSingletonConnection: dispatcherMessage.ApiOptions["ESB-IN-GroupPaymentUseSingletonConnection"].ToSafeBool()
                     );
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
                var response = dispatcherMessage.EndPointResponse?.JsonDeserialize<List<ResponseModel>>();
                dispatcherMessage.EndPointResponse = null;
                var message = await requestManager.GetResultMessageByRsCode(1);
                dispatcherMessage.EndPointResponse = response.AnyNotNull() ? dispatcherMessage.EndPointResponse = ResultModel.Create(message, response)
                  : dispatcherMessage.EndPointResponse = ResultModel.Create(message);
                dispatcherMessage.ContentType = "application/json";
            }
            catch (Exception exception)
            {
                logger.MediatorOutFlowCatch("OutFlowException", exception);
                throw new MediatorException("OutFlowException", 0);
            }

        }
    }
}