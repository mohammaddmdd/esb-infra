using Mediator.Sayah.ChangeAccountState.Models;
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
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HeaderHelper = Mediator.Sayah.ChangeAccountState.Helpers.HeaderHelper;


namespace Mediator.Sayah.ChangeAccountState
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                var outputRequest = OutputRequest.Create(inputRequest);

                CalculateHeaderOutputRequest(dispatcherMessage);

                dispatcherMessage.SecondaryBodyBytes = outputRequest.ConvertToBytes();

                dispatcherMessage.ContentType = "text/xml";
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
            }
            catch (MediatorException ex)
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
                Message message;
                var responseModel = await dispatcherMessage.EndPointResponse.XmlDeserialize<Envelope>();
                var response = responseModel?.Body?.ChangeAccountStateResponse?.ChangeAccountStateResult;

                if (response == null)
                    throw new MediatorException("SayahResponseIsNull", 0);

                if (!response.ReturnValue && !response.HasError)
                    throw new MediatorException("FalseReturnValue&FalseHasError", 0);

                if (response.HasError)
                {
                    var errorResponseList = new List<ErrorItem>();
                    var requestModelProperties = ExtractInputProperties();

                    foreach (var error in response.Errors)
                    {
                        error.ErrorDsc = error.ErrorDsc?.Trim();
                        message = await requestManager.GetThirdPartyResultMessages("Sayah", error.ErrorCd.ToString());
                        var propPath = requestModelProperties.FirstOrDefault(f => f.IndexOf(error.ErrorDsc, StringComparison.OrdinalIgnoreCase) >= 0);

                        if (propPath != null)
                        {
                            errorResponseList.Add(new ErrorItem
                            {
                                Desc = message.FaMessage,
                                Code = message.RsCode,
                                ParamName = error.ErrorDsc,
                                ParamPath = propPath
                            });
                        }
                        else
                        {
                            errorResponseList.Add(new ErrorItem
                            {
                                Desc = error.ErrorDsc,
                                Code = message.RsCode,
                            });
                        }
                    }
                    message = await requestManager.GetResultMessageByRsCode(0);
                    dispatcherMessage.EndPointResponse = Result.Set(message, errorResponseList).ToJson();
                }
                else
                {
                    message = await requestManager.GetResultMessageByRsCode(1);
                    dispatcherMessage.EndPointResponse = Result.Set(message).ToJson();
                }
                dispatcherMessage.ContentType = "application/json";
            }
            catch (MediatorException ex)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }

        #region PrivateMethods

        private void CalculateHeaderOutputRequest(DispatcherMessage dispatcherMessage)
        {
            HeaderHelper.AddSoapHeader(dispatcherMessage);
            HeaderHelper.AddAuthHeader(dispatcherMessage);
        }

        private List<string> ExtractInputProperties()
        {
            return new List<string>
                   {
                       "Account.AccountCode",
                       "Account.AccountNature",
                       "Account.AccountState",
                       "Account.AccountType",
                       "Account.ArzCode",
                       "Account.BankCode",
                       "Account.ChangeDate",
                       "Account.DepositType",
                       "Account.FollowCode",
                       "Account.OpenDate",
                       "Account.SamatId",
                       "Account.ShebaId",
                       "Account.ShobeCode",
                       "Account.WithdrawalDeviceType",
                   };
        }

        #endregion
    }

}

