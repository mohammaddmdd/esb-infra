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
using Mediator.Ex.FavaCar.SaveAdvocacyUsersFromBank.Models;
using Mediator.Ex.FavaCar.SaveAdvocacyUsersFromBank.Helpers;

namespace Mediator.Ex.FavaCar.SaveAdvocacyUsersFromBank
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var favaCarToken = dispatcherMessage.GetExtraValue<string>("FavaCarToken");
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<List<InputRequest>>();

                if (inputRequest == null || !inputRequest.Any())
                    throw new MediatorException("InputNotValid", 1038);

                var bankName = dispatcherMessage.ApiOptions["Ex-FavaCar-BankName"];
                var outputRequestList = inputRequest.Select(s => OutputRequest.Create(s, bankName)).ToList();

                CalculateHeaders(dispatcherMessage, favaCarToken);

                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.ContentType = "application/json";
                dispatcherMessage.SecondaryBodyBytes = outputRequestList.ToSafeJson().ConvertToBytes();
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
                    throw new MediatorException("FavaCarResponseIsEmpty", 4129);

                var response = dispatcherMessage.EndPointResponse.JsonDeserialize<Response>();
                if (response == null)
                    throw new MediatorException("FavaCarResponseIsNull", 4129);

                var rsCode = response.Success.ToSafeBool() ? 1 : 4129;
                var message = await requestManager.GetResultMessageByRsCode(rsCode);
                Result result;
                if (rsCode == 1)
                    result = Result.Create(message);
                else
                {
                    var messageInside = await requestManager.GetResultMessageByRsCode(1066);
                    var errorList = GenerateErrorList(messageInside, response);
                    result = Result.Create(message, errorList);
                }

                dispatcherMessage.EndPointResponse = result.ToSafeJson();
                dispatcherMessage.ContentType = "application/json";
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }

        #region PRIVATE METHODS       

        private static void CalculateHeaders(DispatcherMessage dispatcherMessage, string favaCarToken)
        {
            var headersDictionary = new Dictionary<string, string>()
            {
                { "Authorization", favaCarToken },
            };
            HeadersHelper.AddHeaders(dispatcherMessage, headersDictionary);
        }

        private static List<string> ExtractInputProperties()
        {
            return new List<string>
            {
                $"{nameof(InputRequest.Nationalcode)}",
                $"{nameof(InputRequest.Price)}",
                $"{nameof(InputRequest.DateTime)}",
                $"{nameof(InputRequest.AccountNumber)}",
                $"{nameof(InputRequest.ShabaNumber)}",
            };
        }

        private List<ErrorItem> GenerateErrorList(Message message, Response response)
        {
            if (response?.Error?.ValidationErrors is null || !response.Error.ValidationErrors.Any())
                return null;

            var errorResponseList = new List<ErrorItem>();
            var requestModelProperties = ExtractInputProperties();

            foreach (var error in response.Error.ValidationErrors)
            {
                var tempMember = error.Members?.FirstOrDefault();
                if (tempMember is null)
                    continue;

                var members = tempMember.SplitString(".");
                if (members is null || members.Count() == 0)
                    continue;

                var propPath = requestModelProperties.FirstOrDefault(f => f.IndexOf(members[1], StringComparison.OrdinalIgnoreCase) >= 0);

                if (propPath != null)
                {
                    var errorItem = new ErrorItem
                    {
                        ParamName = propPath,
                        ParamPath = tempMember,
                        Desc = message.FaMessage,
                        Code = message.RsCode
                    };

                    errorResponseList.Add(errorItem);
                }
            }

            return errorResponseList;
        }

        #endregion
    }
}