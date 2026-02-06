namespace Mediator.Ex.In.Core.GetAccountInfoLight.Shared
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
        InvalidBlockAmount = 8,
        InvalidDueDate = 9,
        WrongDueDate = 10,
        CurrencyAccount = 12,
        AccountFrozen = 13,
        NoAvailableAmountForWithraw = 15,
        InvalidPersonType = 16,
        WrongBlockAmount = 18,
        InvalidPersonTypeAccountType = 19
    }
}
