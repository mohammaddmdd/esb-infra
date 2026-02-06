namespace Mediator.Ex.Bi.GetTransactionsByNid.Shared
{
    public enum RsCodeType
    {
        UnknownError = 0,
        SuccessResult = 1,
        WrongInputParameters = 1038,
        InvalidServerResponse = 4129,
        RecordNotFoundGeneral=1122,
        PreviousTransactionInProgress = 1975
    }
}
