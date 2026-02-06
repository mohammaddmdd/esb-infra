using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using System.Text.RegularExpressions;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Helper;
using Mediator.Ex.Chakad.ChequeIssueInquiry.Models;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.Ex.Chakad.ChequeIssueInquiry
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                inputRequest.Validate();

                var apiOptions = dispatcherMessage.ApiOptions;
                var sayadIds = $"'{string.Join("','", inputRequest.SayadIds)}'";
                var dbKind = (DbKind)Enum.Parse(typeof(DbKind), apiOptions["ESBTrustDbKind"]);

                var outputRequest = OutputRequest.Create(sayadIds);
                var commandText = dbKind == DbKind.Oracle ? Regex.Replace(outputRequest, @"([[]|[\]])", "") : outputRequest;

                dispatcherMessage.DbRequest = DbRequestModel.Create(
                requestId: dispatcherMessage.RequestId,
                connectionName: apiOptions["ESBTrustConnectionName"],
                timeOut: apiOptions["InquiryTrxTimeOutCommand"].ToSafeInt(),
                maxRetryCount: apiOptions["InquiryTrxMaxRetryCountExecute"].ToSafeInt(),
                parameters: null,
                dbKind: dbKind,
                commandText: commandText,
                commandOperator: DbCommandOperator.QueryAsync,
                useSingletonConnection: apiOptions["ESBTrustConnectionIsSingleton"].ToSafeBool()
                );
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(dispatcherMessage.EndPointResponse))
                    throw new MediatorException("ResponseIsEmpty", 0);

                var response = dispatcherMessage.EndPointResponse.JsonDeserialize<List<Response>>();
                if (response is null)
                    throw new MediatorException("ResponseIsNull", 0);

                Result result;
                if (response != null && response.Any() && response.Count > 0)
                {
                    var message = await requestManager.GetResultMessageByRsCode(1);

                    var sayadIds = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>().SayadIds;
                    var difference = sayadIds.Except(response.Select(x => x.SayadId));
                    response.AddRange(difference.Select(x => new Response() { SayadId = x }));
                    var groupResponse = response.GroupBy(s => s.SayadId).ToList();

                    result = Result.Set(message, groupResponse);
                }
                else
                {
                    var message = await requestManager.GetResultMessageByRsCode(1122);
                    result = Result.Set(message);
                }

                dispatcherMessage.ContentType = "application/json";
                dispatcherMessage.EndPointResponse = result.ToSafeJson();
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }
    }
}
