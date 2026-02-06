using Mediator.Cms.ExtendCardExpireDate.Helper;
using Mediator.Cms.ExtendCardExpireDate.Models;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json.Linq;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System.Text;
using System.Text.RegularExpressions;

namespace Mediator.Cms.ExtendCardExpireDate
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestContent = Encoding.UTF8.GetString(dispatcherMessage.BodyBytes);
                var model = requestContent.JsonDeserialize<InputRequestModel>();
                string appliedFeeAmount = null;
                var property = JObject.Parse(requestContent).Properties().SingleOrDefault(x => x.Name == "AppliedFeeAmount");
                if (property != null)
                {
                    appliedFeeAmount = property.Value.ToString();
                }

                if (MediatorExtensions.IsBadRequest(model, appliedFeeAmount))
                {
                    var message = await requestManager.GetResultMessageByRsCode(1038);
                    throw new MediatorException(message.FaMessage, message.RsCode);
                }

                var (Success, rsCode) = await requestManager.CheckTransactionIdFormat(model.TransactionId, dispatcherMessage.Client);
                if (!Success)
                {
                    throw new MediatorException("InvalidTrx", rsCode);
                }

                var username = dispatcherMessage.ApiOptions["CMSHttpUsername"];
                var password = dispatcherMessage.ApiOptions["CMSHttpPassword"];

                var regex = new Regex("<RSAKeyValue><Modulus>(.*)</Modulus>");
                var client = await requestManager.GetClientByIdAsync(dispatcherMessage.ClientId);
                var matchedItem = regex.Match(client.CryptographyResponsePublicKey);
                var publicKey = matchedItem.Groups[1].ToString();

                dispatcherMessage.EndPointModel.QueryStrings = new Dictionary<string, string>
                {
                    { "serviceName","extendCardExpireDate" },
                    { "userName", username },
                    { "password",password },
                    { "cardPAN", model.CardPan },
                    { "expireDate", model.ExpireDate },
                    { "feePayType", model.FeePayType.ToString() },
                    { "publicKeyStr", publicKey },
                    { "applyFeeDiscount", model.ApplyFeeDiscount.ToString() },
                    { "discountDesc", model.DiscountDesc },
                    { "appliedFeeAmount", model.AppliedFeeAmount.ToString() },
                    { "discountCause", model.DiscountCause.ToString() },
                    { "transactionId", model.TransactionId.ToString() },
                    { "address", model.Address.ToSafeString() },
                    { "postalCode", model.PostalCode.ToSafeString() },
                    { "mobileNumber", model.MobileNumber.ToSafeString() },
                    { "confirmationCode", model.ConfirmationCode.ToSafeString() },
                    { "description", model.Description.ToSafeString() },
                    { "deviceIP", model.DeviceIP },
                    { "terminalId", model.TerminalId },
                    { "terminalTypeCode", model.TerminalTypeCode }
                };

                dispatcherMessage.HttpMethod = HttpMethodType.Get;
                dispatcherMessage.ContentType = "text/plain";
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch("UnhandeledInflowException", ex);
                throw new MediatorException("UnhandeledInflowException", 0);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                dynamic serializedResult = null;

                await Policy<dynamic>
                 .Handle<InvalidOperationException>()
                 .FallbackAsync(async (cancellationToken) => serializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<ResponseVO>())
                 .ExecuteAsync(async () => serializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<ExtendCardExpireDateResponseVO>());

                if (serializedResult is ExtendCardExpireDateResponseVO)
                {
                    var responseModel = serializedResult as ExtendCardExpireDateResponseVO;
                    var message = await requestManager.GetMessageWithCmsResponse(responseModel.RsCode, responseModel.InputData);

                    if (responseModel.RsCode.ToLower() == "success")
                    {
                        dispatcherMessage.EndPointResponse = ResultModel.Set(message, responseModel).ToJson();
                    }
                    else
                    {
                        if (!string.IsNullOrEmpty(responseModel.Message))
                        {
                            message.FaMessage = responseModel.Message;
                        }
                        dispatcherMessage.EndPointResponse = ResultModel.Set(message, null).ToJson();
                    }
                }
                else
                {
                    var responseModel = serializedResult as ResponseVO;
                    var message = await requestManager.GetMessageWithCmsResponse(responseModel.RsCode, responseModel.InputData);
                    if (!string.IsNullOrEmpty(responseModel.Message))
                    {
                        message.FaMessage = responseModel.Message;
                    }

                    dispatcherMessage.EndPointResponse = ResultModel.Set(message, null).ToJson();
                    dispatcherMessage.ContentType = "application/json";
                }
            }
            catch (MediatorException ex)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch("UnhadeledOutflowExcption", ex);
                throw new MediatorException("UnhadeledOutflowExcption", 0);
            }
        }
    }
}
