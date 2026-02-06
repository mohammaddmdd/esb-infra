using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Options;

namespace Mediator.Ahkam.AccountInquiry.Start
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {

                dispatcherMessage.ContentType = "application/json";

                var requestItem = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();
                if (string.IsNullOrEmpty(requestItem.Organization) || !int.TryParse(requestItem.Organization, out int organization) || !Enum.IsDefined(typeof(Organizations), organization))
                {
                    var message = await requestManager.GetThirdPartyResultMessages("Ahkam", "1");
                    dispatcherMessage.EndPointResponse = new { ErrorCode = 1, ErrorMessage = message.FaMessage }.ToJson();
                    dispatcherMessage.FlowState = false;
                    dispatcherMessage.StatusCode = System.Net.HttpStatusCode.BadRequest;

                    return;
                }

                var castResult = decimal.TryParse(requestItem.LetterNumber, out decimal result);
                if (string.IsNullOrEmpty(requestItem.LetterNumber) || requestItem.LetterNumber.Length != 16 || !castResult || result == 0)
                {
                    var message = await requestManager.GetThirdPartyResultMessages("Ahkam", "2");
                    dispatcherMessage.EndPointResponse = new { ErrorCode = 2, ErrorMessage = message.FaMessage }.ToJson();
                    dispatcherMessage.FlowState = false;
                    dispatcherMessage.StatusCode = System.Net.HttpStatusCode.BadRequest;
                    return;
                }
                if (requestItem.AccountNumber.Length != 24 || string.IsNullOrEmpty(requestItem.AccountNumber) || requestItem.AccountNumber.Any(char.IsLetter))
                {
                    var message = await requestManager.GetThirdPartyResultMessages("Ahkam", "3");
                    dispatcherMessage.EndPointResponse = new { ErrorCode = 3, ErrorMessage = message.FaMessage }.ToJson();
                    dispatcherMessage.FlowState = false;
                    dispatcherMessage.StatusCode = System.Net.HttpStatusCode.BadRequest;
                    return;

                }
                else
                {
                    var mediatorOptions = dispatcherMessage.ApiOptions;
                    var bankId = mediatorOptions["BankId"];

                    var (hasError, errorCode) = ValidateAccountNumber(requestItem.AccountNumber, bankId, dispatcherMessage);
                    if (hasError)
                    {
                        var message = await requestManager.GetThirdPartyResultMessages("Ahkam", errorCode.ToSafeString());

                        dispatcherMessage.EndPointResponse = new { ErrorCode = errorCode, ErrorMessage = message.FaMessage }.ToJson();
                        dispatcherMessage.FlowState = false;
                        dispatcherMessage.StatusCode = System.Net.HttpStatusCode.BadRequest;
                        return;
                    }
                }

                if (string.IsNullOrEmpty(requestItem.PersonType) || !int.TryParse(requestItem.PersonType, out int personType) || !Enum.IsDefined(typeof(PersonTypes), personType))
                {
                    dispatcherMessage.EndPointResponse = new { ErrorCode = 16, ErrorMessage = "نوع فرد معتبر نمی باشد." }.ToJson();
                    dispatcherMessage.FlowState = false;
                    dispatcherMessage.StatusCode = System.Net.HttpStatusCode.BadRequest;
                    return;
                }

                if (requestItem.IsReal == null)
                {
                    dispatcherMessage.EndPointResponse = new { ErrorCode = 0, ErrorMessage = "نوع درخواست معتبر نمی باشد." }.ToJson();
                    dispatcherMessage.FlowState = false;
                    dispatcherMessage.StatusCode = System.Net.HttpStatusCode.BadRequest;
                    return;
                }

                dispatcherMessage.SetExtraValue("PersonCode", requestItem.PersonCode);
                dispatcherMessage.SetExtraValue("PersonType", requestItem.PersonType);
                dispatcherMessage.SetExtraValue("DepositNumberOrIBAN", "IR" + requestItem.AccountNumber);
                dispatcherMessage.IsPreMediationStep = true;
            }
            catch (MediatorException me)
            {
                logger.LogWarning(me, me.Message);
                dispatcherMessage.EndPointResponse = new { ErrorCode = 0, ErrorMessage = "اطلاعات ورودی اشتباه می باشد." }.ToJson();
                dispatcherMessage.FlowState = false;
                dispatcherMessage.StatusCode = System.Net.HttpStatusCode.BadRequest;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch("AccountInquiryStart", ex);
                dispatcherMessage.EndPointResponse = new { ErrorCode = 0, ErrorMessage = "اطلاعات ورودی اشتباه می باشد." }.ToJson();
                dispatcherMessage.FlowState = false;
                dispatcherMessage.StatusCode = System.Net.HttpStatusCode.BadRequest;
            }
        }

        private (bool hasError, int? errorCode) ValidateAccountNumber(string accountNumber, string bankId, DispatcherMessage dispatcherMessage)
        {
            accountNumber = "ir" + accountNumber;
            if (ValidateSheba(accountNumber))
            {
                var shebaBankId = accountNumber.Substring(4, 3);
                if (shebaBankId == bankId)
                    return (false, null);

                var edghamBankCodes = dispatcherMessage.ApiOptions.ContainsKey("EdghamBankCodes")
                    ? dispatcherMessage.ApiOptions["EdghamBankCodes"]?.Split(',')
                    : null;

                if (edghamBankCodes == null || edghamBankCodes.All(item => item != shebaBankId))
                {
                    return (true, 4);
                }
            }
            else
            {
                return (true, 3);
            }
            return (false, null);
        }
        private bool ValidateSheba(string sheba)
        {
            var isSheba = Regex.IsMatch(sheba, "^[a-zA-Z]{2}\\d{2} ?\\d{4} ?\\d{4} ?\\d{4} ?\\d{4} ?[\\d]{0,2}", RegexOptions.Compiled);
            if (!isSheba)
                return false;
            var get4FirstDigit = sheba.Substring(0, 4);
            var replacedGet4FirstDigit = get4FirstDigit.ToLower().Replace("i", "18").Replace("r", "27");
            var removedShebaFirst4Digit = sheba.Replace(get4FirstDigit, "");
            var newSheba = removedShebaFirst4Digit + replacedGet4FirstDigit;
            var finalLongData = Convert.ToDecimal(newSheba);
            var finalReminder = finalLongData % 97;
            if (finalReminder == 1)
                return true;
            return false;
        }
    }
}

