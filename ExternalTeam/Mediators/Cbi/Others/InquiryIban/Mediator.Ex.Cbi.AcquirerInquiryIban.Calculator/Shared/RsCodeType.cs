namespace Mediator.Ex.Cbi.AcquirerInquiryIban.Calculator.Shared
{
    public enum RsCodeType
    {
        SuccessResult = 1,
        UnKnownError = 0,
        InvalidIBANNumber = 1128,
        InvalidBankBicCode = 3153,
        WrongInputParameters = 1038,
        RequiredParameterIsNotEntered = 3064
    }
}
