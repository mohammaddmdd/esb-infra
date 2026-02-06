namespace Mediator.ExceptionHandler.V9.Shared
{
    public enum RsCodeType
    {
        UnknownError = 0,
        SuccessResult = 1,
        WrongInputParameters = 1038,
        CertificateCodeIsInappropriate = 3186,
        NotFoundPaymentCertificatewithThisCertificateCode = 3182,
        InvalidCertificateCode = 3187,
        WrongUsernameOrPassword = 3188,
    }
}
