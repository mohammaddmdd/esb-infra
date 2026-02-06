using System;
using System.Linq;
using System.ComponentModel;
using System.Threading.Tasks;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.Ex.Ahkam.AccountInquiry.CalcOrder.Helpers;
using Mediator.Ex.Ahkam.AccountInquiry.CalcOrder.Shared;
using Mediator.Ex.Ahkam.AccountInquiry.CalcOrder.Models.Enums;

namespace Mediator.Ex.Ahkam.AccountInquiry.CalcOrder.Models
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

        [Description("درخواست واقعی/درخواست آزمایشی")]
        public bool? IsReal { get; set; }


        internal async Task Validate(IRequestManager requestManager, List<string> ahkamOrganizationValues, string bankId, string[] edghamBankCodes)
        {
            if (string.IsNullOrWhiteSpace(Organization) || !int.TryParse(Organization, out _) || !ahkamOrganizationValues.Contains(Organization))
                await ExceptionHelper.GenerateExceptionWithMessage(requestManager, AccountInquiryConsts.Ahkam, (int)AhkamRscodeType.InvalidOrganization);

            var castResult = decimal.TryParse(LetterNumber, out decimal result);
            if (string.IsNullOrEmpty(LetterNumber) || LetterNumber.Length != 16 || !castResult || result == 0)
                await ExceptionHelper.GenerateExceptionWithMessage(requestManager, AccountInquiryConsts.Ahkam, (int)AhkamRscodeType.InvalidLetterNumber);

            if (string.IsNullOrEmpty(PersonType) || !int.TryParse(PersonType, out int personType) || !Enum.IsDefined(typeof(PersonType), personType))
                await ExceptionHelper.GenerateExceptionWithMessage(requestManager, (int)RsCodeType.InvalidPersonType, (int)AhkamRscodeType.InvalidPersonType);

            if (IsReal == null)
                await ExceptionHelper.GenerateExceptionWithMessage(requestManager, (int)RsCodeType.InvalidRequestType, (int)AhkamRscodeType.UnknownError);

            if (string.IsNullOrEmpty(AccountNumber) || AccountNumber.Length != 24 || AccountNumber.Any(char.IsLetter))
                await ExceptionHelper.GenerateExceptionWithMessage(requestManager, AccountInquiryConsts.Ahkam, (int)AhkamRscodeType.TheShebaNumberIsInvalid);
            else
            {
                var (hasError, errorCode) = CommonHelper.ValidateAccountNumber(AccountNumber, bankId, edghamBankCodes);
                if (hasError)
                    await ExceptionHelper.GenerateExceptionWithMessage(requestManager, AccountInquiryConsts.Ahkam, errorCode.GetValueOrDefault(0));
            }
        }

    }
}
