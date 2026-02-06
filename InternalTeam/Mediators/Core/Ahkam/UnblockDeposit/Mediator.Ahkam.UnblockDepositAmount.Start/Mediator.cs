using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Mediator.Ahkam.UnblockDepositAmount.Start
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var request = dispatcherMessage.BodyBytes.ConvertToString();
                var requestItem = request.JsonDeserialize<RequestModel>();
                var mediatorOptions = dispatcherMessage.ApiOptions;
                var bankId = mediatorOptions["BankId"];

                var (hasError, response) = await IsBadRequest(requestManager, requestItem, bankId, dispatcherMessage);
                if (hasError)
                {
                    dispatcherMessage.EndPointResponse = response;
                    dispatcherMessage.FlowState = false;
                    dispatcherMessage.StatusCode = System.Net.HttpStatusCode.BadRequest;
                    return;
                }

                dispatcherMessage.SetExtraValue("PersonType", requestItem.PersonType.ToString());
                dispatcherMessage.SetExtraValue("DepositNumberOrIBAN", "IR" + requestItem.AccountNumber);
                dispatcherMessage.SetExtraValue("UnBlockDepositRequest", request);
                dispatcherMessage.IsPreMediationStep = true;
                dispatcherMessage.ContentType = "application/json";
            }
            catch (MediatorException me)
            {
                logger.LogWarning(me, me.Message);
                var message = await requestManager.GetResultMessageByRsCode(me.RsCode);
                dispatcherMessage.EndPointResponse = new { ErrorCode = 0, ErrorMessage = message.FaMessage }.ToJson();
                dispatcherMessage.FlowState = false;
                dispatcherMessage.StatusCode = System.Net.HttpStatusCode.BadRequest;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch("UnblockDepositStart", ex);
                var message = await requestManager.GetResultMessageByRsCode(0);
                dispatcherMessage.EndPointResponse = new { ErrorCode = message.RsCode, ErrorMessage = message.FaMessage }.ToJson();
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
                    return (true, null);

                var edghamBankCodes = dispatcherMessage.ApiOptions.ContainsKey("EdghamBankCodes")
                    ? dispatcherMessage.ApiOptions["EdghamBankCodes"]?.Split(',')
                    : null;

                if (edghamBankCodes == null || edghamBankCodes.All(item => item != shebaBankId))
                {
                    return (false, 4);
                }
            }
            else
            {
                return (false, 3);
            }
            return (true, null);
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

        private async Task<(bool hasError, string response)> IsBadRequest(IRequestManager requestManager, RequestModel model, string bankId, DispatcherMessage dispatcherMessage)
        {
            string response = string.Empty;
            if (string.IsNullOrEmpty(model.Organization) || !int.TryParse(model.Organization, out int organization) || !Enum.IsDefined(typeof(Organizations), organization))
            {
                var message = await requestManager.GetThirdPartyResultMessages("Ahkam", "1");
                response = new { ErrorCode = 1, ErrorMessage = message.FaMessage }.ToJson();
                return (true, response);
            }

            var letterNumbercastResult = decimal.TryParse(model.LetterNumber, out decimal integetLetterNumber);

            if (string.IsNullOrEmpty(model.LetterNumber) || model.LetterNumber.Length != 16 || !letterNumbercastResult || integetLetterNumber == 0)
            {
                var message = await requestManager.GetThirdPartyResultMessages("Ahkam", "2");
                response = new { ErrorCode = 2, ErrorMessage = message.FaMessage }.ToJson();
                return (true, response);
            }

            var blockLetterNumberCastResult = decimal.TryParse(model.BlockLetterNumber, out decimal integerBlockNumber);
            if (string.IsNullOrEmpty(model.BlockLetterNumber) || model.BlockLetterNumber.Length != 16 || !blockLetterNumberCastResult || integerBlockNumber == 0)
            {
                var message = await requestManager.GetThirdPartyResultMessages("Ahkam", "2");
                response = new { ErrorCode = 2, ErrorMessage = message.FaMessage }.ToJson();
                return (true, response);
            }

            if (string.IsNullOrEmpty(model.AccountNumber) || model.AccountNumber.Length != 24 || model.AccountNumber.Any(char.IsLetter))
            {
                var message = await requestManager.GetThirdPartyResultMessages("Ahkam", "3");
                response = new { ErrorCode = 3, ErrorMessage = message.FaMessage }.ToJson();
                return (true, response);
            }
            else
            {
                var (valid, errorCode) = ValidateAccountNumber(model.AccountNumber, bankId, dispatcherMessage);
                if (!valid)
                {
                    var message = await requestManager.GetThirdPartyResultMessages("Ahkam", errorCode.ToSafeString());

                    response = new { ErrorCode = errorCode, ErrorMessage = message.FaMessage }.ToJson();
                    return (true, response);
                }
            }


            if (string.IsNullOrEmpty(model.PersonType) || !int.TryParse(model.PersonType, out int personType) || !Enum.IsDefined(typeof(PersonTypes), personType))
            {
                response = new { ErrorCode = 16, ErrorMessage = "نوع فرد معتبر نمیباشد." }.ToJson();
                return (true, response);
            }

            if (model.IsReal == null)
            {
                response = new { ErrorCode = 0, ErrorMessage = "خطا در اطلاعات ورودی" }.ToJson();
                return (true, response);
            }

            return (false, response);
        }
    }
}
