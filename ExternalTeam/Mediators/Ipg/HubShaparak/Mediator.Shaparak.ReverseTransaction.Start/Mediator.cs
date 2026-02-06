using System.Text;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.Shaparak.ReverseTransaction.Start
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                dispatcherMessage.ContentType = "application/json";
                var requestContents = Encoding.UTF8.GetString(dispatcherMessage.BodyBytes);
                var errorList = new List<Errors>();
                var requestItem = new Request();
                var expectedParameters = new Dictionary<string, string>()
                {
                    {"trackingNumber", typeof(string).Name},
                    {"registrationDate",typeof(long).Name},
                    {"amount",typeof(long).Name},
                };
                                
                var requestModelParameters = requestContents.JsonDeserialize<Dictionary<string, object>>();
                var dataTypeDiscrepancy = requestModelParameters.Where(x => x.Value != null && expectedParameters[x.Key] != x.Value?.GetType().Name)
                   .ToDictionary(x => x.Key, x => x.Value);

                if (dataTypeDiscrepancy != null && dataTypeDiscrepancy.Count > 0)
                    throw new Exception("Invalid data type : " + string.Join(", ", dataTypeDiscrepancy.Keys));
                if (!requestModelParameters.Keys.Except(expectedParameters.Keys).Any() && !expectedParameters.Keys.Except(requestModelParameters.Keys).Any())
                {
                    requestItem = requestContents.JsonDeserialize<Request>();
                    ValidateRequest(requestItem, errorList);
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

                if (errorList.Count > 0)
                    SetUnsuccessResult(dispatcherMessage, errorList, 2, requestItem.TrackingNumber);
                else
                {
                    (bool IsSuccess, string TrxId) = await requestManager.GenerateTransactionIdBySpecialNumber(dispatcherMessage.Client, requestItem.TrackingNumber);

                    var delayValue = dispatcherMessage.ApiOptions["ShaparakCheckTrxExistDelay"].ToSafeInt();
                    if (delayValue > 0)
                        await Task.Delay(delayValue);

                    var validationResult = await requestManager.CheckTransactionIdExistanse(TrxId, dispatcherMessage.Client, dispatcherMessage.RequestId);
                    if (!validationResult.IsSuccess)                    
                        throw new MediatorException("BTM Error", validationResult.RsCode);                    
                    else
                    {
                        if (!validationResult.IsExists)
                            errorList.Add(new Errors
                            {
                                errorCode = 6,
                                errorDescription = "Not found",
                                extraData = "",
                                originalValue = "",
                                referenceName = "originalTransaction"
                            });
                        else
                        {
                            var registrationDate = ConvertTotalMillisecondToDateTime(requestItem.RegistrationDate);
                            if (!IsValidRegistrationDate(validationResult.Response.RequestDateTime, registrationDate))
                                errorList.Add(new Errors
                                {
                                    errorCode = 6,
                                    errorDescription = "Invalid data",
                                    extraData = "",
                                    originalValue = "",
                                    referenceName = "originalTransaction"
                                });
                            else
                            {
                                if (validationResult.Response.State == TransactionState.Success)
                                {
                                    var transactionResponse = validationResult.Response.Body.JsonDeserialize<ShaparakResponse>();
                                    var amount = Convert.ToInt64(requestItem.Amount).ToString();
                                    if (amount.Length > 8)
                                        amount = amount.Substring(0, 8);

                                    if (transactionResponse.amount != Convert.ToInt32(amount))
                                        errorList.Add(new Errors
                                        {
                                            errorCode = 4,
                                            errorDescription = "Invalid data",
                                            extraData = "",
                                            originalValue = "",
                                            referenceName = "amount"
                                        });

                                    if (errorList.Count == 0)
                                    {
                                        dispatcherMessage.SetExtraValue("ShaparakAmount", amount);
                                        dispatcherMessage.SetExtraValue("ShaparakTransactionId", TrxId);
                                        dispatcherMessage.SetExtraValue("ShaparakTrackingNumber", requestItem.TrackingNumber);

                                        dispatcherMessage.IsPreMediationStep = true;
                                    }
                                }
                                else if (validationResult.Response.State == TransactionState.Failed)
                                {
                                    errorList.Add(new Errors
                                    {
                                        errorCode = 6,
                                        errorDescription = "Not found",
                                        extraData = "",
                                        originalValue = "",
                                        referenceName = "originalTransaction"
                                    });
                                }
                                else if (validationResult.Response.State == TransactionState.InProgress)
                                {
                                    SetUnsuccessResult(dispatcherMessage, null, 0, requestItem.TrackingNumber);
                                    return;
                                }
                                else
                                {
                                    errorList.Add(new Errors
                                    {
                                        errorCode = 19,
                                        errorDescription = "The transaction has already been reversed.",
                                        extraData = "",
                                        originalValue = "",
                                        referenceName = "originalTransaction"
                                    });
                                }
                            }
                        }
                    }
                    if (errorList.Count > 0)
                        SetUnsuccessResult(dispatcherMessage, errorList, 2, requestItem.TrackingNumber);
                }
            }
            catch (MediatorException ex)
            {
                SetBadRequestResult(dispatcherMessage, (await requestManager.GetResultMessageByRsCode(ex.RsCode)).FaMessage);
            }
            catch (Exception ex)
            {
                SetBadRequestResult(dispatcherMessage, ex.Message);
            }
        }

        #region PrivateMethods        

        private static void SetUnsuccessResult(DispatcherMessage dispatcherMessage, List<Errors> errorList, int status, string trackingNumber)
        {
            string result = new ShaparakResponse
            {
                trackingNumber = trackingNumber,
                status = status,
                errors = errorList
            }.ToJson();
            dispatcherMessage.EndPointResponse = result;
            dispatcherMessage.ContentType = "application/json";
            dispatcherMessage.FlowState = false;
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
     
        private void ValidateRequest(Request request, List<Errors> errorList)
        {
            List<(string paramName, string paramValue, string message, int errorCode)> validationList = new List<(string paramName, string paramValue, string message, int errorCode)>();
            var emptyMandatoryParameterMessage = "The required parameter hasn't value"; var emptyMandatoryParameterErrorCode = 1;
            var invalidLenghtMessage = "Invalid input data lenght"; var invalidLenghtErrorCode = 17;
            var invalidDigitMessage = "Incorrect format or check digit"; var invalidDigitErrorCode = 2;

            if (string.IsNullOrEmpty(request.TrackingNumber))
                validationList.Add(("trackingNumber", request.TrackingNumber, emptyMandatoryParameterMessage, emptyMandatoryParameterErrorCode));
            else if (request.TrackingNumber.Length < 8 || request.TrackingNumber.Length > 64)
                validationList.Add(("trackingNumber", request.TrackingNumber, invalidLenghtMessage, invalidLenghtErrorCode));
            else if (!request.TrackingNumber.All(c => char.IsLetterOrDigit(c) || c == '_' || c == '-' || c == '.' || c == ':'))
                validationList.Add(("trackingNumber", request.TrackingNumber, invalidDigitMessage, invalidDigitErrorCode));

            if (string.IsNullOrEmpty(request.RegistrationDate))
                validationList.Add(("registrationDate", request.RegistrationDate, emptyMandatoryParameterMessage, emptyMandatoryParameterErrorCode));

            if (string.IsNullOrEmpty(request.Amount))
                validationList.Add(("amount", request.Amount, emptyMandatoryParameterMessage, emptyMandatoryParameterErrorCode));
            else if (Convert.ToInt64(request.Amount) < 1 || request.Amount.Length > 12)
                validationList.Add(("amount", request.Amount, invalidLenghtMessage, invalidLenghtErrorCode));

            if (validationList.Count > 0)
                errorList.AddRange(FillErrorObject(validationList.ToList()));
        }
       
        private List<Errors> FillErrorObject(List<(string paramName, string paramValue, string message, int errorCode)> validationList)
        {
            return validationList.Select(x => new Errors
            {
                errorCode = x.errorCode,
                errorDescription = x.message,
                extraData = "",
                originalValue = x.paramValue,
                referenceName = x.paramName
            }).ToList();
        }

        private static DateTime ConvertTotalMillisecondToDateTime(string registrationDate)
        {
            double ticks = double.Parse(registrationDate);
            TimeSpan time = TimeSpan.FromMilliseconds(ticks);
            return new DateTime(1970, 1, 1) + time;
        }

        private bool IsValidRegistrationDate(DateTime? transactionRegistrationDate, DateTime registrationDate)
        {
            if (transactionRegistrationDate.Value.Date == registrationDate.Date)
                return true;
            else if (transactionRegistrationDate.Value.Date > registrationDate.Date)
                return transactionRegistrationDate.Value.Subtract(registrationDate).TotalHours < 2;
            else if (registrationDate.Date > transactionRegistrationDate.Value.Date)
                return registrationDate.Subtract(transactionRegistrationDate.Value).TotalHours < 2;

            return false;
        }

        #endregion
    }
}

