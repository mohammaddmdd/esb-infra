using System;
using System.Linq;
using System.Text.RegularExpressions;
using Mediator.Ex.Ahkam.AccountInquiry.CalcOrder.Shared;

namespace Mediator.Ex.Ahkam.AccountInquiry.CalcOrder.Helpers
{
    public static class CommonHelper
    {
        public static (bool hasError, int? errorCode) ValidateAccountNumber(string accountNumber, string bankId, string[] edghamBankCodes)
        {
            accountNumber = $"{AccountInquiryConsts.IrValue}" + accountNumber;
            var shebaValidated = ValidateSheba(accountNumber);
            if (shebaValidated)
            {
                var shebaBankId = accountNumber.Substring(4, 3);
                if (shebaBankId == bankId)
                    return (false, null);

                if (edghamBankCodes == null || edghamBankCodes.All(item => item != shebaBankId))
                {
                    return (true, (int)AhkamRscodeType.TheAccountDoesNotExist);
                }
            }
            else
            {
                return (true, (int)AhkamRscodeType.TheShebaNumberIsInvalid);
            }
            return (false, null);
        }
        private static bool ValidateSheba(string sheba)
        {
            var isSheba = Regex.IsMatch(sheba, "^[a-zA-Z]{2}\\d{2} ?\\d{4} ?\\d{4} ?\\d{4} ?\\d{4} ?[\\d]{0,2}", RegexOptions.Compiled);
            if (!isSheba)
                return false;
            var get4FirstDigit = sheba.Substring(0, 4);
            var replacedGet4FirstDigit = get4FirstDigit.ToLower().Replace("i", "18").Replace("r", "27");
            var removedShebaFirst4Digit = sheba.Replace(get4FirstDigit, "");
            var newSheba = removedShebaFirst4Digit + replacedGet4FirstDigit;
            var finalReminder = Convert.ToDecimal(newSheba) % 97;
            return finalReminder == 1;
        }
    }
}


