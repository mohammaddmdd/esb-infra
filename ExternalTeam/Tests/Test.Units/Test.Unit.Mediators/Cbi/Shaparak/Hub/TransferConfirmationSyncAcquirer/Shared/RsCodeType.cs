namespace Test.Unit.Mediators.Cbi.Shaparak.Hub.TransferConfirmationSyncAcquirer.Shared
{
    public enum RsCodeType
    {
        UnknownError = 0,
        SuccessResult = 1,
        WrongInputParameters = 1038,
        InvalidServerResponse = 4129,
        InvalidValue = 1194,
        InvalidBase64Length = 1114,
        TransactionNotFound = 1108,
        InProcess = 2593,
        FailedResponseFromServiceProvider = 4258,
        RequiredParameterIsNotEntered = 3064
    }
}
