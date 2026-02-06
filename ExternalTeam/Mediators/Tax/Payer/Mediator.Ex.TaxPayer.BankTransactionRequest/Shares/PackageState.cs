namespace Mediator.Ex.TaxPayer.BankTransactionRequest.Shares
{
    public enum PackageState
    {
        Ready = 0,
        Register = 1,
        InProgress = 2,
        Completed = 3,
        CompleteSuccess = 4,
        CompleteFail = 5,
        CompleteWait = 6,
        NotFound = 7,
        WrongInputData = 8,
        BadRequest = 9
    }
}
