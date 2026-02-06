namespace Mediator.Ex.In.Ahkam.AccountInquiry.Inquiry.Result.Shared
{
    public enum RsCodeType
    {
        UnknownError = 0,
        SuccessResult = 1,
        WrongInputParameters = 1038,
        InvalidDepositNumber = 1079,
        InvalidIbanNumber = 1128,
        ErrorInProcessingBankTransaction = 3688,
        DeclaredPersonIdIsInactive = 3694,
    }
}
