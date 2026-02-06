namespace Mediator.Ex.Nix.Post.GetAddressByPostCodeV02.Shared
{
    public enum RsCodeType
    {
        UnknownError = 0,
        SuccessResult = 1,
        WrongInputParameters = 1038,
        InvalidServerResponse = 4129,
        RecordNotFoundGeneral = 1122,
        InvalidValue= 1194,
        InvalidNationalCode = 1676,        
        NoAnswerWasFoundForTheRequested = 4714,
        PersonHasAchievedDegreeOfMartyrdom = 2313,
        TheRequestedInformationWasNotFound = 3019,
        WithOriginalIdentityCardInHandReferToRegistryOffice = 2312,        
        ThisPersonHasExcepted = 5260,
        RequestInProcess = 5154,
        SwitchingProtocols = 5330,
        RequestHasBeenAcceptedForProcessing = 5325,
    }
}
