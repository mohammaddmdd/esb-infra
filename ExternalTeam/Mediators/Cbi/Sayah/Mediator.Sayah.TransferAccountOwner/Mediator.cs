using Mediator.Sayah.TransferAccountOwner.Models;
using HeaderHelper = Mediator.Sayah.TransferAccountOwner.Helpers.HeaderHelper;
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

namespace Mediator.Sayah.TransferAccountOwner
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
                var transferAccountOwner = response?.Body?.TransferAccountOwnerResponse?.TransferAccountOwnerResult;

                if (transferAccountOwner == null)
                    throw new MediatorException("SayahResponseIsNull", 0);

                Result result;
                var rsCode = !transferAccountOwner.HasError && transferAccountOwner.ReturnValue ? 1 : 0;
                message = await requestManager.GetResultMessageByRsCode(rsCode);

                if (!transferAccountOwner.HasError)
                    result = Result.Set(message);
                else
                {
                    var errorList = await GenerateErrorList(message, requestManager, transferAccountOwner);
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
            var auth = $"{dispatcherMessage.ApiOptions["SayahUsername"]}:{dispatcherMessage.ApiOptions["SayahPassword"]}";
            var headers = new Dictionary<string, string>
            {
                { "SOAPAction", "http://tempuri.org/ISayahService/TransferAccountOwner" },
                { "Authorization", $"Basic {Convert.ToBase64String(auth.ConvertToBytes())}"}
            };

            HeaderHelper.AddHeaders(dispatcherMessage, headers);
        }
        private Dictionary<string, string> ExtractInputProperties()
        {
            var fileds = new Dictionary<string, string>
            {
                { "legalId",$"{nameof(InputRequest.OldLegalId) }" },
                { "NationalId",$"{nameof(InputRequest.OldNationalId) }" },
                { "AccountOwnerType",$"{nameof(InputRequest.OldAccountOwnerType) }" },
                { "BankCode",$"{nameof(InputRequest.BankCode) }" },
                { "FollowCode",$"{nameof(InputRequest.FollowCode) }" },
                { "ShahabCd",$"{nameof(InputRequest.NewOwner) }.{nameof(NewOwner.ShahabCd) }" },
                { "NationalCd",$"{nameof(InputRequest.NewOwner) }.{nameof(NewOwner.NationalCd) }" },
                { "LegalId",$"{nameof(InputRequest.NewOwner) }.{nameof(NewOwner.LegalId) }" },
                { "Sex",$"{nameof(InputRequest.NewOwner) }.{nameof(NewOwner.Sex) }" },
                { "CustomerType",$"{nameof(InputRequest.NewOwner) }.{nameof(NewOwner.CustomerType) }" },
                { "SpecialCases",$"{nameof(InputRequest.NewOwner) }.{nameof(NewOwner.SpecialCases) }" },
            };

            return fileds;
        }
        private async Task<List<ErrorItem>> GenerateErrorList(Message message, IRequestManager requestManager, TransferAccountOwnerResult response)
        {
            var errorResponseList = new List<ErrorItem>();
            var requestModelProperties = ExtractInputProperties();

            foreach (var error in response?.Errors?.Error)
            {
                error.ErrorDsc = error.ErrorDsc?.Trim();
                message = await requestManager.GetThirdPartyResultMessages("Sayah", error.ErrorCd.ToString());

                var propPath = requestModelProperties.FirstOrDefault(f => f.Key.ToLower() != "legalid" ? f.Key.IndexOf(error.ErrorDsc, StringComparison.OrdinalIgnoreCase) >= 0 : f.Key == error.ErrorDsc);
                if (propPath.Key != null)
                {
                    errorResponseList.Add(new ErrorItem
                    {
                        Desc = message.FaMessage,
                        Code = message.RsCode,
                        ParamName = error.ErrorDsc,
                        ParamPath = propPath.Value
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
