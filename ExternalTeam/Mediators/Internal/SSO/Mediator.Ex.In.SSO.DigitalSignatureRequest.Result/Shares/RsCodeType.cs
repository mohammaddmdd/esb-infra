namespace Mediator.Ex.In.SSO.DigitalSignatureRequest.Result.Shares
{
    public enum RsCodeType
    {
        UnknownError = 0,
        SuccessResult = 1,
        WrongInputParameters = 1038,
        OperationInProgress=2328,
        InvalidServerResponse=4129,
        WaitingMode = 4693,
        UserNotFound=4692,
        ErrorInSignatureOperation=4200
    }
}
