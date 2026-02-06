namespace Mediator.NewGenHarim.Issuer.v2.Shares
{
    public enum CMSRsCodeType
    {
        Success = 1,
        InvalidCardPAN = 4,
        UnsupportedService = 9,
        BusinessException = 13,
        InvalidJson = 14,
        CardHolderNotFound = 71,
        CardNotFound = 73,
        InvalidCardState = 75,
        InvalidPINType = 85,
        InvalidGetOtpType = 326,
        Pin2StateIsNotEnabled = 327,
        InvalidPin2ValidationTypeFixedPin = 328,
        InvalidMobileNumber = 329,
        UnconfirmedCustomerMobileNumber = 330,
        InvalidPrCode = 331,
        InvalidPin1ValidationTypeFixedPin = 421,
        Pin1StateIsNotEnabled = 422,
        OTPAlreadyGeneratedIsValid = 423
    }
}
