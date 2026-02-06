namespace Mediator.Ex.Walex.Balance.Shared
{
    public enum RsCodeType
    {
        UnknownError = 0,
        SuccessResult = 1,
        WrongInputParameters = 1038,
        InvalidServerResponse = 4129,
        RequestHasAlreadyBeenSuccessfullyAccepted = 4868,
        OcpCustomerHasNoCredit = 1093,
        Forbidden = 4003,
        TheUserIsNotAuthenticated = 2939
    }
}
