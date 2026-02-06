namespace Mediator.Harim.General.v2.Mock
{
    public class HarimResponse
    {
        public string status { get; set; }
    }

    public class InnerResponse
    {
        public long trace { get; set; }
        public string correlationId { get; set; }
        public string dataValidUntilTimestamp { get; set; }
        public ActivationMethod[] activationMethods { get; set; }
    }

    public class ActivationMethod
    {
        public OtpType type { get; set; }
        public string value { get; set; }

    }

    public enum OtpType
    {
        TEXT_TO_CARDHOLDER,
        EMAIL_TO_CARDHOLDER,
        CALL_TO_CARDHOLDER,
        USE_APP,
        VISIT_WEBSITE,
        USE_STATIC_PIN
    }
}