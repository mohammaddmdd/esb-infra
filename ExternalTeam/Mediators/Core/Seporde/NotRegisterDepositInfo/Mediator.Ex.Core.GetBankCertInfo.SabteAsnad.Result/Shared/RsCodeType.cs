namespace Mediator.Ex.Core.GetBankCertInfo.SabteAsnad.Result.Shared
{
    public enum RsCodeType
    {
        UnknownError = 0,
        SuccessResult = 1,
        WrongInputParameters = 1038,        
        NotFoundPaymentCertificatewithThisCertificateCode = 3182,
        RequiredParameterIsNotEntered = 3186
    }
}
