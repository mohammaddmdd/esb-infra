namespace Mediator.Ex.In.Ahkam.AccountInquiry.Inquiry.Result.Shared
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
        NoAvailableAmountForWithraw = 15,
        AccountFrozen = 13
    }
}
