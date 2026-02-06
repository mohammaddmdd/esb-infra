namespace Mediator.Ex.In.Core.GetAccountInfoLight.Shared
{
    public enum RsCodeType
    {
        UnknownError = 0,
        SuccessResult = 1,
        InvalidIbanNumber = 1128,
        InvalidPersonType = 3676,
        InvalidRequestType = 3689,
        ErrorInInputRequest = 3818,
        WrongInputParameters = 1038,
        InvalidDepositNumber = 1079,
        DeclaredPersonIdIsInactive = 3694,
        ErrorInProcessingBankTransaction = 3688
    }
}
