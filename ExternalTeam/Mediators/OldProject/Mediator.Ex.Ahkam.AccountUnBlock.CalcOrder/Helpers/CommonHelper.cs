using System;
using System.Linq;
using System.Text.RegularExpressions;

namespace Mediator.Ex.Ahkam.AccountUnBlock.CalcOrder.Helpers
{
    public static class CommonHelper
    {
        public static (bool hasError, int? errorCode) ValidateAccountNumber(string accountNumber, string bankId, string[] edghamBankCodes)
        {
            accountNumber = "ir" + accountNumber;
            if (ValidateSheba(accountNumber))
            {
                var shebaBankId = accountNumber.Substring(4, 3);
                if (shebaBankId == bankId)
                    return (true, null);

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

        private static bool ValidateSheba(string sheba)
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