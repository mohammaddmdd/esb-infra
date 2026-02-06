namespace Mediator.Pol.PolAuthorizeRequest
{
    public enum RsCodeType
    {
        SuccessResult = 1,
        WrongInputParameters = 1038,
        InvalidServerResponse = 4129,

        ErrorInReceivedMessage = 5264,
        PaymentStatementReceived = 5263,

        Ok = 200,
        ClientError = 400,
        InvalidToken = 401,
        UnknownError = 500
    }
}
