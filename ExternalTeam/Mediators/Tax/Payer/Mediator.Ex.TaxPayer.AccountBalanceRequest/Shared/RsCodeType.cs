namespace Mediator.Ex.TaxPayer.AccountBalanceRequest.Shared
{
    public enum RsCodeType
    {
        UnknownError = 0,
        SuccessResult = 1,
        WrongInputParameters = 1038,
        InvalidServerResponse = 4129,
        RecordNotFoundGeneral = 1122,
        RequiredParameterIsNotEntered = 3064,
        NotPermissionToThisRequest = 3575,
        EnterAtLeastOneOfTheParameters = 4027,
        JustOneOfIbanOrCustomerId = 5161,
        IbanIsRequired = 5162,
        CustomerIdIsRequired = 5163,
        TaxPayerSuccessResponse = 200
    }
}
