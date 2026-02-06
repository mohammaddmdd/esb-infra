namespace Test.Unit.Mediators.Digital.Pod.AccountInquiry.Siagh.AccountInquiryResult.Shared
{
    public enum AhkamRsCode
    {
        UnknownError = 0,
        InvalidOrganization = 1,
        InvalidLetterNumber = 2,
        TheShebaNumberInvalid = 3,
        TheAccountDoesnotExist = 4,
        InvalidPersonCode = 6,
        DepositOwnerDoeNotMatchWithDepositNumber = 7,
        CurrencyAccount = 12,
        InvalidPersonType = 16,
        InvalidPersonTypeAccountType = 19,
    }
}
