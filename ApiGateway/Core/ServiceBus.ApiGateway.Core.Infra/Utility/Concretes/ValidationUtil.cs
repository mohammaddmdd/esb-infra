using System;
using System.Text.RegularExpressions;
using ServiceBus.ApiGateway.Core.Infra.Uitlity.Core.Interfaces;

namespace ServiceBus.ApiGateway.Core.Infra.Utility.Concretes
{
    public class ValidationUtil : IValidationUtil
    {
        public bool IsNationalCodeValid(string nationalCode)
        {
            bool flag;
            try
            {
                int sum = 0;
                int i = nationalCode.Length;
                char chr;
                bool flag1;
                while (true)
                {
                    flag1 = i > 1;
                    if (!flag1)
                    {
                        break;
                    }
                    chr = nationalCode[nationalCode.Length - i];
                    sum += i * int.Parse(chr.ToString());
                    i--;
                }
                int checkDigit = sum % 11;
                flag1 = checkDigit >= 2;
                bool isValid;
                if (flag1)
                {
                    chr = nationalCode[nationalCode.Length - 1];
                    isValid = checkDigit == 11 - int.Parse(chr.ToString());
                }
                else
                {
                    chr = nationalCode[nationalCode.Length - 1];
                    isValid = checkDigit == int.Parse(chr.ToString());
                }
                flag = isValid;
            }
            catch
            {
                flag = false;
            }
            return flag;
        }

        public bool IsValidCardNumber(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return false;

            bool isValid = Regex.IsMatch(value, "^[1-9][0-9]{15}$");
            return isValid;
        }

        public bool IsValidCVV2(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return false;

            bool isValid = Regex.IsMatch(value, @"^[0-9]{3,5}$");
            return isValid;
        }

        public bool IsValidEmail(string value)
        {
            if (String.IsNullOrEmpty(value))
                return false;

            return Regex.IsMatch(value,
                @"^(?("")("".+?(?<!\\)""@)|(([0-9a-z]((\.(?!\.))|[-!#\$%&'\*\+/=\?\^`\{\}\|~\w])*)(?<=[0-9a-z])@))" +
                @"(?(\[)(\[(\d{1,3}\.){3}\d{1,3}\])|(([0-9a-z][-\w]*[0-9a-z]*\.)+[a-z0-9][\-a-z0-9]{0,22}[a-z0-9]))$",
                RegexOptions.IgnoreCase);
        }

        public bool IsValidDateMonth(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return false;

            bool isValid = Regex.IsMatch(value, "^(10|11|12|[0][1-9])$");
            return isValid;
        }

        public bool IsValidDateYear(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return false;

            bool isValid = Regex.IsMatch(value, "^[0-9][0-9]$");
            return isValid;
        }

        public bool IsValidAmount(decimal amount)
        {
            bool isValid = amount < 9999999999999999 && amount > 0;
            return isValid;
        }

        public bool IsValidPinCode(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return false;

            bool isValid = Regex.IsMatch(value, "^[0-9]{5,12}$");
            return isValid;
        }

        public bool IsPasargadCustomerIdValid(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return false;

            bool isValid = Regex.IsMatch(value, "^[0-9]{1,12}$");
            return isValid;
        }
    }
}
