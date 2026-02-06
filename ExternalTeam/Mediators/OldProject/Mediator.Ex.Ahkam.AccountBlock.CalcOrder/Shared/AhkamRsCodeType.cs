using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Ex.Ahkam.AccountBlock.CalcOrder.Shared
{
    public enum AhkamRsCodeType
    {
        UnknownError = 0,
        InvalidOrganization = 1,
        InvalidLetterNumber = 2,
        TheShebaNumberIsInvalid = 3,
        TheAccountDoesNotExist = 4,
        InvalidPersonCode = 6,
        DepositOwnerDoeNotMatchWithDepositNumber = 7,
        CurrencyAccount = 12,
        InvalidPersonType = 16,
        InvalidPersonTypeAccountType = 19,
        InvalidBlockAmount = 8,
        InvalidDecimalBlockAmount = 18,
        InvalidDueDateFormat = 9,
        DueDateHasPassed = 10,
    }
}
