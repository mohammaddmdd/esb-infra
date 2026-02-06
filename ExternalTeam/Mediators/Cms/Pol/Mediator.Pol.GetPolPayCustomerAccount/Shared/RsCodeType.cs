
namespace Mediator.Pol.GetPolPayCustomerAccount.Shared
{
    public enum RsCodeType
    {
        SuccessResult = 1,
        WrongInputParameters = 1038,
        InvalidServerResponse = 4129,
        RequiredParameterIsNotEntered = 3064,
        EnterAtLeastOneOfTheParameters = 4027,
        RecordNotFoundGeneral = 1122,

        ErrorInReceivedMessage = 5264,
        PaymentStatementReceived = 5263,

        Ok = 200,
        ClientError = 400,
        InvalidToken = 401,
        UnknownError = 500
    }
}
