using Mediator.Ex.Ahkam.AccountBlock.CalcOrder.Enums;
using Mediator.Ex.Ahkam.AccountBlock.CalcOrder.Extensions;
using Mediator.Ex.Ahkam.AccountBlock.CalcOrder.Helpers;
using Mediator.Ex.Ahkam.AccountBlock.CalcOrder.Shared;
using Newtonsoft.Json.Linq;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;

namespace Mediator.Ex.Ahkam.AccountBlock.CalcOrder.Models
{
    public class InputRequest
    {
        [Description("کد مرجع درخواست کننده")]
        public string Organization { get; set; }

        [Description("شماره نامه مسدودی")]
        public string LetterNumber { get; set; }

        [Description("شماره حساب بصورت شبا")]
        public string AccountNumber { get; set; }

        [Description("نوع فرد")]
        public string PersonType { get; set; }

        [Description("شناسه فرد")]
        public string PersonCode { get; set; }

        [Description("مبلغ مسدودی")]
        public decimal? BlockAmount { get; set; }

        [Description("تاریخ سررسید")]
        public string DueDate { get; set; }

        [Description("نوع درخواست")]
        public bool? IsReal { get; set; }


        public async Task Validate(IRequestManager requestManager, DispatcherMessage dispatcherMessage, string body)
        {
            var ahkamOrganization = dispatcherMessage.ApiOptions[AhkamConsts.ExAhkamOrganization].Split(',')?.ToList();

            if (string.IsNullOrEmpty(Organization) || !int.TryParse(Organization, out _) || !ahkamOrganization.Contains(Organization))
            {
                await CommonHelper.SetFailedResponse(requestManager, "Ahkam", 1);
            }

            if (string.IsNullOrEmpty(LetterNumber) || LetterNumber.Length != 16 || !long.TryParse(LetterNumber, out long letterNumber) || letterNumber == 0)
            {
                await CommonHelper.SetFailedResponse(requestManager, "Ahkam", 2);
            }

            if (string.IsNullOrEmpty(AccountNumber) || AccountNumber.Length != 24 || AccountNumber.Any(char.IsLetter))
            {
                await CommonHelper.SetFailedResponse(requestManager, "Ahkam", 3);
            }
            else
            {
                var bankId = dispatcherMessage.ApiOptions["BankId"];
                var (hasError, errorCode) = ValidateAccountNumber(dispatcherMessage, AccountNumber, bankId);
                if (hasError)
                {
                    await CommonHelper.SetFailedResponse(requestManager, "Ahkam", errorCode.ToSafeInt());
                }
            }

            if (string.IsNullOrEmpty(PersonType) || !int.TryParse(PersonType, out int personType) || !Enum.IsDefined(typeof(PersonTypes), personType))
            {
                await CommonHelper.SetFailedResponse(requestManager, "Ahkam", 16);
            }

            if (!BlockAmount.HasValue || (BlockAmount.HasValue && BlockAmount <= 0))
            {
                await CommonHelper.SetFailedResponse(requestManager, "Ahkam", 8);
            }

            if (BlockAmount % 1 != 0)
            {
                await CommonHelper.SetFailedResponse(requestManager, "Ahkam", 18);
            }

            if (!string.IsNullOrEmpty(DueDate))
            {
                var isValidDueDate = DateTime.TryParse(DueDate.ToGregorianDateTimeStringWithFormat("yyyy/MM/dd", "yyyy/MM/dd"), out DateTime gregorianDueDate);
                if (!isValidDueDate || DueDate.Length != 10 || !DateTime.TryParseExact(DueDate, "yyyy/MM/dd", new CultureInfo("fa-IR"), DateTimeStyles.None, out var dueDate))
                {
                    await CommonHelper.SetFailedResponse(requestManager, "Ahkam", 9);
                }

                if (gregorianDueDate.Date < DateTime.Now.Date)
                {
                    await CommonHelper.SetFailedResponse(requestManager, "Ahkam", 10);
                }
            }

            if (!IsReal.HasValue)
                throw new MediatorException("نوع درخواست معتبر نمیباشد.", 0);

            JProperty property = JObject.Parse(body).Properties().SingleOrDefault(x => x.Name == "IsReal");
            string isReal = string.Empty;
            if (property != null)
                isReal = property.Value.ToString();
            if (isReal != "1" && isReal != "0" && isReal?.ToLower() != "true" && isReal?.ToLower() != "false")
            {
                throw new MediatorException("نوع درخواست معتبر نمیباشد.", 0);
            }
        }

        #region PrivateMethods

        private (bool hasError, int? errorCode) ValidateAccountNumber(DispatcherMessage dispatcherMessage, string accountNumber, string bankId)
        {
            accountNumber = "ir" + accountNumber;
            if (accountNumber.ValidateSheba())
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

        #endregion
    }
}
