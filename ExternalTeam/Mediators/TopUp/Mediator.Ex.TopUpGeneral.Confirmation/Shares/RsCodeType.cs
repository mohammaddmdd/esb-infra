namespace Mediator.Ex.TopUpGeneral.Confirmation.Shares
{
    public enum RsCodeType
    {
        UnknownError = 0,
        SuccessResult = 1,
        WrongInputParameters = 1038,
        InvalidServerResponse = 4129,
        InvalidOrganization = 4266,
        NotMatchSendInformationAndSelectedOrganization = 4267,
        IsNotPossibleToCallTheSelectedOrganization=4271,
        TheVerificationServiceIsNotAvailableForTheSelectedOrganization=4272,
        RequiredValuesForSelectedOrganizationHaveNotBeenSent = 4275,
    }
}
