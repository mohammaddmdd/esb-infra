using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.Ex.FavaCar.DeleteAdvocayUserFromBank.Models;
using Mediator.Ex.FavaCar.DeleteAdvocayUserFromBank.Shares;
using Mediator.Ex.FavaCar.DeleteAdvocayUserFromBank.Helpers;

namespace Mediator.Ex.FavaCar.DeleteAdvocayUserFromBank
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var favaCarToken = dispatcherMessage.GetExtraValue<string>(MediatorConst.Token);
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();

                var outputRequest = OutputRequest.Create(inputRequest);

                CalculateHeaders(dispatcherMessage, favaCarToken);

                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.EndPointModel.QueryStrings = outputRequest;
                dispatcherMessage.ContentType = MediatorConst.TextPlainContentType;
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
                    throw new MediatorException("FavaCarResponseIsEmpty", (int)RsCodeType.InvalidServerResponse);

                var response = dispatcherMessage.EndPointResponse.JsonDeserialize<Response>();
                if (response is null)
                    throw new MediatorException("FavaCarResponseIsNull", (int)RsCodeType.InvalidServerResponse);

                var rsCode = response.Success.ToSafeBool() ? (int)RsCodeType.SuccessResult : (int)RsCodeType.InvalidServerResponse;
                var message = await requestManager.GetResultMessageByRsCode(rsCode);
                Result result;
                if (rsCode == (int)RsCodeType.SuccessResult)
                    result = Result.Create(message);
                else
                {
                    var messageInside = await requestManager.GetResultMessageByRsCode((int)RsCodeType.InvalidData);
                    var errorList = GenerateErrorList(messageInside, response);                    
                    result = Result.Create(message, errorList);
                }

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

        #region PRIVATE METHODS       

        private static void CalculateHeaders(DispatcherMessage dispatcherMessage, string favaCarToken)
        {
            var headersDictionary = new Dictionary<string, string>()
            {
                { MediatorConst.Authorization, favaCarToken },
            };
            HeadersHelper.AddHeaders(dispatcherMessage, headersDictionary);
        }

        private List<string> ExtractInputProperties()
        {
            return new List<string>
            {
                $"{nameof(InputRequest.NationalCode)}"
            };
        }

        private List<ErrorItem> GenerateErrorList(Message message, Response response)
        {
            if (response?.Error?.ValidationErrors == null || !response.Error.ValidationErrors.Any()) return null;

            var errorResponseList = new List<ErrorItem>();
            var requestModelProperties = ExtractInputProperties();

            foreach (var error in response.Error.ValidationErrors)
            {
                var members = error.Members.FirstOrDefault();
                if (members == null) continue;

                var propPath = requestModelProperties.FirstOrDefault(f => f.IndexOf(members, StringComparison.OrdinalIgnoreCase) >= 0);

                var errorItem = new ErrorItem
                {
                    ParamName = propPath ?? members,
                    ParamPath = propPath ?? members,
                    Desc = message.FaMessage,
                    Code = message.RsCode
                };

                errorResponseList.Add(errorItem);
            }

            return errorResponseList;
        }

        #endregion
    }
}
