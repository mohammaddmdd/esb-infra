namespace Mediator.Ex.TaxPayer.AccountBalanceRequest.Shared
{
    public enum TaxRsCodeType
    {
        UnknownError = 1000,
        UnavailableService = 1001,
        UnauthorizedService = 1002,
        IbanIsRequired = 1005,
        IbanIsNotValid = 1006,
        CustomerIdIsRequired = 1007,
        InvalidNationalId = 1008,
        JustOneOfIbanOrCustomerId = 1009
    }
}
