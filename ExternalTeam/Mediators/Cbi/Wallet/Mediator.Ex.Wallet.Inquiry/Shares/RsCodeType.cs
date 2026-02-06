namespace Mediator.Ex.Wallet.Inquiry.Shares
{
    public enum RsCodeType
    {
        UnknownError = 0,
        SuccessResult = 1,
        WrongInputParameters = 1038,
        RecordNotFoundGeneral = 1122,
        InvalidValue = 1194,
        EndDateShouldBeGreaterThanStartDate = 1117, // ya 1130 / 1131
        InvalidServerResponse = 4129,
        EnterAtLeastOneOfTheParameters = 4027,
        NoStartDateEntered= 4531,
        NoEndDateEntered = 4532
    }
}
