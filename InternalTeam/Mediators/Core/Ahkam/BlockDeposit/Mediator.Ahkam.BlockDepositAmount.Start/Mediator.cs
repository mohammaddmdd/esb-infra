using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Models;
using Newtonsoft.Json.Linq;
using System.Linq;
using System.Text.RegularExpressions;
using System.Globalization;
using ServiceBus.ApiGateway.Core.Business.Options;

namespace Mediator.Ahkam.BlockDepositAmount.Start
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

                var ahkamError = await IsBadRequest(requestManager, requestItem, bankId, dispatcherMessage);

                if (ahkamError.IsError)
                {
                    dispatcherMessage.EndPointResponse = ahkamError.AhkamError.ToJson();
                    dispatcherMessage.FlowState = false;
                    dispatcherMessage.StatusCode = System.Net.HttpStatusCode.BadRequest;
                    return;
                }

                JProperty property = JObject.Parse(request).Properties().SingleOrDefault(x => x.Name == "IsReal");
                string isReal = string.Empty;
                if (property != null)
                    isReal = property.Value.ToString();
                if (isReal != "1" && isReal != "0" && isReal?.ToLower() != "true" && isReal?.ToLower() != "false")
                {
                    dispatcherMessage.EndPointResponse = (new AhkamError("نوع درخواست معتبر نمیباشد.", 0)).ToJson();
                    dispatcherMessage.FlowState = false;
                    dispatcherMessage.StatusCode = System.Net.HttpStatusCode.BadRequest;
                    return;
                }

                dispatcherMessage.SetExtraValue("PersonType", requestItem.PersonType);
                dispatcherMessage.SetExtraValue("DepositNumberOrIBAN", "IR" + requestItem.AccountNumber);
                dispatcherMessage.IsPreMediationStep = true;
                dispatcherMessage.ContentType = "application/json";

            }
            catch (MediatorException ex)
            {
                logger.LogWarning(ex, ex.Message);
                var message = await requestManager.GetResultMessageByRsCode(ex.RsCode);
                dispatcherMessage.EndPointResponse = new AhkamError(message.FaMessage, 0).ToJson();
                dispatcherMessage.FlowState = false;
                dispatcherMessage.StatusCode = System.Net.HttpStatusCode.BadRequest;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                dispatcherMessage.EndPointResponse = new AhkamError(ex.Message, 0).ToJson();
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

        private async Task<(bool IsError, AhkamError AhkamError)> IsBadRequest(IRequestManager requestManager, RequestModel requestItem, string bankId, DispatcherMessage dispatcherMessage)
        {
            Message message;

            if (string.IsNullOrEmpty(requestItem.Organization) || !int.TryParse(requestItem.Organization, out int organization) || !Enum.IsDefined(typeof(Organizations), organization))
            {
                message = await requestManager.GetThirdPartyResultMessages("Ahkam", "1");
                return (true, new AhkamError(message.FaMessage, 1));
            }

            if (string.IsNullOrEmpty(requestItem.LetterNumber) || requestItem.LetterNumber.Length != 16 ||
                !long.TryParse(requestItem.LetterNumber, out long letterNumber) || letterNumber == 0)
            {
                message = await requestManager.GetThirdPartyResultMessages("Ahkam", "2");
                return (true, new AhkamError(message.FaMessage, 2));
            }

            if (string.IsNullOrEmpty(requestItem.AccountNumber) || requestItem.AccountNumber.Length != 24 || requestItem.AccountNumber.Any(char.IsLetter))
            {
                message = await requestManager.GetThirdPartyResultMessages("Ahkam", "3");
                return (true, new AhkamError(message.FaMessage, 3));
            }
            else
            {

                var (hasError, errorCode) = ValidateAccountNumber(requestItem.AccountNumber, bankId, dispatcherMessage);
                if (hasError)
                {
                    message = await requestManager.GetThirdPartyResultMessages("Ahkam", errorCode.ToSafeString());
                    return (true, new AhkamError(message.FaMessage, (int)errorCode));
                }
            }

            if (string.IsNullOrEmpty(requestItem.PersonType) || !int.TryParse(requestItem.PersonType, out int personType) || !Enum.IsDefined(typeof(PersonTypes), personType))
                return (true, new AhkamError("نوع فرد معتبر نمیباشد.", 16));


            if (!requestItem.BlockAmount.HasValue || (requestItem.BlockAmount.HasValue && requestItem.BlockAmount <= 0))
            {
                message = await requestManager.GetThirdPartyResultMessages("Ahkam", "8");
                return (true, new AhkamError(message.FaMessage, 8));
            }

            if (requestItem.BlockAmount % 1 != 0)
            {
                message = await requestManager.GetThirdPartyResultMessages("Ahkam", "18");
                return (true, new AhkamError(message.FaMessage, 18));
            }

            if (!string.IsNullOrEmpty(requestItem.DueDate))
            {
                var isValidDueDate = DateTime.TryParse(requestItem.DueDate.ToGregorianDateTimeStringWithFormat("yyyy/MM/dd", "yyyy/MM/dd"), out DateTime gregorianDueDate);
                if (!isValidDueDate || requestItem.DueDate.Length != 10 || !DateTime.TryParseExact(requestItem.DueDate, "yyyy/MM/dd", new CultureInfo("fa-IR"), DateTimeStyles.None, out var dueDate))
                {
                    message = await requestManager.GetThirdPartyResultMessages("Ahkam", "9");
                    return (true, new AhkamError(message.FaMessage, 9));
                }

                if (gregorianDueDate.Date < DateTime.Now.Date)
                {
                    message = await requestManager.GetThirdPartyResultMessages("Ahkam", "10");
                    return (true, new AhkamError(message.FaMessage, 10));
                }
            }


            if (!requestItem.IsReal.HasValue)
                return (true, new AhkamError("نوع درخواست معتبر نمیباشد.", 0));


            return (false, null);
        }

    }

}
