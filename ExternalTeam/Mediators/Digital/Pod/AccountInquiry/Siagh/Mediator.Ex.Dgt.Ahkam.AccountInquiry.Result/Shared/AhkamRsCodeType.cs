namespace Mediator.Ex.Dgt.Ahkam.AccountInquiry.Result.Shared
{
    public enum AhkamRsCodeType
    {
        UnknownError = 0,
        InvalidOrganization = 1,
        InvalidLetterNumber = 2,
        TheShebaNumberInvalid = 3,
        TheAccountDoesnotExist = 4,
        InvalidPersonCode = 6,
        DepositOwnerDoeNotMatchWithDepositNumber = 7,
        CurrencyAccount = 12,
        NoAvailableAmountForWithraw = 15,
        InvalidPersonType = 16,
        InvalidPersonTypeAccountType = 19,
        AccountFrozen = 13
    }
}
