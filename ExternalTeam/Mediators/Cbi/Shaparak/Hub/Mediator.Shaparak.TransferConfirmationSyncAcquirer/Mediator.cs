using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using Mediator.Shaparak.TransferConfirmationSyncAcquirer.Models;
using Mediator.Shaparak.TransferConfirmationSyncAcquirer.Shared;
using Mediator.Shaparak.TransferConfirmationSyncAcquirer.Helpers;

namespace Mediator.Shaparak.TransferConfirmationSyncAcquirer
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var content = dispatcherMessage.GetExtraValue<string>(ShaparakConst.TransferConfirmationSyncModel);
                content = string.IsNullOrEmpty(content) ? dispatcherMessage.BodyBytes.ConvertToString() : content;
                dispatcherMessage.SetExtraValue(ShaparakConst.NotifBody, content);

                var inputRequest = content.JsonDeserialize<InputRequest>();

                inputRequest.Validate();

                if (!dispatcherMessage.StaticValues.TryGetValue(dispatcherMessage.ClientId.ToSafeString(), out var authorization) || string.IsNullOrWhiteSpace(authorization))
                {
                    var shaparakUsername = dispatcherMessage.ApiOptions[ShaparakConst.ShaparakUsername];
                    var shaparakPassword = dispatcherMessage.ApiOptions[ShaparakConst.ShaparakPassword];

                    authorization = $"{shaparakUsername}:{shaparakPassword}";
                }

                CalculateHeaders(dispatcherMessage, authorization);

                var result = OutputRequest.Set(inputRequest);

                dispatcherMessage.SecondaryBodyBytes = result.ToSafeJson().ConvertToBytes();
                dispatcherMessage.ContentType = ShaparakConst.JsonContentType;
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
                var response = dispatcherMessage.EndPointResponse?.JsonDeserialize<Response>();
                if (response == null)
                    throw new MediatorException("ShaparakResponseIsNull", (int)RsCodeType.InvalidServerResponse);

                Message message;
                List<ErrorItemWithValue> errors = null;
                if (response.Status != "0" && response.Status != "1")
                {
                    if (response.Status == "3")
                        message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.TransactionNotFound);
                    else
                        (message, errors) = await GenerateErrors(requestManager, response);
                }
                else if (response.Status == "1")
                    message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult);

                else
                    message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.InProcess);


                var result = Result.Set(message, response.Status == "1" ? response : null, errors);
                dispatcherMessage.EndPointResponse = result.ToSafeJson();

                if (dispatcherMessage.GetExtraValue<bool>(ShaparakConst.AutoVerify))
                {
                    dispatcherMessage.EndPointResponse = dispatcherMessage.GetExtraValue<string>(ShaparakConst.CardTransferSyncAcquirerResult);
                    if (message.RsCode == (int)RsCodeType.SuccessResult)
                    {
                        var lastTrx = dispatcherMessage.Transactions.Last();
                        lastTrx.State = (int)TransactionState.Verified;
                    }
                    else
                    {
                        var notifObj = new NotifTransaction
                        {
                            Id = dispatcherMessage.TransactionId,
                            Body = dispatcherMessage.GetExtraValue<string>(ShaparakConst.NotifBody),
                            NotifKind = NotificationKind.HubTransferVerifyAcquirer
                        };
                        var notif = new Transaction<NotifTransaction>(dispatcherMessage.TransactionId, dispatcherMessage.ClientId, notifObj, TransactionKind.Notification);
                        dispatcherMessage.Transactions.Add(notif);
                    }
                }
                dispatcherMessage.ContentType = ShaparakConst.JsonContentType;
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

        #region Private Methods 

        private static void CalculateHeaders(DispatcherMessage dispatcherMessage, string auth)
        {
            var authorization = $"{ShaparakConst.Basic} {Convert.ToBase64String(auth.ConvertToBytes())}";
            var headersDictionary = new Dictionary<string, string>()
            {
                { ShaparakConst.Authorization, authorization }
            };

            HeadersHelper.AddHeaders(dispatcherMessage, headersDictionary);
        }

        private async Task<(Message, List<ErrorItemWithValue>)> GenerateErrors(IRequestManager requestManager, Response response)
        {
            var mainMessage = await requestManager.GetResultMessageByRsCode((int)RsCodeType.FailedResponseFromServiceProvider);//refrence ba : joda shavd
            if (response == null || response.Errors == null || !response.Errors.Any())
                return (mainMessage, null);

            var errorList = new List<ErrorItemWithValue>();
            var properties = ExtractInputProperties();

            foreach (var error in response?.Errors)
            {
                var message = await requestManager.GetThirdPartyResultMessagesOrSelectRsCode(
                    ShaparakConst.SourceName,
                    error.ErrorCode.ToSafeString(),
                    (int)RsCodeType.InvalidServerResponse,
                    (int)RsCodeType.UnknownError
                    );

                if (!string.IsNullOrWhiteSpace(error.ReferenceName))
                {
                    var refName = error.ReferenceName.SplitString(":").ToList();

                    foreach (var item in refName)
                    {
                        var param = properties.FirstOrDefault(p => p.Key.IndexOf(item, StringComparison.OrdinalIgnoreCase) >= 0).Value ?? item;

                        errorList.Add(new ErrorItemWithValue
                        {
                            Code = message.RsCode,
                            Desc = message.FaMessage,
                            ParamName = param,
                            ParamPath = param,
                            Values = new List<object> { error.OriginalValue }
                        });
                    }
                }
                else if (response?.Errors.Count == 1)
                    return (message, null);
                else
                {
                    errorList.Add(new ErrorItemWithValue
                    {
                        Code = message.RsCode,
                        Desc = message.FaMessage,
                        Values = new List<object> { error.OriginalValue }
                    });
                }
            }

            return (mainMessage, errorList);
        }

        private Dictionary<string, string> ExtractInputProperties()
        {
            return new Dictionary<string, string>
                     {
                        { "transactionId" , nameof(InputRequest.ShaparakTID) },
                        { "registrationDate" , nameof(InputRequest.RegisterDate) },
                        { "amount" , nameof(InputRequest.Amount) },
                     };
        }

        #endregion
    }
}
