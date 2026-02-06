namespace Mediator.Ex.Core.GetBankCertInfo.Shared
{
    public enum RsCodeType
    {
        UnknownError = 0,
        SuccessResult = 1,
        WrongInputParameters = 1038,
        RequiredParameterIsNotEntered = 3064,
        NotFoundPaymentCertificatewithThisCertificateCode = 3182,
    }
}
