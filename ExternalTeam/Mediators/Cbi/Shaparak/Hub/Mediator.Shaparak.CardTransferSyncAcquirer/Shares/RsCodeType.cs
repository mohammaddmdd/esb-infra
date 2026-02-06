namespace Mediator.Shaparak.CardTransferSyncAcquirer.Shares
{
    public enum RsCodeType
    {
        UnknownError = 0,
        SuccessResult = 1,
        WrongInputParameters = 1038,
        TransactionNotFound = 1108,
        InvalidBase64Length = 1114,
        InvalidValue = 1194,
        InProcess = 2593,
        InvalidCardLength = 3199,
        InvalidDate = 3309,
        InvalidServerResponse = 4129,
        FailedResponseFromServiceProvider = 4258
    }
}
