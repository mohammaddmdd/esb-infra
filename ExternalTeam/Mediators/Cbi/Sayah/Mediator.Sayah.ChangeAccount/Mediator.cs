using Mediator.Sayah.ChangeAccount.Models;
using Mediator.Sayah.ChangeAccount.Shared;
using Microsoft.Extensions.Logging;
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
using System.Linq;
using System.Threading.Tasks;
using HeaderHelper = Mediator.Sayah.ChangeAccount.Helpers.HeaderHelper;

namespace Mediator.Sayah.ChangeAccount
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                var outputRequest = OutputRequest.Create(inputRequest);

                var authHeader = $"{dispatcherMessage.ApiOptions["SayahUsername"]}:{dispatcherMessage.ApiOptions["SayahPassword"]}";
                var basicAuth = $"Basic {Convert.ToBase64String(authHeader.ConvertToBytes())}";

                var requestHeaders = new Dictionary<string, string>
                {
                    { "Authorization",basicAuth },
                    { "SOAPAction",dispatcherMessage.StaticValues["SoapAction"]}
                };

                HeaderHelper.AddHeaders(dispatcherMessage, requestHeaders);

                dispatcherMessage.SecondaryBodyBytes = outputRequest.ConvertToBytes();

                dispatcherMessage.ContentType = "text/xml;charset=utf-8";
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
            }
            catch (MediatorException ex)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, RsCodeType.UnknownError.ToSafeInt());
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var responseModel = await dispatcherMessage.EndPointResponse?.XmlDeserialize<Envelope>();
                var response = responseModel?.Body?.ChangeAccountResponse?.ChangeAccountResult;

                if (response == null)
                    throw new MediatorException("SayahResponseIsNull", RsCodeType.UnknownError.ToSafeInt(), new List<ErrorItem>() { new ErrorItem { Code = RsCodeType.UnknownError.ToSafeInt() } });

                if (!response.ReturnValue && !response.HasError)
                    throw new MediatorException("FalseReturnValue&FalseHasError", RsCodeType.UnknownError.ToSafeInt(), new List<ErrorItem>() { new ErrorItem { Code = RsCodeType.UnknownError.ToSafeInt() } });

                if (response.HasError)
                {
                    var errorResponseList = new List<ErrorItem>();
                    var requestModelProperties = ExtractInputProperties();

                    foreach (var error in response.Errors?.Error)
                    {
                        error.ErrorDsc = error.ErrorDsc?.Trim();
                        var message = await requestManager.GetThirdPartyResultMessages("Sayah", error.ErrorCd.ToString());
                        var propPath = requestModelProperties.FirstOrDefault(f => f.IndexOf(error.ErrorDsc, StringComparison.OrdinalIgnoreCase) >= 0);

                        if (propPath != null)
                            errorResponseList.Add(new ErrorItem
                            {
                                Desc = message.FaMessage,
                                Code = message.RsCode,
                                ParamName = error.ErrorDsc,
                                ParamPath = propPath
                            });
                        else
                            errorResponseList.Add(new ErrorItem {
                                Desc = error.ErrorDsc,
                                Code = message.RsCode,
                            });
                    }
                    dispatcherMessage.EndPointResponse = Result.Set(await requestManager.GetResultMessageByRsCode(0), errorResponseList).ToJson();
                }
                else
                    dispatcherMessage.EndPointResponse = Result.Set(await requestManager.GetResultMessageByRsCode(1)).ToJson();

                dispatcherMessage.ContentType = "application/json";
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, RsCodeType.UnknownError.ToSafeInt());
            }
        }

        #region PrivateMethods

        private List<string> ExtractInputProperties()
        {
            return new List<string>
                   {
                        "BankCode",
                        "ShobeCode",
                        "ShebaId",
                        "AccountCode",
                        "AccountNature",
                        "AccountType",
                        "ArzCode",
                        "AccountState",
                        "OpenDate",
                        "DepositType",
                        "ChangeDate",
                        "FollowCode",
                        "WithdrawalDeviceType",
                        "SamatId"
                   };
        }

        #endregion
    }
}
