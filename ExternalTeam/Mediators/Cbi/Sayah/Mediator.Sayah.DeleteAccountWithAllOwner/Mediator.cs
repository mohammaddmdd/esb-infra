using HeaderHelper = Mediator.Sayah.DeleteAccountWithAllOwner.Helpers.HeaderHelper;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Linq;
using Mediator.Sayah.DeleteAccountWithAllOwner.Models;

namespace Mediator.Sayah.DeleteAccountWithAllOwner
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

                dispatcherMessage.ContentType = "text/xml;charset=UTF-8";
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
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
                Message message;
                var response = await dispatcherMessage.EndPointResponse?.XmlDeserialize<Response>();
                var deleteAccountWithAll = response?.Body?.DeleteAccountWithAllOwnerResponse?.DeleteAccountWithAllOwnerResult;

                if (deleteAccountWithAll == null)
                    throw new MediatorException("SayahResponseIsNull", 0);

                Result result;
                var rsCode = !deleteAccountWithAll.HasError && deleteAccountWithAll.ReturnValue ? 1 : 0;
                message = await requestManager.GetResultMessageByRsCode(rsCode);

                if (!deleteAccountWithAll.HasError)
                    result = Result.Set(message);
                else
                {
                    var errorList = await GenerateErrorList(message, requestManager, deleteAccountWithAll);
                    result = Result.Set(message, errorList);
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

        #region PrivateMethods

        private void CalculateHeaderOutputRequest(DispatcherMessage dispatcherMessage)
        {
            var headers = new Dictionary<string, string>();
            headers.Add("SOAPAction", "http://tempuri.org/ISayahService/DeleteAccountWithAllOwner");
            var auth = $"{dispatcherMessage.ApiOptions["SayahUsername"]}:{dispatcherMessage.ApiOptions["SayahPassword"]}";
            string authBasic = $"Basic {Convert.ToBase64String(auth.ConvertToBytes())}";
            headers.Add("Authorization", authBasic);
            HeaderHelper.AddHeaders(dispatcherMessage, headers);
        }

        private List<string> ExtractInputProperties()
        {
            return new List<string>
            {
                { nameof(InputRequest.BankCode) },
                { nameof(InputRequest.FollowCode) },
                { nameof(InputRequest.ShebaId) }
            };
        }

        private async Task<List<ErrorItem>> GenerateErrorList(Message message, IRequestManager requestManager, DeleteAccountWithAllOwnerResult response)
        {
            var errorResponseList = new List<ErrorItem>();
            var requestModelProperties = ExtractInputProperties();

            foreach (var error in response.Errors?.Error)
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

            return errorResponseList;
        }

        #endregion

    }
}
