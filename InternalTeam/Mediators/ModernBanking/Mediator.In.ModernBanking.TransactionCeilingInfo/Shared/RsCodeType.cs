namespace Mediator.In.ModernBanking.TransactionCeilingInfo.Shared
{
    public enum RsCodeType
    {
        UnknownError = 0,
        SuccessResult = 1,
        RecordNotFoundGeneral = 1122,
        AuthenticationError = 1865,
        WrongInputParameters = 1038,
        NoValueHasBeenSentForTheMandatoryInputParameter = 2941,
        InvalidValueFormat = 1650
    }
}
