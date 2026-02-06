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
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.Ex.Samat.SendOrginalAmountForTashilat.Models;
using HeaderHelper = Mediator.Ex.Samat.SendOrginalAmountForTashilat.Helpers.HeaderHelper;

namespace Mediator.Ex.Samat.SendOrginalAmountForTashilat
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                InputRequest inputRequest = null;
                var body = dispatcherMessage.BodyBytes.ConvertToString();
                if (!string.IsNullOrWhiteSpace(body))
                    inputRequest = body.JsonDeserialize<InputRequest>();

                var outputRequest = OutputRequest.Create(body, inputRequest);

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
                var deleteAccountWithAll = response?.Body?.SendOrginalAmountForTashilatResponse?.SendOrginalAmountForTashilatResult;

                if (deleteAccountWithAll == null)
                    throw new MediatorException("SamatResponseIsNull", 0);

                Result result;
                var rsCode = !deleteAccountWithAll.HasError.GetValueOrDefault(true) && deleteAccountWithAll.ReturnValue.GetValueOrDefault(false) ? 1 : 0;
                message = await requestManager.GetResultMessageByRsCode(rsCode);

                if (rsCode == 1)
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
            var headers = new Dictionary<string, string>
            {
                { "SOAPAction", "http://tempuri.org/ISamatService/SendOrginalAmountForTashilat" }
            };
            var auth = $"{dispatcherMessage.ApiOptions["SamatUsername"]}:{dispatcherMessage.ApiOptions["SamatPassword"]}";
            string authBasic = $"Basic {Convert.ToBase64String(auth.ConvertToBytes())}";
            headers.Add("Authorization", authBasic);
            HeaderHelper.AddHeaders(dispatcherMessage, headers);
        }

        private List<string> ExtractInputProperties()
        {
            return new List<string>
            {
                $"{nameof(InputRequest.BankCode)}",
                $"{nameof(InputRequest.ShobeCode)}",
                $"{nameof(InputRequest.RequestNum)}",
                $"{nameof(InputRequest.ArzCode)}",
                $"{nameof(InputRequest.ArzRate)}",
                $"{nameof(InputRequest.OrginalAmount)}",
                $"{nameof(InputRequest.BenefitAmount)}",
                $"{nameof(InputRequest.VarizDate)}",
                $"{nameof(InputRequest.PaymentAmount)}",
                $"{nameof(InputRequest.PaymentCount)}",
                $"{nameof(InputRequest.VarizType)}",
                $"{nameof(InputRequest.ContractType)}",
            };
        }

        private async Task<List<ErrorItem>> GenerateErrorList(Message message, IRequestManager requestManager, SendOrginalAmountForTashilatResult response)
        {
            if (response?.Errors?.Error == null || !response.Errors.Error.Any()) return null;

            var errorResponseList = new List<ErrorItem>();
            var requestModelProperties = ExtractInputProperties();

            foreach (var error in response?.Errors?.Error)
            {
                error.ErrorDsc = error.ErrorDsc?.Trim();
                message = await requestManager.GetThirdPartyResultMessages("Samat", error.ErrorCd.ToSafeString());
                var propPath = requestModelProperties.FirstOrDefault(f => f.IndexOf(error.ErrorDsc, StringComparison.OrdinalIgnoreCase) >= 0);
                var errorItem = new ErrorItem
                {
                    Desc = error.ErrorDsc,
                    Code = message.RsCode,
                };
                if (propPath != null)
                {
                    errorItem.ParamName = error.ErrorDsc;
                    errorItem.ParamPath = propPath;
                    errorItem.Desc = message.FaMessage;
                }
                errorResponseList.Add(errorItem);
            }

            return errorResponseList;
        }

        #endregion
    }
}
