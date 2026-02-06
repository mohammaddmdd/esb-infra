using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Mediator.Ex.Bpi.Insurance.GetPremiumInfo.Models;
using Mediator.Ex.Bpi.Insurance.GetPremiumInfo.Shares;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using Mediator.Ex.Bpi.Insurance.GetPremiumInfo.Helpers;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

//ESBEX-2582
namespace Mediator.Ex.Bpi.Insurance.GetPremiumInfo
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var bpiToken = dispatcherMessage.GetExtraValue<string>(MediatorConst.Token);
                if (string.IsNullOrEmpty(bpiToken))
                    throw new MediatorException("TokenEmpty", (int)RsCodeType.WrongInputParameters);

                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                var outputRequest = OutputRequest.Create(inputRequest);

                CalculateHeaders(dispatcherMessage, bpiToken);

                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.SecondaryBodyBytes = outputRequest.ToJson().ConvertToBytes();
                dispatcherMessage.ContentType = MediatorConst.JsonContentType;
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
                    throw new MediatorException("InsuranceGetPremiumInfoIsEmpty", (int)RsCodeType.InvalidServerResponse);

                var response = dispatcherMessage.EndPointResponse.JsonDeserialize<Response>();
                if (response is null)
                    throw new MediatorException("InsuranceGetPremiumInfoResIsNull", (int)RsCodeType.InvalidServerResponse);

                var statusCode = response.Status.GetValueOrDefault(-1);

                var rsCode = statusCode switch
                {
                    0 => (int)RsCodeType.SuccessResult,
                    1 => (int)RsCodeType.DuplicateItem,
                    _ => (int)RsCodeType.InvalidServerResponse
                };

                var message = await requestManager.GetResultMessageByRsCode(rsCode);                
                var errorList = await GenerateErrorList(requestManager, response);
                var result = Result.Create(message, errorList);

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

        private static void CalculateHeaders(DispatcherMessage dispatcherMessage, string bpiToken)
        {
            var headersDictionary = new Dictionary<string, string>()
            {
                { MediatorConst.Authorization, bpiToken },
                { MediatorConst.ContentType, MediatorConst.JsonContentType },
            };

            HeadersHelper.AddHeaders(dispatcherMessage, headersDictionary);
        }

        private async Task<List<ErrorItem>> GenerateErrorList(IRequestManager requestManager, Response response)
        {
            if (response?.Validations == null || !response.Validations.Any()) return null;

            var errorResponseList = new List<ErrorItem>();

            foreach (var member in response.Validations)
            {
                var message = await requestManager.GetThirdPartyResultMessages(MediatorConst.SourceName, member.ErrMsgKey);
                var errorItem = new ErrorItem
                {
                    Desc = message.FaMessage,
                    Code = message.RsCode
                };

                errorResponseList.Add(errorItem);
            }

            return errorResponseList;
        }
    }
}
