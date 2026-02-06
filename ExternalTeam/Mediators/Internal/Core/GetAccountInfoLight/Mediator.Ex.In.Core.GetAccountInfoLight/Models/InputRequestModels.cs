using System;
using System.Linq;
using Newtonsoft.Json.Linq;
using System.ComponentModel;
using System.Threading.Tasks;
using System.Collections.Generic;
using Mediator.Ex.In.Core.GetAccountInfoLight.Shared;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using Mediator.Ex.In.Core.GetAccountInfoLight.Helpers;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.Ex.In.Core.GetAccountInfoLight.Models.SubModels;
using Microsoft.Extensions.Logging;

namespace Mediator.Ex.In.Core.GetAccountInfoLight.Models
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

        [Description("مبلغ مسدودی")]
        public decimal? BlockAmount { get; set; }

        [Description("تاریخ سررسید")]
        public string DueDate { get; set; }

        [Description("شماره نامه مسدودی")]
        public string BlockLetterNumber { get; set; }

        [Description("توضیحات")]
        public string Description { get; set; }        

        internal async Task Validate(ILogger logger, IRequestManager requestManager, List<string> ahkamOrganizationValues, string bankId, string[] edghamBankCodes, string body, bool isBlock, bool isUnBlock, string letterNumberLenght)
        {
            if (string.IsNullOrWhiteSpace(Organization) || !int.TryParse(Organization, out _) || !ahkamOrganizationValues.Contains(Organization))
                await ExceptionHelper.GenerateExceptionWithMessage(requestManager, MediatorConst.Ahkam, (int)AhkamRsCodeType.InvalidOrganization);

            var castResult = decimal.TryParse(LetterNumber, out decimal result);
            logger.LogInformation($"GetAccountInfoLight validation - letterNumber len: {LetterNumber?.Length}");
            if (string.IsNullOrEmpty(LetterNumber) || LetterNumber.Length != letterNumberLenght.ToSafeInt() || !castResult || result == 0)
                await ExceptionHelper.GenerateExceptionWithMessage(requestManager, MediatorConst.Ahkam, (int)AhkamRsCodeType.InvalidLetterNumber);

            if (string.IsNullOrEmpty(PersonType) || !int.TryParse(PersonType, out int personType) || !Enum.IsDefined(typeof(PersonTypes), personType))
                await ExceptionHelper.GenerateExceptionWithMessage(requestManager, (int)RsCodeType.InvalidPersonType, (int)AhkamRsCodeType.InvalidPersonType);

            logger.LogInformation($"GetAccountInfoLight validation - AccountNumber len: {AccountNumber?.Length}");
            if (string.IsNullOrEmpty(AccountNumber) || AccountNumber.Length != 24 || AccountNumber.Any(char.IsLetter))
                await ExceptionHelper.GenerateExceptionWithMessage(requestManager, MediatorConst.Ahkam, (int)AhkamRsCodeType.TheShebaNumberIsInvalid);
            else
            {
                var (hasError, errorCode) = CommonHelper.ValidateAccountNumber(AccountNumber, bankId, edghamBankCodes);
                if (hasError)
                    await ExceptionHelper.GenerateExceptionWithMessage(requestManager, MediatorConst.Ahkam, errorCode.GetValueOrDefault(0));
            }

            if (!IsReal.HasValue)
                await ExceptionHelper.GenerateExceptionWithMessage(requestManager, (int)RsCodeType.ErrorInInputRequest, (int)AhkamRsCodeType.UnknownError);

            var property = JObject.Parse(body).Properties().SingleOrDefault(x => x.Name == "IsReal");
            string isReal = string.Empty;
            if (property != null)
                isReal = property.Value.ToString();
            if (isReal != "1" && isReal != "0" && isReal?.ToLower() != "true" && isReal?.ToLower() != "false")
                await ExceptionHelper.GenerateExceptionWithMessage(requestManager, (int)RsCodeType.InvalidRequestType, (int)AhkamRsCodeType.UnknownError);

            if (isBlock || isUnBlock)
            {
                var pType = PersonType.ToSafeInt();
                if (string.IsNullOrEmpty(PersonCode) || PersonCode.Any(char.IsLetter)
                 || (PersonCode.Length != 10 && pType == (int)PersonTypes.RealPerson)
                 || (PersonCode.Length != 11 && pType == (int)PersonTypes.LegalPerson)
                 || (PersonCode.Length != 13 && pType == (int)PersonTypes.ForeignPerson)
                 || (PersonCode.Length != 13 && pType == (int)PersonTypes.ForeignLegalPerson))
                    await ExceptionHelper.GenerateExceptionWithMessage(requestManager, "Ahkam", (int)AhkamRsCodeType.InvalidPersonCode);
            }
            if (isBlock)
            {
                if (!BlockAmount.HasValue || (BlockAmount.HasValue && BlockAmount <= 0))
                    await ExceptionHelper.GenerateExceptionWithMessage(requestManager, MediatorConst.Ahkam, (int)AhkamRsCodeType.InvalidBlockAmount);

                if (BlockAmount % 1 != 0)
                    await ExceptionHelper.GenerateExceptionWithMessage(requestManager, MediatorConst.Ahkam, (int)AhkamRsCodeType.WrongBlockAmount);

                if (!string.IsNullOrEmpty(DueDate))
                {
                    if (DueDate.Length != 10 || !DueDate.Contains('/'))
                        await ExceptionHelper.GenerateExceptionWithMessage(requestManager, MediatorConst.Ahkam, (int)AhkamRsCodeType.InvalidDueDate);

                    if (!DueDate.IsPersianDateValid(out var dueDate))
                        await ExceptionHelper.GenerateExceptionWithMessage(requestManager, MediatorConst.Ahkam, (int)AhkamRsCodeType.InvalidDueDate);

                    if (dueDate.ToDateTime().Date < DateTime.Now.Date)
                        await ExceptionHelper.GenerateExceptionWithMessage(requestManager, MediatorConst.Ahkam, (int)AhkamRsCodeType.WrongDueDate);
                }
            }
            else if (isUnBlock)
            {
                logger.LogInformation($"GetAccountInfoLight validation UnBlock - BlockLetterNumber len: {BlockLetterNumber?.Length}");
                var blockLetterNumberCastResult = decimal.TryParse(BlockLetterNumber, out decimal integerBlockNumber);
                if (string.IsNullOrEmpty(BlockLetterNumber) || BlockLetterNumber.Length != letterNumberLenght.ToSafeInt() || !blockLetterNumberCastResult || integerBlockNumber == 0)
                    await ExceptionHelper.GenerateExceptionWithMessage(requestManager, MediatorConst.Ahkam, (int)AhkamRsCodeType.InvalidLetterNumber);
            }
        }

        public async Task ValidatePersonType(IRequestManager requestManager, AccountOwnershipType accountOwnershipType)
        {
            if (!(accountOwnershipType.Code.GetValueOrDefault() == PersonType.ToSafeInt()))
                await ExceptionHelper.GenerateExceptionWithMessage(requestManager, "Ahkam", (int)AhkamRsCodeType.InvalidPersonTypeAccountType);

            var pType = PersonType.ToSafeInt();
            if (string.IsNullOrEmpty(PersonCode) || PersonCode.Any(char.IsLetter)
             || (PersonCode.Length != 10 && pType == (int)PersonTypes.RealPerson)
             || (PersonCode.Length != 11 && pType == (int)PersonTypes.LegalPerson)
             || (PersonCode.Length != 13 && pType == (int)PersonTypes.ForeignPerson)
             || (PersonCode.Length != 13 && pType == (int)PersonTypes.ForeignLegalPerson))
                await ExceptionHelper.GenerateExceptionWithMessage(requestManager, "Ahkam", (int)AhkamRsCodeType.InvalidPersonCode);
        }
    }
}
