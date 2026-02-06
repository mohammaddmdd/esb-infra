using System;
using System.Linq;
using System.Text.RegularExpressions;
using Mediator.Ex.In.Core.GetAccountInfoLight.Shared;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using Mediator.Ex.In.Core.GetAccountInfoLight.Models.SubModels;

namespace Mediator.Ex.In.Core.GetAccountInfoLight.Helpers
{
    public static class CommonHelper
    {
        public static (bool hasError, int? errorCode) ValidateAccountNumber(string accountNumber, string bankId, string[] edghamBankCodes)
        {
            accountNumber = $"{MediatorConst.IrValue}" + accountNumber;
            var shebaValidated = ValidateSheba(accountNumber);
            if (shebaValidated)
            {
                var shebaBankId = accountNumber.Substring(4, 3);
                if (shebaBankId == bankId)
                    return (false, null);

                if (edghamBankCodes == null || edghamBankCodes.All(item => item != shebaBankId))
                {
                    return (true, (int)AhkamRsCodeType.TheAccountDoesNotExist);
                }
            }
            else
            {
                return (true, (int)AhkamRsCodeType.TheShebaNumberIsInvalid);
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

        public static string GetValStaticOrApiOption(this DispatcherMessage dispatcherMessage, string key, string defaultValue = null)
        {
            if (!dispatcherMessage.StaticValues.TryGetValue(key, out var val))
                if (!dispatcherMessage.ApiOptions.TryGetValue(key, out val))
                    val = defaultValue;

            return val;
        }

        public static int GetAccountStatus(string statusName)
        {
            switch (statusName)
            {
                case "فعال":
                    return 1;
                case "راکد":
                    return 2;
                case "مسدود":
                    return 3;
                case "توقیف":
                    return 4;
                case "فعال- مسدود":
                    return 5;
                case "فعال-توقیف":
                    return 6;
                case "راکد-مسدود":
                    return 7;
                case "راکد-توقیف":
                    return 8;
                case "بسته شده به موجب ماده 21 قانون چک":
                    return 9;
                case "بسته شده به موجب سایر دلایل":
                case "حذفی":
                    return 10;
                default:
                    return 0;
            }
        }

        public static int GetPersonType(Customer customer)
        {
            if (customer == null)
                return 0;
            var result = customer.CustomerType switch
            {
                CustomerType.RealCustomer => 1,
                CustomerType.LegalCustomer => 2,
                CustomerType.ForeignRealCustomer => 3,
                CustomerType.ForeignLegalCustomer => 4,
                _ => 0,
            };
            return result;
        }

        public static string GetPersonCode(Customer customer)
        {
            string personCode;
            switch (customer.CustomerType)
            {
                case CustomerType.LegalCustomer:
                case CustomerType.ForeignLegalCustomer:
                    personCode = customer.NationalId;
                    break;
                case CustomerType.RealCustomer:
                case CustomerType.ForeignRealCustomer:
                    personCode = customer.NationalCode;
                    break;
                default:
                    personCode = string.Empty;
                    break;
            }
            return personCode;
        }
    }
}
