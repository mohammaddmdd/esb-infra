
namespace Mediator.Ex.TopUpGeneral.Inquiry.Shares
{
    public enum RsCodeType
    {
        UnknownError = 0,
        SuccessResult = 1,
        WrongInputParameters = 1038,
        InvalidOrganization = 4266,
        InvalidServerResponse = 4129,
        NotMatchSendInformationAndSelectedOrganization = 4267,
        IsNotPossibleToCallTheSelectedOrganization = 4271,
        RequiredValuesForSelectedOrganizationHaveNotBeenSent=4275,
    }
}
