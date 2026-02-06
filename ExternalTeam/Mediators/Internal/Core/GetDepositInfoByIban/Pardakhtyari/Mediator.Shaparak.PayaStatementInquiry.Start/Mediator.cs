using System;
using System.Net;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using System.Text.RegularExpressions;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.Shaparak.PayaStatementInquiry.Start.Models;
using Mediator.Shaparak.PayaStatementInquiry.Start.Shares;
using Mediator.Shaparak.PayaStatementInquiry.Start.Helpers;
using Mediator.Shaparak.PayaStatementInquiry.Start.Models.SubModels;

namespace Mediator.Shaparak.PayaStatementInquiry.Start
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var body = dispatcherMessage.BodyBytes.ConvertToString().Trim();

                if (Regex.IsMatch(body, ".*,\\s*}$") || Regex.IsMatch(body, ".*,\\s*]") ||
                    Regex.IsMatch(body, @",\s*(\S)\s*""") || Regex.IsMatch(body, @"({\s*{|}\s*}|\[\s*\[|\]\s*\]|\[\s*\}|\{\s*\])") || Regex.IsMatch(body, @"(}\s*([^,]?){)") ||
                    body.Count(f => f == '"') % 2 != 0 || body.SplitString(",").Select(a => a.Split(":")).Any(f => f[0].Count(f => f == '"') % 2 != 0 || f[1].Count(f => f == '"') % 2 != 0))
                    throw new MediatorException("Invalid Json", 0);
                else
                {
                    var errorItems = new List<ErrorItemWithValue>();
                    InputRequest inputRequest;
                    try
                    {
                        inputRequest = body.JsonDeserialize<InputRequest>();
                    }
                    catch (MediatorException)
                    {
                        throw new MediatorException("Invalid Json", 0);
                    }

                    var requestModelParameters = body.JsonDeserializeCheckDuplicate<Dictionary<string, object>>(errorItems, logger);

                    
                    dispatcherMessage.ApiOptions.TryGetValue("PardakhtYariIbans", out var ibans);
                    var pardakhtYariIbans = ibans?.SplitString(",").ToList();

                    var (errorList, httpStatusCode) = await Validations(dispatcherMessage, requestManager, inputRequest, body, requestModelParameters, errorItems);

                    if (errorList != null && errorList.Any())
                        SetUnsuccessfulResult(dispatcherMessage, errorList, httpStatusCode);
                    else
                    {
                        dispatcherMessage.SetExtraValue("TurnoverType", inputRequest.TurnoverType);
                        dispatcherMessage.SetExtraValue("FromAmount", inputRequest.FromAmount);
                        dispatcherMessage.SetExtraValue("ToAmount", inputRequest.ToAmount);
                        dispatcherMessage.SetExtraValue("SourceIban", inputRequest.Iban);
                        dispatcherMessage.SetExtraValue("ArticleDescription", inputRequest.ArticleDescription);
                        dispatcherMessage.SetExtraValue("VoucherDescription", inputRequest.VoucherDescription);
                        dispatcherMessage.SetExtraValue("IsShaparakRequest", true);
                        dispatcherMessage.SetExtraValue("ReferenceNumbers", inputRequest.ReferenceNumbers);

                        var outputRequest = OutputRequest.Create(inputRequest, dispatcherMessage.GetExtraValue<string>("FromDate"), dispatcherMessage.GetExtraValue<string>("ToDate"), dispatcherMessage.GetExtraValue<string>("FromTime"), dispatcherMessage.GetExtraValue<string>("ToTime"));
                        
                        dispatcherMessage.SetExtraValue("StatementInquiryRequest", outputRequest.ToSafeJson());

                        if (pardakhtYariIbans != null && pardakhtYariIbans.Any() && pardakhtYariIbans.Contains(inputRequest.Iban))
                            dispatcherMessage.MediatorIndex = 2;
                        else
                        {
                            var getAccountInfoLight = GetAccountInfoLight.Create(inputRequest.Iban);
                            dispatcherMessage.SetExtraValue($"REQUEST-MEDIATOR.SHAPARAK.STATEMENTINQUIRY.GETACCOUNTINFOLIGHT", getAccountInfoLight.ToSafeJson());
                        }

                        dispatcherMessage.IsPreMediationStep = true;
                    }
                }

                dispatcherMessage.ContentType = "application/json";
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException("Your operation failed due to the a problem", 0);
            }
        }

        #region Validation

        public Dictionary<string, string> ExpectedParameters()
        {
            return new Dictionary<string, string>()
                    {
                        {"iban", "String"},
                        {"fromDate","Int64"},
                        {"toDate","Int64"},
                        {"fromAmount","Int64"},
                        {"toAmount","Int64"},
                        {"voucherDescription","String"},
                        {"articleDescription","String"},
                        {"referenceNumbers","JArray"},
                        {"offset","Int64"},
                        {"pageSize","Int64"},
                        {"turnoverType","Int64"}
                    };
        }

        public Dictionary<string, List<string>> RegexMatchs()
        {
            return new Dictionary<string, List<string>>
                            {
                              {"iban",new List<string>{ "(?<=\"iban\":\")[^\"]+(?=\",)", "(?<=\"iban\":)\\s*?null","(?<=\"iban\":\")[^\"]+"}},
                              {"fromDate",new List<string> { "(?<=\"fromDate\":)[^,\\\"a-z]*(?=\\,)", "(?<=\"fromDate\":)\\s*?null","(?<=\"fromDate\":)[^,\\\"a-z]*" }},
                              {"toDate",new List<string> { "(?<=\"toDate\":)[^,\\\"a-z]*(?=\\,)", "(?<=\"toDate\":)\\s*?null","(?<=\"toDate\":)[^,\\\"a-z]*" }},
                              {"offset",new List<string> { "(?<=\"offset\":)[^,\\\"a-z]*(?=\\,)", "(?<=\"offset\":)\\s*?null","(?<=\"offset\":)[^,\\\"a-z]*" }},
                              {"pageSize",new List<string> { "(?<=\"pageSize\":)[^,\\\"a-z]*(?=\\,)", "(?<=\"pageSize\":)\\s*?null","(?<=\"pageSize\":)[^,\\\"a-z]*" }},
                              //{"fromAmount",new List<string> { "(?<=\"fromAmount\":)[^,\\\"a-z]*(?=\\,)", "(?<=\"fromAmount\":)\\s*?null","(?<=\"fromAmount\":)[^,\\\"a-z]*" }},
                              //{"toAmount",new List<string> { "(?<=\"toAmount\":)[^,\\\"a-z]*(?=\\,)", "(?<=\"toAmount\":)\\s*?null","(?<=\"toAmount\":)[^,\\\"a-z]*" }},
                              //{"voucherDescription",new List<string> { "(?<=\"voucherDescription\":\")[^\"]+(?=\",)", "(?<=\"voucherDescription\":)\\s*?null","(?<=\"voucherDescription\":\")[^\"]+" }},
                              //{"articleDescription",new List<string> { "(?<=\"articleDescription\":\")[^\"]+(?=\",)", "(?<=\"articleDescription\":)\\s*?null" ,"(?<=\"articleDescription\":\")[^\"]+"}},
                              //{"referenceNumbers",new List<string> { "(?<=\"referenceNumbers\":\\[)[^\\]]*?(?=\\],)", "(?<=\"referenceNumbers\":)\\s*?null","(?<=\"referenceNumbers\":\\[)[^\\]]*?" }},
                              //{"turnoverType",new List<string> { "(?<=\"turnoverType\":)[^,\\\"a-z]*(?=\\,)", "(?<=\"turnoverType\":)\\s*?null","(?<=\"turnoverType\":)[^,\\\"a-z]*"}}
                            };
        }

        public async Task<(List<Error>, HttpStatusCode)> Validations(DispatcherMessage dispatcherMessage, IRequestManager requestManager, InputRequest inputRequest, string body, Dictionary<string, object> requestModelParameters, List<ErrorItemWithValue> errorItems)
        {
            var errorList = new List<Error>();

            if (errorItems != null && errorItems.Any())
            {
                foreach (var item in errorItems)
                    errorList.Add(Error.Set(3, "The required parameter is duplicate", $"{item.ParamName}:{(item.Values.FirstOrDefault() ?? "null")}"));

                return (errorList, HttpStatusCode.BadRequest);
            }
            else
            {
                var expectedParameters = ExpectedParameters();
                var expectedResult = requestModelParameters.Keys.Except(expectedParameters.Keys).ToList();

                if (expectedResult.Any() || expectedParameters.Keys.Except(requestModelParameters.Keys).Any(x => x != "referenceNumbers" && x != "articleDescription" && x != "voucherDescription" && x != "fromAmount" && x != "toAmount" && x != "turnoverType"))
                {

                    if (expectedResult != null && expectedResult.Count > 0)
                    {
                        foreach (var item in expectedResult)
                            errorList.Add(Error.Set(6, "Unknown parameter", item));

                        return (errorList, HttpStatusCode.BadRequest);
                    }

                    var missedMandatoryFields = expectedParameters.Keys.Except(requestModelParameters.Keys).ToList()?.Where(x => x != "referenceNumbers" && x != "articleDescription" && x != "voucherDescription" && x != "fromAmount" && x != "toAmount" && x != "turnoverType").ToList();
                    if (missedMandatoryFields != null && missedMandatoryFields.Count > 0)
                    {
                        foreach (var item in missedMandatoryFields)
                            errorList.Add(Error.Set(1, "The required parameter hasn't been entered", item));

                        return (errorList, HttpStatusCode.OK);
                    }
                }

                var dataTypeDiscrepancy = requestModelParameters.Where(x => x.Value != null && expectedParameters[x.Key] != x.Value?.GetType().Name && x.Key != "turnoverType")
                   .ToDictionary(x => x.Key, x => x.Value);

                if (dataTypeDiscrepancy != null && dataTypeDiscrepancy.Any())
                {
                    foreach (var item in dataTypeDiscrepancy)
                        errorList.Add(Error.Set(5, "Invalid data type", item.Key));

                    return (errorList, HttpStatusCode.BadRequest);
                }
                else
                {
                    var tempInput = Regex.Replace(body, @"(?<=\"")\s*(?=\:)", "");
                    tempInput = Regex.Replace(tempInput, @"(?<=\:)\s*(?=\\*?)", "");
                    tempInput = Regex.Replace(tempInput, @"\s*(?=\,)", "");

                    var regexMatchs = RegexMatchs();

                    foreach (var rgx in regexMatchs)
                    {
                        var addError = false;
                        foreach (var item in rgx.Value)
                        {
                            var r = Regex.Match(tempInput, item, RegexOptions.IgnoreCase);
                            if (r.Success)
                            {
                                addError = false;
                                break;
                            }
                            else
                                addError = true;
                        }

                        if (addError)
                        {
                            errorList.Add(Error.Set(0, "The required parameter not valid", $"{rgx.Key}"));
                        }
                    }

                    if (errorList is null || !errorList.Any())
                    {
                        await BadRequestValidation(requestManager, inputRequest);
                           
                        inputRequest.Validate(errorList);

                        if (errorList != null && errorList.Any())
                            return (errorList, HttpStatusCode.OK);

                        var fromDate = inputRequest.FromDate.TimeStampToLocalTime();
                        var toDate = inputRequest.ToDate.TimeStampToLocalTime();
                        if (fromDate <= toDate && (toDate.Date - fromDate.Date).Days <= 31)
                        {
                            var shamsiFromDate = fromDate.GetShamsiDateString().AddSlashToDateString();
                            var shamsiToDate = toDate.GetShamsiDateString().AddSlashToDateString();
                            dispatcherMessage.SetExtraValue("FromDate", shamsiFromDate);
                            dispatcherMessage.SetExtraValue("ToDate", shamsiToDate);

                            dispatcherMessage.SetExtraValue("FromTime", fromDate.ToString("HH:mm:ss"));
                            dispatcherMessage.SetExtraValue("ToTime", toDate.ToString("HH:mm:ss"));
                        }
                    }
                }
            }

            return (errorList, HttpStatusCode.OK);
        }

        private void SetUnsuccessfulResult(DispatcherMessage dispatcherMessage, List<Error> errorList, HttpStatusCode httpStatusCode)
        {
            var result = Result.Set(errorList);
            dispatcherMessage.EndPointResponse = result.ToSafeJson();
            dispatcherMessage.FlowState = false;
            dispatcherMessage.IsPreMediationStep = false;
            dispatcherMessage.StatusCode = httpStatusCode;
        }

        private async Task BadRequestValidation(IRequestManager requestManager, InputRequest inputRequest)
        {
            if (inputRequest is null)
            {
                var message = await requestManager.GetResultMessageByRsCode(1038);
                throw new MediatorException(message.EnMessage, 0);
            }

            if (!string.IsNullOrWhiteSpace(inputRequest.TurnoverType) && (!int.TryParse(inputRequest.TurnoverType, out int intTurnoverType) || !Enum.IsDefined(typeof(TurnoverType), intTurnoverType)))
            {
                throw new MediatorException("Invalid TurnoverType", 0);
            }
        }

        #endregion
    }
}