using Mediator.Pod.NajaInstantApprovalOfBill.Helpers;
using Mediator.Pod.NajaInstantApprovalOfBill.Models;
using Mediator.Pod.NajaInstantApprovalOfBill.Shared;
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
using System.Text.RegularExpressions;

namespace Mediator.Pod.NajaInstantApprovalOfBill
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();
                if (!IsDateFormatValid(inputRequest.RecievedDate, logger) || !IsDateFormatValid(inputRequest.PaymentDate, logger))
                    throw new MediatorException(MediatorConstants.InvalidDateFormatMessage, 1038);

                var (success, rsCode) = await requestManager.CheckTransactionIdFormat(inputRequest.TransactionId, dispatcherMessage.Client);
                if (!success)
                    throw new MediatorException(MediatorConstants.InvalidTrxFormatMessage, rsCode);

                var apiOptions = dispatcherMessage.ApiOptions;

                var headerKeyValue = new Dictionary<string, string>()
                {
                    { MediatorConstants.Token, apiOptions[MediatorConstants.PodToken] },
                    { MediatorConstants.TokenIssuer, apiOptions[MediatorConstants.PodTokenIssuer] }
                };
                CommonHelper.AddHeaders(dispatcherMessage, headerKeyValue);

                dispatcherMessage.UrlEncodeParams = new List<KeyValuePair<string, string>>
                {
                    new KeyValuePair<string, string>(MediatorConstants.ProductId, apiOptions[MediatorConstants.NajaScProductId]),
                    new KeyValuePair<string, string>(MediatorConstants.ApiKey, apiOptions[MediatorConstants.ApiKey]),
                    new KeyValuePair<string, string>(MediatorConstants.Params, apiOptions[MediatorConstants.NajaUsername]),
                    new KeyValuePair<string, string>(MediatorConstants.Params, apiOptions[MediatorConstants.NajaPassword]),
                    new KeyValuePair<string, string>(MediatorConstants.Params, inputRequest.BillId),
                    new KeyValuePair<string, string>(MediatorConstants.Params, inputRequest.PaymentId),
                    new KeyValuePair<string, string>(MediatorConstants.Params, apiOptions[MediatorConstants.NajaBankId]),
                    new KeyValuePair<string, string>(MediatorConstants.Params, inputRequest.BankBranchCode),
                    new KeyValuePair<string, string>(MediatorConstants.Params, inputRequest.PaymentDeviceTypeId),
                    new KeyValuePair<string, string>(MediatorConstants.Params, inputRequest.PaymentDate),
                    new KeyValuePair<string, string>(MediatorConstants.Params, inputRequest.ConsistencyCode),
                    new KeyValuePair<string, string>(MediatorConstants.Params, inputRequest.RecievedDate),
                    new KeyValuePair<string, string>(MediatorConstants.Params, inputRequest.Amount),
                };
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.ContentType = MediatorConstants.FormContentType;
            }
            catch (MediatorException ex)
            {
                logger.MediatorInFlowCatch(MediatorConstants.MediatorInflowExc, ex);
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
                var response = dispatcherMessage.EndPointResponse.JsonDeserialize<ResponseModel>();
                if (response.ErrorCode == 0 && response.HasError == false && !string.IsNullOrEmpty(response?.Result?.Result))
                {
                    var najaResponse = await response.Result.Result.XmlDeserialize<Envelope>();

                    if (najaResponse?.Body?.AddInfoResponse?.Return == null)
                        message = await requestManager.GetResultMessageByRsCode(0);
                    else
                        message = await requestManager.GetThirdPartyResultMessages(MediatorConstants.SourceName, najaResponse.Body.AddInfoResponse.Return.ErrorCode.ToString());

                    dispatcherMessage.EndPointResponse = SetEndpointResult(message.FaMessage, message.RsCode, message.RsCode == 1, response.ReferenceNumber);
                }
                else
                    dispatcherMessage.EndPointResponse = SetEndpointResult(response.Message, 0, false, response.ReferenceNumber);

                dispatcherMessage.ContentType = MediatorConstants.JsonContentType;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }

        private string SetEndpointResult(string message, int rsCode, bool isSuccess, string referenceId)
        {
            return new
            {
                RsCode = rsCode,
                Message = message,
                IsSuccess = isSuccess,
                ResultData = new
                {
                    ReferenceId = referenceId
                }
            }.ToJson();
        }

        private bool IsDateFormatValid(string persianDate, ILogger logger)
        {
            try
            {
                if (!Regex.IsMatch(persianDate, @"\d{4}/\d{2}/\d{2} \d{2}:\d{2}:\d{2}")) return false;
                persianDate = Regex.Replace(persianDate, @"[^\d]", string.Empty);
                if (persianDate.ToString().Length != 14)
                    return false;

                var isNumeric = long.TryParse(persianDate, out long numericPersianDateTime);
                if (isNumeric)
                {
                    var year = numericPersianDateTime / 10000000000;
                    var month = numericPersianDateTime / 100000000 % 100;
                    var day = numericPersianDateTime / 1000000 % 100;
                    var hour = numericPersianDateTime / 10000 % 100;
                    var minute = numericPersianDateTime / 100 % 100;
                    var second = numericPersianDateTime % 100;
                    new PersianDateTimeHelper((int)year, (int)month, (int)day, (int)hour, (int)minute, (int)second, 0);
                    return true;
                }
                else
                    return false;
            }
            catch (Exception e)
            {
                logger.MediatorInFlowCatch(MediatorConstants.ExcInIsDateFormatValidMethod, e);
                return false;
            }
        }
    }
}
