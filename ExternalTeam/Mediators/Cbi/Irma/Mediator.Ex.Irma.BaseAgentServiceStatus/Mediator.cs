using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Mediator.Ex.Irma.BaseAgentServiceStatus.Models;
using Mediator.Ex.Irma.BaseAgentServiceStatus.Shares;
using Mediator.Ex.Irma.BaseAgentServiceStatus.Helpers;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.Ex.Irma.BaseAgentServiceStatus.Models.SubModels;

//ESBEX-2656
namespace Mediator.Ex.Irma.BaseAgentServiceStatus
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                var jsonCBCTable = inputRequest.ATMTableInfo.BaseAgentServiceStatus != null && inputRequest.ATMTableInfo.BaseAgentServiceStatus.Any() ? inputRequest.ATMTableInfo.BaseAgentServiceStatus.Select(BaseAgentServiceStatusOutput.Set).ToList().ToSafeJson() : null;

                var username = dispatcherMessage.ApiOptions[MediatorConst.Username];
                var password = dispatcherMessage.ApiOptions[MediatorConst.Password];

                var outputRequest = OutputRequest.Set(inputRequest, jsonCBCTable, username, password);

                CalculateHeader(dispatcherMessage);

                dispatcherMessage.SecondaryBodyBytes = outputRequest.ConvertToBytes();
                dispatcherMessage.ContentType = MediatorConst.XmlContentType;
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeType.UnknownError);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(dispatcherMessage.EndPointResponse))
                    throw new MediatorException("IrmaResponseIsEmpty", (int)RsCodeType.InvalidServerResponse);

                var response = (await dispatcherMessage.EndPointResponse.XmlDeserialize<Response>())?.Body?.SyncDBChangesResponse?.SyncDBChangesResult;
                if (string.IsNullOrWhiteSpace(response))
                    throw new MediatorException("IrmaResponseIsNull", (int)RsCodeType.InvalidServerResponse);

                Message message;
                if (response.Equals(MediatorConst.Success, comparisonType: StringComparison.OrdinalIgnoreCase))
                    message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult);
                else
                {
                    message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.InvalidServerResponse);
                    var failedKeys = dispatcherMessage.ApiOptions[MediatorConst.FailedMessageKeys];
                    message = await GenerateErrorList(message, requestManager, response, failedKeys);
                }

                var result = Result.Set(message);
                dispatcherMessage.EndPointResponse = result.ToSafeJson();
                dispatcherMessage.ContentType = MediatorConst.JsonContentType;
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeType.UnknownError);
            }
        }

        #region PrivateMethods

        private static void CalculateHeader(DispatcherMessage dispatcherMessage)
        {
            dispatcherMessage.RequestHeaders.Clear();
            var headers = new Dictionary<string, string>
            {
                { MediatorConst.SoapAction, MediatorConst.SoapActionValue }
            };

            HeadersHelper.AddHeaders(dispatcherMessage, headers);
        }

        private static async Task<Message> GenerateErrorList(Message message, IRequestManager requestManager, string response, string failedKeys)
        {
            if (string.IsNullOrWhiteSpace(response))
                return null;

            var failedKeyList = failedKeys.SplitString(",");

            foreach (var failedKey in failedKeyList)
            {
                var failedKeySplited = failedKey.SplitString(":");
                if (response.Contains(failedKeySplited[0], StringComparison.OrdinalIgnoreCase))
                {
                    message = await requestManager.GetResultMessageByRsCode(failedKeySplited[1].ToSafeInt());
                    break;
                }
            }

            return message;
        }

        #endregion
    }
}