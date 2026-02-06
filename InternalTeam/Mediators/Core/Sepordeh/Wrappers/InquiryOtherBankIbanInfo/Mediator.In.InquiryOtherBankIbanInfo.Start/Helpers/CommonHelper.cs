using System;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System.Text.RegularExpressions;
using Mediator.In.InquiryOtherBankIbanInfo.Start.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Linq;

namespace Mediator.In.InquiryOtherBankIbanInfo.Start.Helpers
{
    public class CommonHelper
    {
        public static void ValidateIban(InputRequestModel inputRequestModel, DispatcherMessage dispatcherMessage)
        {
            inputRequestModel.Iban = !inputRequestModel.Iban.ToLower().Contains("ir")? "ir" + inputRequestModel.Iban: inputRequestModel.Iban;
            if (IsSheba(inputRequestModel.Iban))
            {
                var shebaBankId = inputRequestModel.Iban.Substring(4, 3);
                if (!dispatcherMessage.ApiOptions["BankIds"].Split(",").Any(x =>x == shebaBankId))
                throw new MediatorException("Invalid Iban", 1128);
                 
            }
            else
                throw new MediatorException("Invalid Iban", 1128);
            
        }

        private static bool IsSheba(string sheba)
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
