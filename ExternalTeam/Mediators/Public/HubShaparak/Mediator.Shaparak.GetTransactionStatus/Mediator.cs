using Mediator.Shaparak.GetTransactionStatus.Models;
using Mediator.Shaparak.GetTransactionStatus.Models.SubModels;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System.Text.Json;

namespace Mediator.Shaparak.GetTransactionStatus
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestContents = dispatcherMessage.BodyBytes.ConvertToString();
                var errorList = new List<Errors>();
                var inputRequest = new InputRequest(); 
                var expectedParameters = new Dictionary<string, string>()
                {
                    {"trackingNumber", "String"},
                    {"registrationDate","Int64" }
                };
                var requestModelParameters = requestContents.JsonDeserialize<Dictionary<string, object>>();

                var dataTypeDiscrepancy = requestModelParameters.Where(x => x.Value != null && expectedParameters[x.Key] != x.Value?.GetType().Name)
                      .ToDictionary(x => x.Key, x => x.Value);

                if (dataTypeDiscrepancy != null && dataTypeDiscrepancy.Count > 0)
                    throw new Exception("Invalid data type : " + string.Join(", ", dataTypeDiscrepancy.Keys));

                if (!requestModelParameters.Keys.Except(expectedParameters.Keys).Any() && !expectedParameters.Keys.Except(requestModelParameters.Keys).Any())
                {
                    inputRequest = requestContents.JsonDeserialize<InputRequest>();
                    ValidateRequest(inputRequest, errorList);
                }
                else
                {
                    var unknownFileds = requestModelParameters.Keys.Except(expectedParameters.Keys).ToList();
                    if (unknownFileds != null && unknownFileds?.Count > 0)
                        throw new Exception("Unknown parameters : " + string.Join(",", unknownFileds));

                    var missedMandatoryFields = expectedParameters.Keys.Except(requestModelParameters.Keys).ToList();
                    if (missedMandatoryFields != null && missedMandatoryFields?.Count > 0)
                        foreach (var item in missedMandatoryFields)
                            errorList.Add(new Errors
                            {
                                errorCode = 1,
                                errorDescription = "The required parameter hasn't been entered",
                                extraData = "",
                                originalValue = "",
                                referenceName = item
                            });
                }
                var shaparakResponseModel = new ShaparakResponse
                {
                    trackingNumber = inputRequest.TrackingNumber
                };

                if (errorList.Count > 0)
                {
                    shaparakResponseModel.status = 3;
                    //shaparakResponseModel.errors = errorList;
                }
                else
                {
                    var transactionId = await requestManager.GenerateTransactionIdBySpecialNumber(dispatcherMessage.Client, inputRequest.TrackingNumber);

                    var delayValue = dispatcherMessage.ApiOptions["ShaparakCheckTrxExistDelay"].ToSafeInt();
                    if (delayValue > 0)
                        await Task.Delay(delayValue);

                    var validationResult = await requestManager.CheckTransactionIdExistanse(transactionId.TrxId, dispatcherMessage.Client, dispatcherMessage.RequestId);
                    if (!validationResult.IsSuccess)
                    {
                        throw new MediatorException("BTM Error", validationResult.RsCode);
                    }
                    else
                    {
                        if (!validationResult.IsExists)
                            shaparakResponseModel.status = 3;
                        else
                        {
                            if (validationResult.Response.TransactionKindStep == "CardInformation")
                            {
                                shaparakResponseModel.status = 3;
                                shaparakResponseModel.transactionType = 0;
                            }
                            else if (validationResult.Response.TransactionKindStep == "PayOrder" || validationResult.Response.TransactionKindStep == "Ipg")
                            {
                                var userClaimJson = validationResult.Response.UserClaim;
                                Config config = null;
                                if (!string.IsNullOrWhiteSpace(userClaimJson))
                                    config = JsonSerializer.Deserialize<Config>(userClaimJson);

                                if (config?.ModuleApi != null && config.ModuleApi.Equals("cardHolderInquiry", StringComparison.OrdinalIgnoreCase))
                                {
                                    shaparakResponseModel.status = 3;
                                    shaparakResponseModel.transactionType = 0;
                                }
                                else
                                {
                                    var registrationDate = ConvertTotalMillisecondToDateTime(inputRequest.RegistrationDate);

                                    if (validationResult.Response.State == TransactionState.Success)
                                    {
                                        if (!IsValidRegistrationDate(validationResult.Response.RequestDateTime, registrationDate))
                                            shaparakResponseModel.status = 3;
                                        else
                                            shaparakResponseModel = validationResult.Response.Body.JsonDeserialize<ShaparakResponse>();
                                    }
                                    else
                                    {
                                        if (validationResult.Response.State == TransactionState.InProgress)
                                            shaparakResponseModel.status = 0;
                                        else if (validationResult.Response.State == TransactionState.Failed)
                                        {
                                            if (!IsValidRegistrationDate(validationResult.Response.RequestDateTime, registrationDate))
                                                shaparakResponseModel.status = 3;
                                            else
                                                shaparakResponseModel = validationResult.Response.Body.JsonDeserialize<ShaparakResponse>();
                                        }
                                        else
                                        {
                                            shaparakResponseModel = validationResult.Response.Body.JsonDeserialize<ShaparakResponse>();
                                            errorList.Add(new Errors
                                            {
                                                errorCode = 19,
                                                errorDescription = "The transaction has been reversed.",
                                                extraData = "",
                                                originalValue = "",
                                                referenceName = "originalTransaction"
                                            });
                                            shaparakResponseModel.status = 2;
                                            shaparakResponseModel.errors = errorList;
                                        }
                                    }
                                    shaparakResponseModel.transactionType = 1;
                                }
                            }
                            else
                            {
                                shaparakResponseModel.status = 3;
                                shaparakResponseModel.transactionType = null;
                            }
                        }
                    }
                }
                dispatcherMessage.ContentType = "application/json";
                dispatcherMessage.EndPointResponse = shaparakResponseModel.ToJson();
                dispatcherMessage.IsPreMediationStep = true;

            }
            catch (MediatorException)
            {
                SetBadRequestResult(dispatcherMessage, "Invalid Json");
            }
            catch (Exception ex)
            {
                SetBadRequestResult(dispatcherMessage, ex.Message);
                return;
            }
        }

        #region PrivateMethods

        private static DateTime ConvertTotalMillisecondToDateTime(string registrationDate)
        {
            double ticks = double.Parse(registrationDate);
            TimeSpan time = TimeSpan.FromMilliseconds(ticks);
            return new DateTime(1970, 1, 1) + time;
        }

        private bool IsValidRegistrationDate(DateTime? transactionRegistrationDate, DateTime registrationDate)
        {
            var utcTransactionTime = ((DateTime)transactionRegistrationDate).ToUniversalTime();
            if (utcTransactionTime.Date == registrationDate.Date)
                return true;
            else if (utcTransactionTime.Date > registrationDate.Date)
                return utcTransactionTime.Subtract(registrationDate).TotalHours < 2;
            else if (registrationDate.Date > utcTransactionTime.Date)
                return registrationDate.Subtract(utcTransactionTime).TotalHours < 2;

            return false;
        }

        private void SetBadRequestResult(DispatcherMessage dispatcherMessage, string message)
        {
            dispatcherMessage.EndPointResponse = new
            {
                IsSuccess = false,
                RsCode = 0,
                Message = message,
            }.ToJson();

            dispatcherMessage.FlowState = false;
            dispatcherMessage.StatusCode = System.Net.HttpStatusCode.BadRequest;
        }

        private void ValidateRequest(InputRequest request, List<Errors> errorList)
        {
            if (request.TrackingNumber == null || request.TrackingNumber?.Length < 8 || request.TrackingNumber?.Length > 64)
                errorList.Add(
                     new Errors
                     {
                         errorCode = 1,
                         errorDescription = "The required parameter hasn't value",
                         extraData = "",
                         originalValue = request.TrackingNumber,
                         referenceName = "trackingNumber"
                     });

            if (string.IsNullOrEmpty(request.RegistrationDate))
                errorList.Add(
                     new Errors
                     {
                         errorCode = 1,
                         errorDescription = "The required parameter hasn't value",
                         extraData = "",
                         originalValue = request.RegistrationDate,
                         referenceName = "registrationDate"
                     });
        }

        #endregion
    }
}

