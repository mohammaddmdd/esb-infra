using System.Text.RegularExpressions;
using Fanap.IPG.Common.Exceptions;
using Fanap.IPG.Common.IPGApplication;

namespace Fanap.IPG.Common
{
    public class Validation
    {
        public static bool IsInt(string input)
        {
            int result;
            return int.TryParse(input, out result);
        }
        public static bool IsInt(string input, out int result)
        {
            return int.TryParse(input, out result);
        }
        public static bool IsUlong(string input)
        {
            ulong result;
            return ulong.TryParse(input, out result);
        }
        public static bool IsUlong(string input, out ulong result)
        {
            return ulong.TryParse(input, out result);
        }

        public static bool IsValidCardNumber(string cardNumber)
        {
            if (CommonUtility.GetBank(cardNumber.Substring(0, 6)) == null)
                return false;
            Regex regex = new Regex(@"\b\d{16,19}\b");
            if (cardNumber == "" || !regex.IsMatch(cardNumber))
                return false;
            return true;
        }
        public static bool IsValidPin2(string pin2)
        {
            string pin2Pattern = SettingsManagement.GetSettings<IFanapIpgCommonSetting>().Pin2Pattern;
            return CommonUtility.CheckPattern(pin2, pin2Pattern);
        }
        public static bool IsValidCvv2(string cvv2)
        {
            string cvv2Pattern = SettingsManagement.GetSettings<IFanapIpgCommonSetting>().Cvv2Pattern;
            return CommonUtility.CheckPattern(cvv2, cvv2Pattern);
        }
        public static bool IsValidExpireMonth(string expireMonth, out int intExpireMonth)
        {
            if (!IsInt(expireMonth, out intExpireMonth) || intExpireMonth <= 0 || intExpireMonth > 12)
                return false;
            return true;
        }
        public static bool IsValidExpireMonth(string expireMonth)
        {
            int intExpireMonth;
            if (!IsInt(expireMonth, out intExpireMonth) || intExpireMonth <= 0 || intExpireMonth > 12)
                return false;
            return true;
        }
        public static bool IsValidExpireYear(string expireYear, out int intExpireYear)
        {
            //Check the limition
            if (!IsInt(expireYear, out intExpireYear) || intExpireYear <= 1380 || intExpireYear > 3000)
                return false;
            return true;
        }
        public static bool IsValidExpireYear(string expireYear)
        {
            int intExpireYear;
            //Check the limition
            if (!IsInt(expireYear, out intExpireYear) || intExpireYear <= 1380 || intExpireYear > 3000)
                return false;
            return true;
        }
        /// <summary>
        /// Check Card elements and throw suitable LocalException and return expireMonth and expireYear in intExpireMonth and intExpireYear
        /// </summary>
        public static void CheckCardValues(string TDESKey,string cardNumber, string pin2, string cvv2, string expireMonth, string expireYear, out int intExpireMonth, out int intExpireYear)
        {
            if (!Validation.IsValidCardNumber(cardNumber)) throw new LocalException("", MessageText.BAD_ARGUMENT_SENDED, "cardNumber", cardNumber);
            if (!Validation.IsValidPin2(pin2)) throw new LocalException("", MessageText.BAD_ARGUMENT_SENDED);
            if (!Validation.IsValidCvv2(cvv2)) throw new LocalException("", MessageText.BAD_ARGUMENT_SENDED);
            if (!Validation.IsValidExpireMonth(expireMonth, out intExpireMonth)) throw new LocalException("", MessageText.BAD_ARGUMENT_SENDED, "ExpireMonth", expireMonth.Encrypt3DES(TDESKey));
            if (!Validation.IsValidExpireYear(expireYear, out intExpireYear)) throw new LocalException("", MessageText.BAD_ARGUMENT_SENDED, "ExpireYear", expireYear.Encrypt3DES(TDESKey));
        }
        /// <summary>
        /// Check Card elements and throw suitable LocalException
        /// </summary>
        public static void CheckCardValues(string cardNumber, string pin2, string cvv2, string expireMonth, string expireYear)
        {
            if (!Validation.IsValidCardNumber(cardNumber)) throw new LocalException("", MessageText.BAD_ARGUMENT_SENDED, "cardNumber", cardNumber);
            if (!Validation.IsValidPin2(pin2)) throw new LocalException("", MessageText.BAD_ARGUMENT_SENDED);
            if (!Validation.IsValidCvv2(cvv2)) throw new LocalException("", MessageText.BAD_ARGUMENT_SENDED);
            if (!Validation.IsValidExpireMonth(expireMonth)) throw new LocalException("", MessageText.BAD_ARGUMENT_SENDED, "ExpireMonth", expireMonth);
            if (!Validation.IsValidExpireYear(expireYear)) throw new LocalException("", MessageText.BAD_ARGUMENT_SENDED, "ExpireYear", expireYear);
        }

        public static bool IsValidClientIP(string clientIP)
        {
            if (string.IsNullOrEmpty(clientIP) || clientIP.Length < 7)
                return false;
            return true;
        }
        public static bool IsValidEmail(string email)
        {
            if (string.IsNullOrEmpty(email) && email.Length < 6)
                return false;
            Regex regex = new Regex("^([\\w-\\.]+)@((\\[[0-9]{1,3}\\.[0-9]{1,3}\\.[0-9]{1,3}\\.)|(([\\w-]+\\.)+))([a-zA-Z]{2,4}|[0-9]{1,3})(\\]?)$");
            return regex.IsMatch(email);
        }
        public static bool IsValidAmount(string amount)
        {
            decimal decAmount;
            if (!decimal.TryParse(amount, out decAmount) || decAmount <= 0)
                return false;
            return true;
        }
        

        public static bool ContainsSpace(string strToCheck)
        {
            Regex pattern = new Regex("[ \t]+");
            return pattern.IsMatch(strToCheck);
        }
        public static bool ContainsArabicPersianCharacter(string strToCheck)
        {
            Regex pattern = new Regex("[\u0600-\u06FF]+");
            return pattern.IsMatch(strToCheck);
        }

        public static bool CheckCardNumber(string cardNumber)
        {
            Regex regex = new Regex(@"^(\d{16}|\d{19})$");
            if (cardNumber == "" || !regex.IsMatch(cardNumber))
                return false;
            if (CommonUtility.GetBank(cardNumber.Substring(0, 6)) == null)
                return false;
            return true;
        }

        public static bool CheckDigitVerification(string value)
        {
            char[] valueArray = value.ToCharArray();
            int checkDigit = (valueArray[valueArray.Length - 1] - '0');
            int temp = 2;
            int calcCD = 0;
            for (int i = valueArray.Length - 2; i >= 0; i--)
            {
                calcCD += temp * (valueArray[i] - '0');
                temp++;
                if (temp == 8)
                    temp = 2;
            }
            calcCD %= 11;
            if (calcCD < 2)
                calcCD = 0;
            else
                calcCD = 11 - calcCD;
            return (calcCD == checkDigit);
        }
    }
}
