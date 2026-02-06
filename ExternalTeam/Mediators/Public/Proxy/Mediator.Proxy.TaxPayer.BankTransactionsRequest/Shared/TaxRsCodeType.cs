namespace Mediator.Proxy.TaxPayer.BankTransactionsRequest.Shared
{
    public enum TaxRsCodeType
    {
        UnknownError = 1000,
        UnavailableService = 1001,
        UnauthorizedService = 1002,
        NdParamIsRequired = 1005,
        InvalidNdParam = 1006,
        DdParamIsRequired = 1007,
        InvalidDdParam = 1008,
        NdBiggerThanDd = 1009,
        IdIsRequired = 1010,
        InvalidId = 1011,
        FrIsRequired = 1012,
        InvalidFr = 1013,
        ToIsRequired = 1014,
        InvalidTo = 1015,
        FrBiggerThanTo = 1016,
        NidRequired = 1017,
        InvalidNid = 1018,
        NfRequired = 1019,
        InvalidNf = 1020,
        PtRequired = 1021,
        InvalidPt = 1022,
        SuccessResult = 1,
    }
}
