namespace Mediator.Ex.TaxPayer.AccountBalanceRequest.Order.Shared
{
    public enum TaxRsCodeType
    {
        UnknownError = 1000,
        UnavailableService = 1001,
        UnauthorizedService = 1002,
        JustOneOfIbanOrCustomerId = 1009,
        IbanIsRequired = 1005,
        CustomerIdIsRequired = 1007,
        InvalidNationalId = 1008,
        IbanIsNotValid = 1006
    }
}
