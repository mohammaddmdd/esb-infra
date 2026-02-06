namespace Mediator.Harim.GenerateOtpWithCardAuthenticate.Result.Shared
{
    public enum RsCodeType
    {
        UnknownError = 0,
        SuccessResult = 1,
        NotApproval = 7,
        WrongInputParameters = 1038,
        RequiredParameterIsNotEntered = 3064,
        NotPermissionToThisRequest = 3575,
        InvalidBase64Length = 1114,
        InvalidInputAmount = 1107,
        OperationFailedProblem = 1651,
        MobileNumberIsNotConfirmed = 1670,
        PinValidationTypeIsStatic = 1671,
        CardNumberNotEntered = 3863,
        WayGetPasswordIncorrect = 3997,
        InvalidPinType = 4774,
        DynamicPasswordStillValid = 4530
    }
}
